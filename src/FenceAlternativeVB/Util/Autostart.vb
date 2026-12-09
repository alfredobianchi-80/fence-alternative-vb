Imports System
Imports Microsoft.Win32

Namespace Util

    ''' <summary>
    ''' Avvio con Windows tramite la voce "FenceAlternativeVB" in HKCU\...\Run (nessun diritto di amministratore).
    ''' La fonte di verità è il registro: se l'utente la disattiva da Gestione attività, il programma lo vede.
    ''' </summary>
    Friend NotInheritable Class Autostart

        Private Sub New()
        End Sub

        Private Const RunKey As String = "Software\Microsoft\Windows\CurrentVersion\Run"
        Private Const ValueName As String = "FenceAlternativeVB"

        Private Shared ReadOnly Property Command As String
            Get
                Return $"""{If(Environment.ProcessPath, System.Windows.Forms.Application.ExecutablePath)}"""
            End Get
        End Property

        Public Shared ReadOnly Property IsEnabled As Boolean
            Get
                Try
                    Using key = Registry.CurrentUser.OpenSubKey(RunKey)
                        Dim s = TryCast(key?.GetValue(ValueName), String)
                        Return s IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(s)
                    End Using
                Catch ex As Exception
                    Log.Error("Lettura dell'avvio automatico", ex)
                    Return False
                End Try
            End Get
        End Property

        ''' <summary>Attiva o disattiva l'avvio con Windows. Restituisce false se non è riuscito.</summary>
        Public Shared Function [Set](enabled As Boolean) As Boolean
            Try
                Using key = Registry.CurrentUser.CreateSubKey(RunKey)
                    If enabled Then
                        key.SetValue(ValueName, Command, RegistryValueKind.String)
                    Else
                        key.DeleteValue(ValueName, throwOnMissingValue:=False)
                    End If
                End Using
                Log.Info($"Avvio con Windows {If(enabled, "attivato", "disattivato")}")
                Return True
            Catch ex As Exception
                Log.Error("Impostazione dell'avvio automatico", ex)
                Return False
            End Try
        End Function

        ''' <summary>Se l'avvio automatico è attivo ma punta a un altro percorso (exe spostato), lo aggiorna.</summary>
        Public Shared Sub RefreshPath()
            Try
                Using key = Registry.CurrentUser.OpenSubKey(RunKey, writable:=True)
                    Dim current = TryCast(key?.GetValue(ValueName), String)
                    If current Is Nothing OrElse String.IsNullOrWhiteSpace(current) Then Return
                    If String.Equals(current.Trim(), Command, StringComparison.OrdinalIgnoreCase) Then Return
                    key.SetValue(ValueName, Command, RegistryValueKind.String)
                    Log.Info($"Percorso dell'avvio automatico aggiornato: {current} → {Command}")
                End Using
            Catch ex As Exception
                Log.Error("Aggiornamento dell'avvio automatico", ex)
            End Try
        End Sub

    End Class

End Namespace
