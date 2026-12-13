Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports FenceAlternative.Model
Imports FenceAlternative.Shell

Namespace Fences

    ''' <summary>
    ''' Elenco dei collegamenti predefiniti (elenco.json): elementi pronti da aggiungere ai contenitori di collegamenti
    ''' con "Nuovo collegamento da elenco…". Ogni elemento aggiunto diventa una copia indipendente (voce di
    ''' collegamenti.json) che ricorda da quale elemento viene (ProgramLink.SourceId), per "Aggiorna dall'elenco".
    ''' </summary>
    Friend NotInheritable Class LinkCatalog

        Private _data As New CatalogFileData()
        ' icone già preparate, per elemento e dimensione (liberate quando l'elemento cambia)
        Private ReadOnly _icons As New Dictionary(Of (String, Integer), Bitmap)()

        Public Event Changed As EventHandler

        Public Sub Load()
            _data = Storage.LoadCatalog()
            ClearIcons()
        End Sub

        Public Sub Save()
            Storage.SaveCatalog(_data)
            RaiseEvent Changed(Me, EventArgs.Empty)
        End Sub

        Public ReadOnly Property Entries As IReadOnlyList(Of CatalogEntry)
            Get
                Return _data.Entries
            End Get
        End Property

        Public Function Find(id As String) As CatalogEntry
            If String.IsNullOrEmpty(id) Then Return Nothing
            Return _data.Entries.FirstOrDefault(Function(e) String.Equals(e.Id, id, StringComparison.OrdinalIgnoreCase))
        End Function

        ''' <summary>Categorie usate, in ordine alfabetico.</summary>
        Public Function Categories() As List(Of String)
            Return _data.Entries.Select(Function(e) e.Category.Trim()).Where(Function(c) c.Length > 0) _
                                .Distinct(StringComparer.CurrentCultureIgnoreCase) _
                                .OrderBy(Function(c) c, StringComparer.CurrentCultureIgnoreCase).ToList()
        End Function

        ''' <summary>Aggiunge una copia dell'elemento (con un nuovo identificatore) e la restituisce.</summary>
        Public Function Add(entry As CatalogEntry, Optional afterId As String = Nothing) As CatalogEntry
            Dim e = entry.Clone()
            e.Id = Guid.NewGuid().ToString("N")
            e.Link.SourceId = ""
            Dim index = _data.Entries.FindIndex(Function(x) String.Equals(x.Id, afterId, StringComparison.OrdinalIgnoreCase))
            If index >= 0 Then
                _data.Entries.Insert(index + 1, e)
            Else
                _data.Entries.Add(e)
            End If
            Return e
        End Function

        ''' <summary>Sostituisce i dati dell'elemento con lo stesso identificatore.</summary>
        Public Sub Replace(entry As CatalogEntry)
            Dim index = _data.Entries.FindIndex(Function(x) String.Equals(x.Id, entry.Id, StringComparison.OrdinalIgnoreCase))
            If index < 0 Then Return
            Dim e = entry.Clone()
            e.Link.SourceId = ""
            _data.Entries(index) = e
            ClearIcons(e.Id)
        End Sub

        Public Sub Remove(id As String)
            _data.Entries.RemoveAll(Function(x) String.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase))
            ClearIcons(id)
        End Sub

        ''' <summary>Sposta l'elemento prima (-1) o dopo (+1) il vicino della stessa categoria (l'ordine mostrato).</summary>
        Public Function Move(id As String, delta As Integer) As Boolean
            Dim list = _data.Entries
            Dim index = list.FindIndex(Function(x) String.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase))
            If index < 0 Then Return False
            Dim category = list(index).Category.Trim()
            Dim other As Integer = index + delta
            While other >= 0 AndAlso other < list.Count AndAlso
                  Not String.Equals(list(other).Category.Trim(), category, StringComparison.CurrentCultureIgnoreCase)
                other += delta
            End While
            If other < 0 OrElse other >= list.Count Then Return False
            Dim tmp = list(index)
            list(index) = list(other)
            list(other) = tmp
            Return True
        End Function

        ' ---------------------------------------------------------------- Nome e icona

        ''' <summary>Nome mostrato: quello scelto, altrimenti quello del file o dell'indirizzo.</summary>
        Public Shared Function DisplayName(e As CatalogEntry) As String
            If Not String.IsNullOrWhiteSpace(e.Link.Name) Then Return e.Link.Name.Trim()
            If String.IsNullOrWhiteSpace(e.Link.Path) Then Return "?"
            Return LinkItems.FallbackName(Environment.ExpandEnvironmentVariables(e.Link.Path))
        End Function

        ''' <summary>Testo del percorso da mostrare (con i parametri).</summary>
        Public Shared Function PathText(e As CatalogEntry) As String
            If Not String.IsNullOrEmpty(e.Link.ShortcutData) Then Return "(.lnk)"
            Return (e.Link.Path & " " & e.Link.Arguments).Trim()
        End Function

        ''' <summary>
        ''' Icona dell'elemento (della cache: non va liberata): quella salvata, altrimenti quella del programma o del
        ''' file (generica sulla rete e per indirizzi e collegamenti salvati interi).
        ''' </summary>
        Public Function Icon(e As CatalogEntry, sizePx As Integer) As Bitmap
            Dim key = (e.Id, sizePx)
            Dim cached As Bitmap = Nothing
            If _icons.TryGetValue(key, cached) Then Return cached
            Dim result = IconPicker.FromPngBase64(e.IconPng, sizePx)
            If result Is Nothing Then
                Dim sys As Bitmap
                If Not String.IsNullOrEmpty(e.Link.ShortcutData) Then
                    sys = ShellItems.GetIcon("collegamento.lnk", sizePx, generic:=True)
                ElseIf LinkItems.IsUrl(e.Link.Path) Then
                    sys = ShellItems.GetIcon("collegamento.url", sizePx, generic:=True)
                Else
                    Dim p = Environment.ExpandEnvironmentVariables(If(e.Link.Path, ""))
                    sys = If(p.Length = 0, Nothing,
                                ShellItems.GetIcon(p, sizePx, generic:=LinkItems.IsNetworkPath(p) OrElse Not ShellItems.Exists(p)))
                End If
                result = If(sys Is Nothing, Nothing, New Bitmap(sys))
            End If
            _icons(key) = result
            Return result
        End Function

        Private Sub ClearIcons(Optional id As String = Nothing)
            For Each k In _icons.Keys.ToList()
                If id IsNot Nothing AndAlso Not String.Equals(k.Item1, id, StringComparison.OrdinalIgnoreCase) Then Continue For
                _icons(k)?.Dispose()
                _icons.Remove(k)
            Next
        End Sub

    End Class

End Namespace
