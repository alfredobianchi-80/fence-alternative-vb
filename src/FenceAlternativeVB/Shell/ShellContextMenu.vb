Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports FenceAlternative.Native
Imports FenceAlternative.Util
Imports FenceAlternative.Native.Win32

Namespace Shell

    ''' <summary>
    ''' Menu contestuale di Windows (lo stesso del desktop) per i file selezionati,
    ''' con in cima alcune voci del programma.
    ''' </summary>
    Friend NotInheritable Class ShellContextMenu

        Private Sub New()
        End Sub

        Private Const FirstShellId As UInteger = 1UI
        Private Const LastShellId As UInteger = &H7FFFUI
        Private Const FirstExtraId As UInteger = &H8000UI

        Private Shared _active2 As IContextMenu2
        Private Shared _active3 As IContextMenu3

        ''' <summary>Risultato: voce del programma scelta (id) oppure "rinomina" richiesta.</summary>
        ''' <remarks>In C# era un "readonly record struct"; qui è una struttura immutabile.</remarks>
        Public Structure Result
            Public Sub New(extraId As Integer?, renameRequested As Boolean)
                Me.ExtraId = extraId
                Me.RenameRequested = renameRequested
            End Sub

            Public ReadOnly Property ExtraId As Integer?
            Public ReadOnly Property RenameRequested As Boolean
        End Structure

        ''' <summary>Da chiamare nel WndProc della finestra proprietaria mentre il menu è aperto.</summary>
        Public Shared Function HandleMenuMessage(ByRef m As Message) As Boolean
            If m.Msg <> WM_INITMENUPOPUP AndAlso m.Msg <> WM_DRAWITEM AndAlso m.Msg <> WM_MEASUREITEM AndAlso m.Msg <> WM_MENUCHAR Then Return False
            Try
                If _active3 IsNot Nothing Then
                    Dim r As IntPtr
                    If _active3.HandleMenuMsg2(CUInt(m.Msg), m.WParam, m.LParam, r) = 0 Then
                        m.Result = r
                        Return True
                    End If
                ElseIf _active2 IsNot Nothing AndAlso m.Msg <> WM_MENUCHAR Then
                    If _active2.HandleMenuMsg(CUInt(m.Msg), m.WParam, m.LParam) = 0 Then
                        m.Result = IntPtr.Zero
                        Return True
                    End If
                End If
            Catch ex As Exception
                Log.Error("Messaggio del menu contestuale", ex)
            End Try
            Return False
        End Function

        ''' <param name="verbsToRemove">Comandi di Windows da togliere dal menu (per nome: "delete", "rename", "cut"…).</param>
        Public Shared Function Show(owner As IntPtr, paths As IReadOnlyList(Of String), screen As Point, extra As IReadOnlyList(Of (Id As Integer, Text As String)),
            Optional verbsToRemove As IReadOnlyCollection(Of String) = Nothing) As Result
            Dim none As New Result(Nothing, False)
            Return ShellItems.WithChildren(paths,
                Function(folder As IShellFolder, children As IntPtr()) As Result
                    Dim iid = ShellGuids.IID_IContextMenu
                    Dim obj As Object = Nothing
                    If folder.GetUIObjectOf(owner, CUInt(children.Length), children, iid, IntPtr.Zero, obj) <> 0 Then Return none
                    Dim cm = TryCast(obj, IContextMenu)
                    If cm Is Nothing Then Return none
                    Dim hmenu = CreatePopupMenu()
                    Try
                        Dim flags As UInteger = ShellNative.CMF_NORMAL Or ShellNative.CMF_CANRENAME
                        If KeyDown(&H10) Then flags = flags Or ShellNative.CMF_EXTENDEDVERBS ' VK_SHIFT
                        cm.QueryContextMenu(hmenu, 0UI, FirstShellId, LastShellId, flags)
                        If verbsToRemove IsNot Nothing AndAlso verbsToRemove.Count > 0 Then RemoveVerbs(cm, hmenu, verbsToRemove)

                        ' voci del programma in cima, seguite da un separatore
                        For i As Integer = extra.Count - 1 To 0 Step -1
                            InsertMenu(hmenu, 0UI, MF_BYPOSITION Or MF_STRING, New UIntPtr(FirstExtraId + CUInt(extra(i).Id)), extra(i).Text)
                        Next
                        If extra.Count > 0 Then InsertMenu(hmenu, CUInt(extra.Count), MF_BYPOSITION Or MF_SEPARATOR, UIntPtr.Zero, Nothing)

                        _active2 = TryCast(obj, IContextMenu2)
                        _active3 = TryCast(obj, IContextMenu3)
                        Dim cmd As Integer = TrackPopupMenuEx(hmenu, TPM_RETURNCMD Or TPM_RIGHTBUTTON, screen.X, screen.Y, owner, IntPtr.Zero)
                        _active2 = Nothing
                        _active3 = Nothing

                        If cmd <= 0 Then Return none
                        If cmd >= FirstExtraId Then Return New Result(CInt(cmd - FirstExtraId), False)

                        Dim verb = GetVerb(cm, CUInt(cmd) - FirstShellId)
                        If String.Equals(verb, "rename", StringComparison.OrdinalIgnoreCase) Then Return New Result(Nothing, True)
                        Invoke(cm, owner, New IntPtr(cmd - CInt(FirstShellId)), New IntPtr(cmd - CInt(FirstShellId)), screen)
                        Return none
                    Catch ex As Exception
                        Log.Error("Menu contestuale", ex)
                        Return none
                    Finally
                        DestroyMenu(hmenu)
                        Marshal.ReleaseComObject(obj)
                    End Try
                End Function)
        End Function

        ''' <summary>
        ''' Menu con le sole voci del programma, senza quelle di Windows: per elementi non raggiungibili
        ''' (il menu di Windows non si può costruire, o bloccherebbe in attesa della rete).
        ''' </summary>
        Public Shared Function ShowExtrasOnly(owner As IntPtr, screen As Point, extra As IReadOnlyList(Of (Id As Integer, Text As String))) As Result
            If extra.Count = 0 Then Return New Result(Nothing, False)
            Dim hmenu = CreatePopupMenu()
            Try
                For i As Integer = 0 To extra.Count - 1
                    InsertMenu(hmenu, CUInt(i), MF_BYPOSITION Or MF_STRING, New UIntPtr(FirstExtraId + CUInt(extra(i).Id)), extra(i).Text)
                Next
                Dim cmd As Integer = TrackPopupMenuEx(hmenu, TPM_RETURNCMD Or TPM_RIGHTBUTTON, screen.X, screen.Y, owner, IntPtr.Zero)
                Return If(cmd >= FirstExtraId, New Result(CInt(cmd - FirstExtraId), False), New Result(Nothing, False))
            Finally
                DestroyMenu(hmenu)
            End Try
        End Function

        ''' <summary>Esegue un comando della shell per nome ("copy", "cut", "delete", "properties"…).</summary>
        Public Shared Sub InvokeVerb(owner As IntPtr, paths As IReadOnlyList(Of String), verb As String)
            ShellItems.WithChildren(paths,
                Function(folder As IShellFolder, children As IntPtr()) As Boolean
                    Dim iid = ShellGuids.IID_IContextMenu
                    Dim obj As Object = Nothing
                    If folder.GetUIObjectOf(owner, CUInt(children.Length), children, iid, IntPtr.Zero, obj) <> 0 Then Return False
                    Dim cm = TryCast(obj, IContextMenu)
                    If cm Is Nothing Then Return False
                    Dim hmenu = CreatePopupMenu()
                    Dim a = Marshal.StringToHGlobalAnsi(verb)
                    Dim w = Marshal.StringToHGlobalUni(verb)
                    Try
                        cm.QueryContextMenu(hmenu, 0UI, FirstShellId, LastShellId, ShellNative.CMF_NORMAL)
                        Dim pt As WinPoint
                        GetCursorPos(pt)
                        Invoke(cm, owner, a, w, New Point(pt.X, pt.Y))
                        Return True
                    Catch ex As Exception
                        Log.Error($"Comando '{verb}'", ex)
                        Return False
                    Finally
                        Marshal.FreeHGlobal(a)
                        Marshal.FreeHGlobal(w)
                        DestroyMenu(hmenu)
                        Marshal.ReleaseComObject(obj)
                    End Try
                End Function)
        End Sub

        Private Shared Sub Invoke(cm As IContextMenu, owner As IntPtr, verbA As IntPtr, verbW As IntPtr, pt As Point)
            Dim ici As New CMINVOKECOMMANDINFOEX With {
                .cbSize = Marshal.SizeOf(Of CMINVOKECOMMANDINFOEX)(),
                .fMask = ShellNative.CMIC_MASK_UNICODE Or ShellNative.CMIC_MASK_PTINVOKE _
                        Or If(KeyDown(&H11), ShellNative.CMIC_MASK_CONTROL_DOWN, 0UI) _
                        Or If(KeyDown(&H10), ShellNative.CMIC_MASK_SHIFT_DOWN, 0UI),
                .hwnd = owner,
                .lpVerb = verbA,
                .lpVerbW = verbW,
                .lpDirectoryW = IntPtr.Zero,
                .nShow = 1,
                .ptInvoke = New WinPoint(pt.X, pt.Y)
            } ' nShow = SW_SHOWNORMAL
            Dim hr As Integer = cm.InvokeCommand(ici)
            If hr <> 0 Then Log.Info($"InvokeCommand ha restituito 0x{hr:X}")
        End Sub

        <DllImport("user32.dll")>
        Private Shared Function GetMenuItemCount(hMenu As IntPtr) As Integer
        End Function
        <DllImport("user32.dll")>
        Private Shared Function GetMenuItemID(hMenu As IntPtr, pos As Integer) As UInteger
        End Function
        <DllImport("user32.dll")>
        Private Shared Function GetMenuState(hMenu As IntPtr, id As UInteger, flags As UInteger) As UInteger
        End Function
        <DllImport("user32.dll")>
        Private Shared Function DeleteMenu(hMenu As IntPtr, position As UInteger, flags As UInteger) As Boolean
        End Function
        Private Const MF_POPUP As UInteger = &H10UI

        ''' <summary>Toglie dal menu (primo livello) i comandi indicati e i separatori rimasti doppi o ai bordi.</summary>
        Private Shared Sub RemoveVerbs(cm As IContextMenu, hmenu As IntPtr, verbs As IReadOnlyCollection(Of String))
            For pos As Integer = GetMenuItemCount(hmenu) - 1 To 0 Step -1
                Dim id As UInteger = GetMenuItemID(hmenu, pos)
                If id = 0UI OrElse id = UInteger.MaxValue OrElse id < FirstShellId OrElse id > LastShellId Then Continue For
                Dim verb = GetVerb(cm, id - FirstShellId)
                If verb IsNot Nothing AndAlso verbs.Contains(verb, StringComparer.OrdinalIgnoreCase) Then
                    DeleteMenu(hmenu, CUInt(pos), MF_BYPOSITION)
                End If
            Next
            Dim isSeparator As Func(Of Integer, Boolean) =
                Function(p As Integer)
                    Dim st As UInteger = GetMenuState(hmenu, CUInt(p), MF_BYPOSITION)
                    Return st <> UInteger.MaxValue AndAlso (st And MF_POPUP) = 0UI AndAlso (st And MF_SEPARATOR) <> 0UI
                End Function
            For pos As Integer = GetMenuItemCount(hmenu) - 1 To 0 Step -1
                Dim count As Integer = GetMenuItemCount(hmenu)
                If pos >= count OrElse Not isSeparator(pos) Then Continue For
                If pos = 0 OrElse pos = count - 1 OrElse isSeparator(pos - 1) Then DeleteMenu(hmenu, CUInt(pos), MF_BYPOSITION)
            Next
        End Sub

        Private Shared Function GetVerb(cm As IContextMenu, offset As UInteger) As String
            Dim buf = Marshal.AllocHGlobal(520)
            Try
                Marshal.WriteInt16(buf, 0S)
                Return If(cm.GetCommandString(New UIntPtr(offset), ShellNative.GCS_VERBW, IntPtr.Zero, buf, 260UI) = 0,
                    Marshal.PtrToStringUni(buf), Nothing)
            Catch
                Return Nothing
            Finally
                Marshal.FreeHGlobal(buf)
            End Try
        End Function

    End Class

End Namespace
