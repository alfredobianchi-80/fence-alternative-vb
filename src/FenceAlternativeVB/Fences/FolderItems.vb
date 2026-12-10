Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text.RegularExpressions
Imports FenceAlternative.Shell
Imports FenceAlternative.Util

Namespace Fences

    ''' <summary>Risultato della lettura di una cartella per un contenitore Cartella.</summary>
    Friend NotInheritable Class FolderReadResult
        ''' <summary>La cartella non esiste o non è raggiungibile (es. rete non disponibile).</summary>
        Public Property Unreachable As Boolean

        ''' <summary>Elementi da mostrare (percorsi completi), già ordinati e al massimo quanti richiesto.</summary>
        Public Property Items As New List(Of String)()

        ''' <summary>Numero di elementi che passano il filtro (anche oltre il limite).</summary>
        Public Property Total As Integer
    End Class

    ''' <summary>
    ''' Lettura del contenuto di una cartella per i contenitori Cartella: esclude file nascosti e di sistema,
    ''' applica il filtro sui nomi, mette le cartelle prima dei file e ordina. Pensata per essere chiamata
    ''' fuori dal thread dell'interfaccia (una cartella di rete può bloccare per molti secondi).
    ''' </summary>
    Friend NotInheritable Class FolderItems

        Private Sub New()
        End Sub

        ''' <summary>Numero massimo di elementi mostrati in un contenitore Cartella: valore predefinito e limiti.</summary>
        Public Const DefaultMaxItems As Integer = 500
        Public Const MinMaxItems As Integer = 10
        Public Const MaxMaxItems As Integer = 2000

        ''' <summary>Valore valido del numero massimo di elementi (0 o mancante = predefinito).</summary>
        Public Shared Function ClampMaxItems(value As Integer) As Integer
            Return If(value <= 0, DefaultMaxItems, Math.Clamp(value, MinMaxItems, MaxMaxItems))
        End Function

        Public Shared Function Read(folder As String, filter As String, sort As Integer, max As Integer) As FolderReadResult
            Dim result As New FolderReadResult()
            Try
                Dim dir As New DirectoryInfo(Environment.ExpandEnvironmentVariables(If(folder, "")))
                If Not dir.Exists Then
                    result.Unreachable = True
                    Return result
                End If
                Dim patterns = ParseFilter(filter)
                Dim entries As New List(Of FileSystemInfo)()
                For Each e In dir.EnumerateFileSystemInfos()
                    If (e.Attributes And (FileAttributes.Hidden Or FileAttributes.System)) <> 0 Then Continue For
                    If patterns.Count > 0 AndAlso Not patterns.Any(Function(r) r.IsMatch(e.Name)) Then Continue For
                    entries.Add(e)
                Next
                result.Total = entries.Count
                Dim byName As Comparison(Of FileSystemInfo) = Function(a, b) String.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase)
                entries.Sort(Function(a, b)
                                 ' cartelle prima dei file
                                 Dim da As Boolean = TypeOf a Is DirectoryInfo, db As Boolean = TypeOf b Is DirectoryInfo
                                 If da <> db Then Return If(da, -1, 1)
                                 Dim c As Integer
                                 Select Case sort
                                     Case 1 : c = DateTime.Compare(b.CreationTime, a.CreationTime)
                                     Case 2 : c = DateTime.Compare(a.CreationTime, b.CreationTime)
                                     Case 3 : c = String.Compare(a.Extension, b.Extension, StringComparison.OrdinalIgnoreCase)
                                     Case 4 : c = -byName(a, b) ' nome decrescente (le cartelle restano prima dei file)
                                     Case Else : c = 0
                                 End Select
                                 Return If(c <> 0, c, byName(a, b))
                             End Function)
                result.Items.AddRange(entries.Take(max).Select(Function(e) e.FullName))
            Catch ex As Exception
                ' cartella non leggibile (permessi, rete caduta durante la lettura…)
                Log.Info($"Lettura della cartella {folder} non riuscita: {ex.GetType().Name}: {ex.Message}")
                result.Unreachable = True
                result.Items.Clear()
                result.Total = 0
            End Try
            Return result
        End Function

        ''' <summary>Filtro "*.pdf; *.docx" (separati da ; o ,) in espressioni regolari; vuoto = nessun filtro.</summary>
        Public Shared Function ParseFilter(filter As String) As List(Of Regex)
            Dim list As New List(Of Regex)()
            For Each part In If(filter, "").Split({";"c, ","c}, StringSplitOptions.RemoveEmptyEntries)
                Dim p = part.Trim()
                If p.Length = 0 Then Continue For
                Dim rx = "^" & Regex.Escape(p).Replace("\*", ".*").Replace("\?", ".") & "$"
                list.Add(New Regex(rx, RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant))
            Next
            Return list
        End Function

        ''' <summary>
        ''' La cartella non si può usare per un contenitore Cartella: il desktop (dell'utente o comune), i cui file
        ''' sono gestiti dai contenitori del desktop.
        ''' </summary>
        Public Shared Function IsDesktopFolder(folder As String) As Boolean
            Dim full As String
            Try
                full = Path.GetFullPath(Environment.ExpandEnvironmentVariables(folder)).TrimEnd("\"c)
            Catch
                Return False
            End Try
            For Each d In {DesktopFolders.UserDesktop, DesktopFolders.PublicDesktop}
                If Not String.IsNullOrEmpty(d) AndAlso String.Equals(full, d.TrimEnd("\"c), StringComparison.OrdinalIgnoreCase) Then Return True
            Next
            Return False
        End Function

    End Class

End Namespace
