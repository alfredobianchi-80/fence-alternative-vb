Imports System
Imports System.IO
Imports System.Net.Http
Imports System.Text
Imports System.Threading.Tasks

Namespace Util

    ''' <summary>
    ''' Lettura di un file di testo da un indirizzo http(s):// oppure da un percorso (cartella di rete \\server\…
    ''' o locale), sempre fuori dal thread dell'interfaccia e con un tempo massimo: una rete che non risponde
    ''' non deve bloccare il programma. Usata per l'elenco collegamenti di base (e in seguito per gli aggiornamenti).
    ''' </summary>
    Friend NotInheritable Class RemoteFile

        Private Sub New()
        End Sub

        Public Shared Function IsHttp(source As String) As Boolean
            Dim s = If(source, "").Trim()
            Return s.StartsWith("http://", StringComparison.OrdinalIgnoreCase) OrElse s.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>Indirizzo http:// senza cifratura (le Impostazioni consigliano https://).</summary>
        Public Shared Function IsPlainHttp(source As String) As Boolean
            Return If(source, "").Trim().StartsWith("http://", StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>Testo del file. Eccezione se non si legge entro il tempo indicato.</summary>
        Public Shared Async Function ReadTextAsync(source As String, timeout As TimeSpan) As Task(Of String)
            Dim s = If(source, "").Trim()
            If IsHttp(s) Then
                ' proxy di sistema e credenziali di Windows (reti aziendali)
                Using handler As New HttpClientHandler With {.UseDefaultCredentials = True}
                    Using client As New HttpClient(handler) With {.Timeout = timeout}
                        Return Await client.GetStringAsync(s).ConfigureAwait(True)
                    End Using
                End Using
            End If
            Dim path = Environment.ExpandEnvironmentVariables(s)
            Dim read = Task.Run(Function() File.ReadAllText(path, Encoding.UTF8))
            Dim first = Await Task.WhenAny(read, Task.Delay(timeout)).ConfigureAwait(True)
            If first IsNot read Then Throw New TimeoutException($"Nessuna risposta da {path} in {timeout.TotalSeconds:0} secondi.")
            Return Await read.ConfigureAwait(True)
        End Function

    End Class

End Namespace
