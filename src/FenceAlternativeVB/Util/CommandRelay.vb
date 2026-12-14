Imports System
Imports System.Runtime.InteropServices
Imports System.Threading
Imports Microsoft.VisualBasic

Namespace Util

    ''' <summary>
    ''' Comandi lanciati dal menu del clic destro sul desktop ("FenceAlternativeVB.exe --comando nome").
    ''' Se il programma è già aperto, il comando viene passato alla copia in esecuzione con WM_COPYDATA
    ''' (alla sua finestra nascosta "FenceAlternativeVB.Messages") e il nuovo processo si chiude.
    ''' </summary>
    Friend NotInheritable Class CommandRelay

        Private Sub New()
        End Sub

        Public Const Argument As String = "--comando"

        Public Const NewFence As String = "nuovo-contenitore"
        Public Const NewLinksFence As String = "nuovo-contenitore-collegamenti"
        Public Const NewFolderFence As String = "nuovo-contenitore-cartella"
        Public Const Settings As String = "impostazioni"
        Public Const About As String = "informazioni"
        Public Const ManageSnapshots As String = "gestisci-istantanee"
        Public Const SaveSnapshot As String = "salva-istantanea"
        Public Const RestoreBaseSnapshot As String = "ripristina-istantanea-base"

        ''' <summary>
        ''' Comandi accettati (dalla riga di comando e da WM_COPYDATA): ogni comando del menu del desktop
        ''' (DesktopContextMenu) va aggiunto anche qui, altrimenti la seconda copia non lo riconosce.
        ''' </summary>
        Public Shared ReadOnly All As String() = {NewFence, NewLinksFence, NewFolderFence, Settings, About, ManageSnapshots, SaveSnapshot, RestoreBaseSnapshot}

        Public Const WindowCaption As String = "FenceAlternativeVB.Messages"
        Public Const WM_COPYDATA As Integer = &H4A
        Private Shared ReadOnly Signature As New IntPtr(&H46454E43) ' "FENC"

        <StructLayout(LayoutKind.Sequential)>
        Private Structure COPYDATASTRUCT
            Public dwData As IntPtr
            Public cbData As Integer
            Public lpData As IntPtr
        End Structure

        <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function FindWindow(className As String, windowName As String) As IntPtr
        End Function

        <DllImport("user32.dll")>
        Private Shared Function SendMessageTimeout(hWnd As IntPtr, msg As Integer, wParam As IntPtr, ByRef lParam As COPYDATASTRUCT,
            flags As UInteger, timeout As UInteger, <Out> ByRef result As IntPtr) As IntPtr
        End Function

        <DllImport("user32.dll")>
        Private Shared Function AllowSetForegroundWindow(processId As Integer) As Boolean
        End Function

        ''' <summary>Comando dagli argomenti della riga di comando, o null.</summary>
        Public Shared Function FromArgs(args As String()) As String
            If args.Length < 2 OrElse args(0) <> Argument Then Return Nothing
            Dim cmd = args(1).Trim().ToLowerInvariant()
            Return If(Array.IndexOf(All, cmd) >= 0, cmd, Nothing)
        End Function

        ''' <summary>Passa il comando alla copia già aperta. Restituisce false se non c'è (o non risponde).</summary>
        Public Shared Function TrySend(command As String) As Boolean
            Dim hwnd = FindWindow(Nothing, WindowCaption)
            If hwnd = IntPtr.Zero Then Return False
            ' il processo lanciato da Esplora file può cedere il primo piano: così le finestre del programma compaiono davanti
            AllowSetForegroundWindow(-1) ' ASFW_ANY
            Dim text = Marshal.StringToHGlobalUni(command)
            Try
                Dim data As New COPYDATASTRUCT With {.dwData = Signature, .cbData = (command.Length + 1) * 2, .lpData = text}
                Dim result As IntPtr
                Dim ok = SendMessageTimeout(hwnd, WM_COPYDATA, IntPtr.Zero, data, &H2UI, 5000UI, result) ' SMTO_ABORTIFHUNG
                Return ok <> IntPtr.Zero AndAlso result <> IntPtr.Zero
            Finally
                Marshal.FreeHGlobal(text)
            End Try
        End Function

        ''' <summary>Riprova per qualche secondo (la copia aperta potrebbe essere ancora in avvio).</summary>
        Public Shared Function TrySendWithRetry(command As String, milliseconds As Integer) As Boolean
            Dim untilTime = Environment.TickCount64 + milliseconds
            Do
                If TrySend(command) Then Return True
                Thread.Sleep(300)
            Loop While Environment.TickCount64 < untilTime
            Return False
        End Function

        ''' <summary>Legge il comando da un messaggio WM_COPYDATA ricevuto (null se non è nostro).</summary>
        Public Shared Function Read(lParam As IntPtr) As String
            Try
                Dim data = Marshal.PtrToStructure(Of COPYDATASTRUCT)(lParam)
                If data.dwData <> Signature OrElse data.lpData = IntPtr.Zero OrElse data.cbData <= 0 OrElse data.cbData > 512 Then Return Nothing
                Dim cmd = Marshal.PtrToStringUni(data.lpData, data.cbData \ 2).TrimEnd(ChrW(0))
                Return If(Array.IndexOf(All, cmd) >= 0, cmd, Nothing)
            Catch
                Return Nothing
            End Try
        End Function

    End Class

End Namespace
