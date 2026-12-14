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

        ''' <summary>Elementi che passano il filtro (percorsi completi), già ordinati: tutti, il limite si applica dopo la ricerca.</summary>
        Public Property Items As New List(Of String)()

        ''' <summary>Numero di elementi che passano il filtro.</summary>
        Public Property Total As Integer

        ''' <summary>Dati per la vista Dettagli, per percorso completo.</summary>
        Public Property Infos As New Dictionary(Of String, FolderEntryInfo)(StringComparer.OrdinalIgnoreCase)
    End Class

    ''' <summary>Dati di un elemento di un contenitore Cartella mostrati nella vista Dettagli.</summary>
    Friend NotInheritable Class FolderEntryInfo
        Public Property IsDirectory As Boolean
        Public Property Modified As DateTime
        ''' <summary>Dimensione in byte (0 per le cartelle).</summary>
        Public Property Size As Long
        ''' <summary>Estensione (con il punto), per il tipo.</summary>
        Public Property Extension As String = ""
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

        Public Shared Function Read(folder As String, filter As String, sort As Integer) As FolderReadResult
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
                ' data di creazione da usare (quella di modifica se la creazione è palesemente errata)
                Dim created As New Dictionary(Of FileSystemInfo, DateTime)()
                For Each e In entries
                    created(e) = EffectiveCreation(e.CreationTime, e.LastWriteTime)
                Next
                Dim byName As Comparison(Of FileSystemInfo) = Function(a, b) String.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase)
                entries.Sort(Function(a, b)
                                 ' cartelle prima dei file
                                 Dim da As Boolean = TypeOf a Is DirectoryInfo, db As Boolean = TypeOf b Is DirectoryInfo
                                 If da <> db Then Return If(da, -1, 1)
                                 Dim c As Integer
                                 Select Case sort
                                     Case 1 : c = DateTime.Compare(created(b), created(a))
                                     Case 2 : c = DateTime.Compare(created(a), created(b))
                                     Case 3 : c = String.Compare(a.Extension, b.Extension, StringComparison.OrdinalIgnoreCase)
                                     Case 4 : c = -byName(a, b) ' nome decrescente (le cartelle restano prima dei file)
                                     Case 5 : c = DateTime.Compare(b.LastWriteTime, a.LastWriteTime) ' modifica, dalla più recente
                                     Case 6 : c = DateTime.Compare(a.LastWriteTime, b.LastWriteTime) ' modifica, dalla meno recente
                                     Case Else : c = 0
                                 End Select
                                 Return If(c <> 0, c, byName(a, b))
                             End Function)
                result.Items.AddRange(entries.Select(Function(e) e.FullName))
                For Each e In entries
                    Dim fi = TryCast(e, FileInfo)
                    result.Infos(e.FullName) = New FolderEntryInfo With {
                        .IsDirectory = fi Is Nothing,
                        .Modified = e.LastWriteTime,
                        .Size = If(fi Is Nothing, 0L, fi.Length),
                        .Extension = If(fi Is Nothing, "", fi.Extension)
                    }
                Next
            Catch ex As Exception
                ' cartella non leggibile (permessi, rete caduta durante la lettura…)
                Log.Info($"Lettura della cartella {folder} non riuscita: {ex.GetType().Name}: {ex.Message}")
                result.Unreachable = True
                result.Items.Clear()
                result.Total = 0
            End Try
            Return result
        End Function

        ''' <summary>Ordinamenti: 0 nome, 1 creazione recente, 2 creazione meno recente, 3 tipo, 4 nome decrescente,
        ''' 5 modifica recente, 6 modifica meno recente.</summary>
        Public Const MaxSort As Integer = 6

        ''' <summary>
        ''' Data di creazione da usare: se è palesemente errata (prima del 1980 o più di un giorno nel futuro) si usa
        ''' quella di ultima modifica.
        ''' </summary>
        Public Shared Function EffectiveCreation(created As DateTime, modified As DateTime) As DateTime
            If created.Year < 1980 OrElse created > DateTime.Now.AddDays(1) Then Return modified
            Return created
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
