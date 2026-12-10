Imports System
Imports System.Drawing
Imports System.Runtime.InteropServices
Imports System.Threading
Imports FenceAlternative.Util
Imports FenceAlternative.Native.Win32

Namespace Desktop

    ''' <summary>
    ''' Intercetta il mouse in tutto il sistema (hook a basso livello) per due gesti sul desktop:
    ''' - doppio clic (segnalato in modo asincrono; chi lo riceve decide se è avvenuto su un punto vuoto del desktop);
    ''' - rettangolo disegnato col tasto destro premuto su un punto vuoto del desktop, per creare un contenitore.
    '''
    ''' Per il rettangolo la pressione del tasto destro su un punto vuoto viene trattenuta: se il mouse si muove oltre
    ''' la soglia di trascinamento di Windows si disegna il rettangolo; altrimenti, al rilascio, il clic destro viene
    ''' rimandato a Windows (SendInput) e il menu del desktop si apre come sempre. Esc durante il disegno annulla.
    ''' </summary>
    ''' <remarks>Il nome della classe è rimasto quello originale (prima gestiva solo il doppio clic).</remarks>
    Friend NotInheritable Class DoubleClickHook
        Implements IDisposable

        Private ReadOnly _proc As LowLevelMouseProc ' tenuto in vita: il GC non deve raccoglierlo
        Private ReadOnly _context As SynchronizationContext
        Private _hook As IntPtr
        Private _lastTime As UInteger
        Private _lastPt As WinPoint
        Private _hasLast As Boolean

        ' rettangolo col tasto destro
        Private Enum DrawState
            None
            Pending   ' tasto destro premuto su un punto vuoto, mouse ancora fermo
            Drawing   ' rettangolo in corso
            Cancelled ' annullato con Esc: si aspetta il rilascio, che non va a Windows
        End Enum
        Private _draw As DrawState = DrawState.None
        Private _drawStart As Point

        Public Event DoubleClick As Action(Of Point)

        ''' <summary>Rettangolo in corso (coordinate schermo), o null quando finisce o viene annullato.</summary>
        Public Event DrawProgress As Action(Of Rectangle?)

        ''' <summary>Rettangolo completato (rilascio del tasto destro dopo il trascinamento).</summary>
        Public Event DrawCompleted As Action(Of Rectangle)

        ''' <summary>
        ''' Dice se il tasto destro premuto in quel punto può iniziare un rettangolo (punto vuoto del desktop).
        ''' Chiamata dentro l'hook: deve essere veloce.
        ''' </summary>
        Public Property CanStartDraw As Func(Of Point, Boolean)

        Private _lastRightClick As (Point As Point, Tick As Long)?

        ''' <summary>Ultimo clic destro (punto e momento): serve a creare un contenitore dove si è aperto il menu del desktop.</summary>
        Public Property LastRightClick As (Point As Point, Tick As Long)?
            Get
                Return _lastRightClick
            End Get
            Private Set(value As (Point As Point, Tick As Long)?)
                _lastRightClick = value
            End Set
        End Property

        Public Sub New()
            _proc = AddressOf HookProc
            _context = If(SynchronizationContext.Current, New SynchronizationContext())
        End Sub

        Private _doubleClickEnabled As Boolean
        Private _drawEnabled As Boolean

        ''' <summary>Rileva il doppio clic.</summary>
        Public Property DoubleClickEnabled As Boolean
            Get
                Return _doubleClickEnabled
            End Get
            Set(value As Boolean)
                _doubleClickEnabled = value
                UpdateHook()
            End Set
        End Property

        ''' <summary>Rileva il rettangolo col tasto destro.</summary>
        Public Property DrawEnabled As Boolean
            Get
                Return _drawEnabled
            End Get
            Set(value As Boolean)
                _drawEnabled = value
                If Not value Then _draw = DrawState.None
                UpdateHook()
            End Set
        End Property

        ''' <summary>L'hook è installato (serve almeno uno dei due gesti).</summary>
        Public ReadOnly Property Enabled As Boolean
            Get
                Return _hook <> IntPtr.Zero
            End Get
        End Property

        Private Sub UpdateHook()
            Dim wanted As Boolean = _doubleClickEnabled OrElse _drawEnabled
            If wanted = Enabled Then Return
            If wanted Then
                _hook = SetWindowsHookEx(WH_MOUSE_LL, _proc, GetModuleHandle(Nothing), 0UI)
                If _hook = IntPtr.Zero Then Log.Error($"Hook del mouse non installato (errore {Marshal.GetLastWin32Error()})")
            Else
                UnhookWindowsHookEx(_hook)
                _hook = IntPtr.Zero
                _draw = DrawState.None
            End If
        End Sub

        Private Const WM_RBUTTONDOWN_LL As Integer = &H204
        Private Const WM_RBUTTONUP_LL As Integer = &H205
        Private Const WM_MOUSEMOVE_LL As Integer = &H200

        Private Function HookProc(nCode As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
            If nCode < 0 Then Return CallNextHookEx(_hook, nCode, wParam, lParam)
            Dim msg As Integer = wParam.ToInt32()
            Dim info = Marshal.PtrToStructure(Of MSLLHOOKSTRUCT)(lParam)
            Dim injected As Boolean = (info.flags And LLMHF_INJECTED) <> 0UI
            Dim p As New Point(info.pt.X, info.pt.Y)

            Select Case msg
                Case WM_RBUTTONDOWN_LL
                    LastRightClick = (p, Environment.TickCount64)
                    ' il clic rimandato dal programma passa sempre
                    If Not injected AndAlso _drawEnabled Then
                        _draw = DrawState.None
                        Dim canStart As Boolean = False
                        Try
                            canStart = CanStartDraw IsNot Nothing AndAlso CanStartDraw(p)
                        Catch
                            canStart = False
                        End Try
                        If canStart Then
                            _draw = DrawState.Pending
                            _drawStart = p
                            Return New IntPtr(1) ' trattenuto: si decide al movimento o al rilascio
                        End If
                    End If

                Case WM_MOUSEMOVE_LL
                    If _draw = DrawState.Pending Then
                        If Math.Abs(p.X - _drawStart.X) > GetSystemMetrics(SM_CXDRAG) OrElse Math.Abs(p.Y - _drawStart.Y) > GetSystemMetrics(SM_CYDRAG) Then
                            _draw = DrawState.Drawing
                        End If
                    End If
                    If _draw = DrawState.Drawing Then
                        If GetAsyncKeyState(&H1B) < 0 Then ' Esc
                            _draw = DrawState.Cancelled
                            _context.Post(Sub(state) RaiseEvent DrawProgress(Nothing), Nothing)
                        Else
                            Dim r = RectFrom(_drawStart, p)
                            _context.Post(Sub(state) RaiseEvent DrawProgress(r), Nothing)
                        End If
                    End If

                Case WM_RBUTTONUP_LL
                    If Not injected Then
                        Select Case _draw
                            Case DrawState.Pending
                                ' nessun trascinamento: il clic destro torna a Windows (menu del desktop)
                                _draw = DrawState.None
                                _context.Post(Sub(state) ReplayRightClick(), Nothing)
                                Return New IntPtr(1)
                            Case DrawState.Drawing
                                _draw = DrawState.None
                                Dim r = RectFrom(_drawStart, p)
                                _context.Post(Sub(state) RaiseEvent DrawCompleted(r), Nothing)
                                Return New IntPtr(1)
                            Case DrawState.Cancelled
                                _draw = DrawState.None
                                Return New IntPtr(1)
                        End Select
                    End If

                Case WM_LBUTTONDOWN
                    If _doubleClickEnabled Then
                        If _hasLast _
                            AndAlso info.time - _lastTime <= GetDoubleClickTime() _
                            AndAlso Math.Abs(info.pt.X - _lastPt.X) <= GetSystemMetrics(SM_CXDOUBLECLK) \ 2 + 1 _
                            AndAlso Math.Abs(info.pt.Y - _lastPt.Y) <= GetSystemMetrics(SM_CYDOUBLECLK) \ 2 + 1 Then
                            _hasLast = False
                            ' nessun lavoro dentro l'hook: Windows lo disattiva se risponde lentamente
                            _context.Post(Sub(state) RaiseEvent DoubleClick(p), Nothing)
                        Else
                            _hasLast = True
                            _lastTime = info.time
                            _lastPt = info.pt
                        End If
                    End If
            End Select
            Return CallNextHookEx(_hook, nCode, wParam, lParam)
        End Function

        Private Shared Function RectFrom(a As Point, b As Point) As Rectangle
            Return Rectangle.FromLTRB(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y))
        End Function

        ''' <summary>Rimanda a Windows il clic destro trattenuto (pressione e rilascio nel punto attuale del mouse).</summary>
        Private Shared Sub ReplayRightClick()
            Dim inputs As MOUSEINPUTRECORD() = {
                New MOUSEINPUTRECORD With {.type = INPUT_MOUSE, .mi = New MOUSEINPUT With {.dwFlags = MOUSEEVENTF_RIGHTDOWN}},
                New MOUSEINPUTRECORD With {.type = INPUT_MOUSE, .mi = New MOUSEINPUT With {.dwFlags = MOUSEEVENTF_RIGHTUP}}
            }
            If SendInput(CUInt(inputs.Length), inputs, Marshal.SizeOf(Of MOUSEINPUTRECORD)()) <> CUInt(inputs.Length) Then
                Log.Info($"Clic destro non rimandato (errore {Marshal.GetLastWin32Error()})")
            End If
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            _doubleClickEnabled = False
            _drawEnabled = False
            UpdateHook()
        End Sub

    End Class

End Namespace
