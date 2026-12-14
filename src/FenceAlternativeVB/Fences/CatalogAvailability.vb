Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports FenceAlternative.Model

Namespace Fences

    ''' <summary>
    ''' Verifica quali elementi dell'elenco collegamenti puntano a un file o a una cartella che non esiste ("Mostra solo
    ''' disponibili"). Si verificano solo i percorsi locali e di rete: indirizzi Internet e collegamenti salvati interi
    ''' sono sempre considerati disponibili. Tutto fuori dal thread dell'interfaccia; i percorsi con la stessa radice
    ''' (disco o \\server\condivisione) sono verificati uno dopo l'altro e, se uno non risponde entro il tempo massimo,
    ''' anche i successivi della stessa radice sono considerati non disponibili (senza aspettare di nuovo).
    ''' </summary>
    Friend NotInheritable Class CatalogAvailability

        Private Sub New()
        End Sub

        Private Shared ReadOnly Timeout As TimeSpan = TimeSpan.FromSeconds(3)

        ''' <summary>Percorso da verificare, già con le variabili espanse; null se l'elemento non si verifica.</summary>
        Public Shared Function CheckablePath(e As CatalogEntry) As String
            If e?.Link Is Nothing OrElse Not String.IsNullOrEmpty(e.Link.ShortcutData) Then Return Nothing
            Dim p = If(e.Link.Path, "").Trim().Trim(""""c)
            If p.Length = 0 OrElse LinkItems.IsUrl(p) Then Return Nothing
            p = Environment.ExpandEnvironmentVariables(p)
            Try
                If Not Path.IsPathRooted(p) Then Return Nothing
            Catch
                Return Nothing
            End Try
            Return p
        End Function

        ''' <summary>Identificatori degli elementi non disponibili.</summary>
        Public Shared Async Function FindUnavailableAsync(entries As IEnumerable(Of CatalogEntry)) As Task(Of HashSet(Of String))
            Dim items = entries.Select(Function(e) (Id:=e.Id, Path:=CheckablePath(e))).Where(Function(x) x.Path IsNot Nothing).ToList()
            Dim groups = items.GroupBy(Function(x) RootOf(x.Path), StringComparer.OrdinalIgnoreCase)
            Dim tasks = groups.Select(Function(g) CheckGroupAsync(g.ToList())).ToList()
            Dim results = Await Task.WhenAll(tasks).ConfigureAwait(True)
            Dim missing As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each r In results
                missing.UnionWith(r)
            Next
            Return missing
        End Function

        Private Shared Function RootOf(p As String) As String
            Try
                Return If(Path.GetPathRoot(p), "")
            Catch
                Return ""
            End Try
        End Function

        Private Shared Async Function CheckGroupAsync(group As List(Of (Id As String, Path As String))) As Task(Of List(Of String))
            Dim missing As New List(Of String)()
            Dim unreachable As Boolean = False
            For Each x In group
                If unreachable Then
                    missing.Add(x.Id)
                    Continue For
                End If
                Dim p = x.Path
                Dim check = Task.Run(Function() File.Exists(p) OrElse Directory.Exists(p))
                Dim first = Await Task.WhenAny(check, Task.Delay(Timeout)).ConfigureAwait(False)
                If first IsNot check Then
                    unreachable = True ' disco o server che non risponde: gli altri percorsi della stessa radice non si aspettano
                    missing.Add(x.Id)
                ElseIf Not check.Result Then
                    missing.Add(x.Id)
                End If
            Next
            Return missing
        End Function

    End Class

End Namespace
