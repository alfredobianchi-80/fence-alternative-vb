Imports System
Imports System.Threading
Imports System.Windows.Forms
Imports FenceAlternative.UI
Imports FenceAlternative.Util

Friend NotInheritable Class Program

    Private Sub New()
    End Sub

    ''' <summary>Nome del programma mostrato nelle finestre, nei messaggi e nel menu del desktop.</summary>
    Public Const DisplayName As String = "Fence Alternative VB"

    ''' <summary>Mutex della versione C# (FenceAlternative.exe): le due versioni non devono girare insieme.</summary>
    Private Const CSharpVersionMutex As String = "Local\FenceAlternative.SingleInstance"

    <STAThread>
    Public Shared Function Main(args As String()) As Integer
        ' avvio con diritti di amministratore solo per concedere il permesso sul desktop comune
        If args.Length = 2 AndAlso args(0) = PublicDesktopAccess.GrantArgument Then
            Return PublicDesktopAccess.GrantElevated(args(1))
        End If
        If args.Length = 2 AndAlso args(0) = PublicDesktopAccess.RevokeArgument Then
            Return PublicDesktopAccess.RevokeElevated(args(1))
        End If

        ' "--comando nome": dal menu del clic destro sul desktop; se il programma è già aperto lo esegue lui
        Dim command = CommandRelay.FromArgs(args)
        If command IsNot Nothing AndAlso CommandRelay.TrySend(command) Then Return 0

        ' "--riavvio": lanciato dal programma stesso, aspetta che la copia precedente abbia finito di chiudersi
        Dim restart As Boolean = args.Length > 0 AndAlso args(0) = RestartArgument
        Using mutex As New Mutex(False, "Local\FenceAlternativeVB.SingleInstance")
            Dim first As Boolean
            Try
                first = mutex.WaitOne(If(restart, 30000, 0))
            Catch ex As AbandonedMutexException
                first = True ' la copia precedente si è chiusa senza rilasciarlo
            End Try
            If Not first Then
                ' la copia aperta è forse ancora in avvio: riprova a passarle il comando, senza messaggi
                If command IsNot Nothing Then
                    CommandRelay.TrySendWithRetry(command, 10000)
                    Return 0
                End If
                Localization.L.Apply(Model.Storage.LoadState().Settings.Language)
                MessageBox.Show(Localization.L.T("app.alreadyRunning"), DisplayName,
                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return 0
            End If

            ' la versione C# usa le stesse icone del desktop: se è aperta, questa non parte
            Dim other As Mutex = Nothing
            If Mutex.TryOpenExisting(CSharpVersionMutex, other) Then
                other.Dispose()
                Localization.L.Apply(Model.Storage.LoadState().Settings.Language)
                MessageBox.Show(Localization.L.T("app.otherVersionRunning"), DisplayName,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                mutex.ReleaseMutex()
                Return 0
            End If

            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2)
            Try
                ' permette di creare finestre figlie dentro le finestre del desktop anche se hanno un'impostazione DPI diversa
                SetThreadDpiHostingBehavior(1) ' DPI_HOSTING_BEHAVIOR_MIXED
            Catch ex As EntryPointNotFoundException
                ' Windows 10 precedente alla 1803
            End Try
            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException)
            AddHandler Application.ThreadException, Sub(s, e) Log.Error("Eccezione non gestita", e.Exception)
            AddHandler AppDomain.CurrentDomain.UnhandledException, Sub(s, e) Log.Error("Eccezione fatale", TryCast(e.ExceptionObject, Exception))

            ' OLE serve per il trascinamento da e verso i contenitori
            Application.OleRequired()

            ' lingua dell'interfaccia (prima di creare menu e finestre)
            Localization.L.Apply(Model.Storage.LoadState().Settings.Language)

            ' contesto del thread dell'interfaccia, usato per rimandare il lavoro fuori da hook e WndProc
            SynchronizationContext.SetSynchronizationContext(New WindowsFormsSynchronizationContext())

            Log.Info($"Avvio {DisplayName} {GetType(Program).Assembly.GetName().Version} su {Environment.OSVersion}, dati in {AppPaths.DataDir}")
            Autostart.RefreshPath()
            Application.Run(New TrayApp(command))
            Log.Info("Chiusura")
            mutex.ReleaseMutex()
            Return 0
        End Using
    End Function

    ''' <summary>Argomento usato per riavviare il programma (attende la chiusura della copia precedente).</summary>
    Public Const RestartArgument As String = "--riavvio"

    <System.Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function SetThreadDpiHostingBehavior(value As Integer) As Integer
    End Function

End Class
