Imports System
Imports FenceAlternative.Localization
Imports Microsoft.Win32

Namespace Util

    ''' <summary>
    ''' Voce "Fence Alternative VB" nel menu del clic destro sul desktop, con un sottomenu di comandi.
    ''' Scritta in HKCU\Software\Classes\DesktopBackground\Shell (nessun diritto di amministratore).
    ''' Su Windows 11 compare nel menu classico ("Mostra altre opzioni").
    ''' </summary>
    Friend NotInheritable Class DesktopContextMenu

        Private Sub New()
        End Sub

        Private Const Key As String = "Software\Classes\DesktopBackground\Shell\FenceAlternativeVB"
        Private Const SeparatorBefore As Integer = &H20 ' ECF_SEPARATORBEFORE
        Private Const SeparatorAfter As Integer = &H40  ' ECF_SEPARATORAFTER

        Private Shared ReadOnly Property Exe As String
            Get
                Return If(Environment.ProcessPath, System.Windows.Forms.Application.ExecutablePath)
            End Get
        End Property

        ''' <summary>Scrive (o riscrive: lingua, percorso dell'exe) la voce se attiva, la toglie se non lo è.</summary>
        Public Shared Sub Apply(enabled As Boolean)
            If enabled Then
                Install()
            Else
                Remove()
            End If
        End Sub

        Private Shared Sub Install()
            Try
                Registry.CurrentUser.DeleteSubKeyTree(Key, throwOnMissingSubKey:=False) ' niente voci vecchie
                Using root = Registry.CurrentUser.CreateSubKey(Key)
                    root.SetValue("MUIVerb", Program.DisplayName)
                    root.SetValue("Icon", $"""{Exe}"",0")
                    root.SetValue("SubCommands", "")
                    ' l'ordine nel sottomenu segue il nome delle sottochiavi
                    Add(root, "01", CommandRelay.NewFence, L.T("menu.newFence"), 0)
                    Add(root, "01b", CommandRelay.NewLinksFence, L.T("menu.newLinksFenceDesktop"), 0)
                    Add(root, "01c", CommandRelay.NewFolderFence, L.T("menu.newFolderFenceDesktop"), SeparatorAfter)
                    Add(root, "02", CommandRelay.Settings, L.T("menu.settings"), 0)
                    Add(root, "03", CommandRelay.About, L.T("menu.about"), 0)
                    Add(root, "04", CommandRelay.ManageSnapshots, L.T("menu.manageSnapshots"), SeparatorBefore)
                    Add(root, "05", CommandRelay.SaveSnapshot, L.T("menu.saveSnapshot"), 0)
                    Add(root, "06", CommandRelay.RestoreBaseSnapshot, L.T("menu.restoreBase"), 0)
                End Using
            Catch ex As Exception
                Log.Error("Scrittura della voce nel menu del desktop", ex)
            End Try
        End Sub

        Private Shared Sub Add(root As RegistryKey, order As String, command As String, text As String, flags As Integer)
            Using item = root.CreateSubKey($"shell\{order}-{command}")
                item.SetValue("MUIVerb", text)
                If flags <> 0 Then item.SetValue("CommandFlags", flags, RegistryValueKind.DWord)
                Using cmd = item.CreateSubKey("command")
                    cmd.SetValue("", $"""{Exe}"" {CommandRelay.Argument} {command}")
                End Using
            End Using
        End Sub

        Public Shared Sub Remove()
            Try
                Registry.CurrentUser.DeleteSubKeyTree(Key, throwOnMissingSubKey:=False)
            Catch ex As Exception
                Log.Error("Rimozione della voce nel menu del desktop", ex)
            End Try
        End Sub

    End Class

End Namespace
