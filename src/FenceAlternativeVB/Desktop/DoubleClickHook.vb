Imports System
Imports System.Drawing
Imports System.Runtime.InteropServices
Imports System.Threading
Imports FenceAlternative.Util
Imports FenceAlternative.Native.Win32

Namespace Desktop

    ''' <summary>
    ''' Rileva i doppi clic del mouse in tutto il sistema (hook a basso livello) e li segnala in modo asincrono.
    ''' Chi riceve l'evento decide se il doppio clic è avvenuto su un punto vuoto del desktop.
    ''' </summary>
    Friend NotInheritable Class DoubleClickHook
        Implements IDisposable

        Private ReadOnly _proc As LowLevelMouseProc ' tenuto in vita: il GC non deve raccoglierlo
        Private ReadOnly _context As SynchronizationContext
        Private _hook As IntPtr
        Private _lastTime As UInteger
        Private _lastPt As WinPoint
        Private _hasLast As Boolean

        Public Event DoubleClick As Action(Of Point)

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

        Public Property Enabled As Boolean
            Get
                Return _hook <> IntPtr.Zero
            End Get
            Set(value As Boolean)
                If value = Enabled Then Return
                If value Then
                    _hook = SetWindowsHookEx(WH_MOUSE_LL, _proc, GetModuleHandle(Nothing), 0UI)
                    If _hook = IntPtr.Zero Then Log.Error($"Hook del mouse non installato (errore {Marshal.GetLastWin32Error()})")
                Else
                    UnhookWindowsHookEx(_hook)
                    _hook = IntPtr.Zero
                End If
            End Set
        End Property

        Private Function HookProc(nCode As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
            If nCode >= 0 AndAlso wParam = New IntPtr(&H204) Then ' WM_RBUTTONDOWN
                Dim info = Marshal.PtrToStructure(Of MSLLHOOKSTRUCT)(lParam)
                LastRightClick = (New Point(info.pt.X, info.pt.Y), Environment.TickCount64)
            End If
            If nCode >= 0 AndAlso wParam = New IntPtr(WM_LBUTTONDOWN) Then
                Dim info = Marshal.PtrToStructure(Of MSLLHOOKSTRUCT)(lParam)
                If _hasLast _
                    AndAlso info.time - _lastTime <= GetDoubleClickTime() _
                    AndAlso Math.Abs(info.pt.X - _lastPt.X) <= GetSystemMetrics(SM_CXDOUBLECLK) \ 2 + 1 _
                    AndAlso Math.Abs(info.pt.Y - _lastPt.Y) <= GetSystemMetrics(SM_CYDOUBLECLK) \ 2 + 1 Then
                    _hasLast = False
                    Dim p As New Point(info.pt.X, info.pt.Y)
                    ' nessun lavoro dentro l'hook: Windows lo disattiva se risponde lentamente
                    _context.Post(Sub(state) RaiseEvent DoubleClick(p), Nothing)
                Else
                    _hasLast = True
                    _lastTime = info.time
                    _lastPt = info.pt
                End If
            End If
            Return CallNextHookEx(_hook, nCode, wParam, lParam)
        End Function

        Public Sub Dispose() Implements IDisposable.Dispose
            Enabled = False
        End Sub

    End Class

End Namespace
