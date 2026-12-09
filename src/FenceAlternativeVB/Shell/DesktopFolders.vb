Imports System
Imports System.IO
Imports Microsoft.Win32

Namespace Shell

    ''' <summary>Cartelle del desktop e impostazioni di Esplora risorse che influiscono sul programma.</summary>
    Friend NotInheritable Class DesktopFolders

        Private Sub New()
        End Sub

        Public Shared ReadOnly Property UserDesktop As String =
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)

        Public Shared ReadOnly Property PublicDesktop As String =
            Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory)

        Private Shared Function SameDir(a As String, b As String) As Boolean
            Return a IsNot Nothing AndAlso String.Equals(Path.TrimEndingDirectorySeparator(a), Path.TrimEndingDirectorySeparator(b), StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>Elemento che si trova direttamente sul desktop dell'utente (non in una sottocartella).</summary>
        Public Shared Function IsOnUserDesktop(path As String) As Boolean
            Return SameDir(IO.Path.GetDirectoryName(path), UserDesktop)
        End Function

        Public Shared Function IsOnPublicDesktop(path As String) As Boolean
            Return Not String.IsNullOrEmpty(PublicDesktop) AndAlso SameDir(IO.Path.GetDirectoryName(path), PublicDesktop)
        End Function

        ''' <summary>Elemento del desktop: sul desktop dell'utente o su quello comune.</summary>
        Public Shared Function IsDesktopItem(path As String) As Boolean
            Return IsOnUserDesktop(path) OrElse IsOnPublicDesktop(path)
        End Function

        ''' <summary>"Elementi nascosti" attivo in Esplora file: i file nascosti restano visibili sul desktop.</summary>
        Public Shared Function ShowHiddenFilesEnabled() As Boolean
            Try
                Dim ss As New FenceAlternative.Native.SHELLSTATE()
                FenceAlternative.Native.ShellNative.SHGetSetSettings(ss, FenceAlternative.Native.ShellNative.SSF_SHOWALLOBJECTS, False)
                Return (ss.Flags1 And 1UI) <> 0UI
            Catch
                Try
                    Using k = Registry.CurrentUser.OpenSubKey("Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced")
                        Dim v = k?.GetValue("Hidden")
                        Return TypeOf v Is Integer AndAlso DirectCast(v, Integer) = 1
                    End Using
                Catch
                    Return False
                End Try
            End Try
        End Function

        ''' <summary>
        ''' Attiva o disattiva "Elementi nascosti" con la funzione di Windows dedicata
        ''' (la stessa del menu di Esplora file: le finestre aperte vengono avvisate).
        ''' </summary>
        Public Shared Function SetShowHiddenFiles(show As Boolean) As Boolean
            Try
                Dim ss As New FenceAlternative.Native.SHELLSTATE With {.Flags1 = If(show, 1UI, 0UI)}
                FenceAlternative.Native.ShellNative.SHGetSetSettings(ss, FenceAlternative.Native.ShellNative.SSF_SHOWALLOBJECTS, True)
                FenceAlternative.Native.ShellNative.SHChangeNotify(FenceAlternative.Native.ShellNative.SHCNE_ASSOCCHANGED, 0UI, IntPtr.Zero, IntPtr.Zero)
                FenceAlternative.Util.Log.Info($"""Elementi nascosti"" {If(show, "attivato", "disattivato")}")
                Return ShowHiddenFilesEnabled() = show
            Catch ex As Exception
                FenceAlternative.Util.Log.Error("Modifica di ""Elementi nascosti""", ex)
                Return False
            End Try
        End Function

        ''' <summary>Il desktop è dentro una cartella sincronizzata con OneDrive.</summary>
        Public Shared Function IsDesktopOnOneDrive() As Boolean
            For Each name In {"OneDrive", "OneDriveConsumer", "OneDriveCommercial"}
                Dim root = Environment.GetEnvironmentVariable(name)
                If Not String.IsNullOrEmpty(root) AndAlso UserDesktop.StartsWith(root, StringComparison.OrdinalIgnoreCase) Then Return True
            Next
            Return False
        End Function

    End Class

End Namespace
