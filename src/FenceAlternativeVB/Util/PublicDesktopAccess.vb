Imports System
Imports System.ComponentModel
Imports System.Diagnostics
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Security.AccessControl
Imports System.Security.Principal
Imports FenceAlternative.Shell

Namespace Util

    ''' <summary>
    ''' Permesso di cambiare gli attributi dei file del desktop comune (C:\Users\Public\Desktop).
    ''' Serve per nascondere le icone comuni messe nei contenitori. Si concede una sola volta,
    ''' con la conferma di amministratore di Windows, e vale solo per l'utente corrente e solo per gli attributi.
    ''' </summary>
    Friend NotInheritable Class PublicDesktopAccess

        Private Sub New()
        End Sub

        Public Const GrantArgument As String = "--concedi-desktop-comune"
        Public Const RevokeArgument As String = "--revoca-desktop-comune"

        Private Const FILE_WRITE_ATTRIBUTES As UInteger = &H100UI
        Private Const FILE_SHARE_ALL As UInteger = &H7UI
        Private Const OPEN_EXISTING As UInteger = 3UI
        Private Const FILE_FLAG_BACKUP_SEMANTICS As UInteger = &H2000000UI

        <DllImport("kernel32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Private Shared Function CreateFile(name As String, access As UInteger, share As UInteger, security As IntPtr, disposition As UInteger, flags As UInteger, template As IntPtr) As IntPtr
        End Function

        <DllImport("kernel32.dll")>
        Private Shared Function CloseHandle(handle As IntPtr) As Boolean
        End Function

        ''' <summary>L'utente corrente può già cambiare gli attributi nel desktop comune?</summary>
        Public Shared Function HasAccess() As Boolean
            Dim dir = DesktopFolders.PublicDesktop
            If String.IsNullOrEmpty(dir) OrElse Not Directory.Exists(dir) Then Return False
            Dim h = CreateFile(dir, FILE_WRITE_ATTRIBUTES, FILE_SHARE_ALL, IntPtr.Zero, OPEN_EXISTING, FILE_FLAG_BACKUP_SEMANTICS, IntPtr.Zero)
            If h = IntPtr.Zero OrElse h = New IntPtr(-1) Then Return False
            CloseHandle(h)
            Return True
        End Function

        ''' <summary>
        ''' Riavvia il programma con i diritti di amministratore solo per concedere il permesso all'utente corrente.
        ''' Restituisce true se il permesso risulta concesso.
        ''' </summary>
        Public Shared Function RequestGrant() As Boolean
            Return RunElevated(GrantArgument) AndAlso HasAccess()
        End Function

        ''' <summary>Toglie il permesso (con la conferma di amministratore). Restituisce true se risulta tolto.</summary>
        Public Shared Function RequestRevoke() As Boolean
            Return RunElevated(RevokeArgument) AndAlso Not HasAccess()
        End Function

        ''' <summary>Riavvia il programma con i diritti di amministratore e l'argomento indicato, e attende la fine.</summary>
        Private Shared Function RunElevated(argument As String) As Boolean
            Try
                Dim sid = WindowsIdentity.GetCurrent().User?.Value
                If sid Is Nothing Then Return False
                Dim exe = If(Environment.ProcessPath, Process.GetCurrentProcess().MainModule.FileName)
                Using p = Process.Start(New ProcessStartInfo(exe, $"{argument} {sid}") With {
                    .UseShellExecute = True,
                    .Verb = "runas"
                }) ' conferma di amministratore (UAC)
                    p?.WaitForExit()
                    Log.Info($"Permesso desktop comune ({argument}): codice {p?.ExitCode}")
                    Return p IsNot Nothing AndAlso p.ExitCode = 0
                End Using
            Catch ex As Win32Exception
                Log.Info($"Permesso desktop comune ({argument}): conferma di amministratore annullata")
                Return False
            Catch ex As Exception
                Log.Error($"Permesso desktop comune ({argument})", ex)
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Eseguito nel processo con diritti di amministratore: aggiunge alla cartella del desktop comune
        ''' (ereditato da file e sottocartelle) il permesso "Scrittura attributi" per l'utente indicato.
        ''' </summary>
        Public Shared Function GrantElevated(sid As String) As Integer
            Return ChangeRule(sid, add:=True)
        End Function

        ''' <summary>Eseguito con diritti di amministratore: toglie il permesso "Scrittura attributi" dato in precedenza.</summary>
        Public Shared Function RevokeElevated(sid As String) As Integer
            Return ChangeRule(sid, add:=False)
        End Function

        Private Shared Function ChangeRule(sid As String, add As Boolean) As Integer
            Try
                Dim dir As New DirectoryInfo(DesktopFolders.PublicDesktop)
                Dim acl = dir.GetAccessControl()
                Dim rule As New FileSystemAccessRule(New SecurityIdentifier(sid),
                    FileSystemRights.WriteAttributes,
                    InheritanceFlags.ContainerInherit Or InheritanceFlags.ObjectInherit,
                    PropagationFlags.None, AccessControlType.Allow)
                If add Then
                    acl.AddAccessRule(rule)
                Else
                    acl.RemoveAccessRule(rule) ' toglie solo questo diritto, lasciando il resto invariato
                End If
                dir.SetAccessControl(acl)
                Log.Info($"Permesso ""Scrittura attributi"" {If(add, "concesso a", "tolto a")} {sid} su {dir.FullName}")
                Return 0
            Catch ex As Exception
                Log.Error("Assegnazione del permesso sul desktop comune", ex)
                Return 1
            End Try
        End Function

    End Class

End Namespace
