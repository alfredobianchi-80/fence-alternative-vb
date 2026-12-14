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
            e.Origin = "" ' una copia (es. "Duplica" di un elemento di base) è sempre locale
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

        ''' <summary>
        ''' Mette in ordine alfabetico (nome mostrato) gli elementi personali della categoria, negli stessi posti
        ''' dell'elenco che occupavano; quelli dell'elenco di base non si spostano. Restituisce False se non cambia niente.
        ''' </summary>
        Public Function SortCategory(category As String) As Boolean
            Dim cat = If(category, "").Trim()
            Dim slots As New List(Of Integer)()
            For i As Integer = 0 To _data.Entries.Count - 1
                Dim e = _data.Entries(i)
                If Not IsRemote(e) AndAlso String.Equals(e.Category.Trim(), cat, StringComparison.CurrentCultureIgnoreCase) Then slots.Add(i)
            Next
            If slots.Count < 2 Then Return False
            Dim current = slots.Select(Function(i) _data.Entries(i)).ToList()
            Dim sorted = current.OrderBy(Function(e) DisplayName(e), StringComparer.CurrentCultureIgnoreCase).ToList()
            If current.SequenceEqual(sorted) Then Return False
            For k As Integer = 0 To slots.Count - 1
                _data.Entries(slots(k)) = sorted(k)
            Next
            Return True
        End Function

        ' ---------------------------------------------------------------- Elenco di base (da rete)

        ''' <summary>Elemento arrivato dall'elenco di base: in sola lettura (si duplica per personalizzarlo).</summary>
        Public Shared Function IsRemote(e As CatalogEntry) As Boolean
            Return e IsNot Nothing AndAlso Not String.IsNullOrEmpty(e.Origin)
        End Function

        ''' <summary>Risultato dell'unione dell'elenco di base in quello locale.</summary>
        Public NotInheritable Class MergeResult
            Public Property Added As Integer
            Public Property Changed As Integer
            Public Property Removed As Integer
            Public Property Total As Integer
            ''' <summary>Elementi cambiati (le loro copie nei contenitori si possono riallineare).</summary>
            Public Property ChangedIds As New List(Of String)()
        End Class

        ''' <summary>
        ''' Porta nell'elenco gli elementi dell'elenco di base, riconosciuti dall'identificatore: aggiunge i nuovi,
        ''' sostituisce i cambiati, toglie quelli non più presenti (anche di una fonte precedente). Gli elementi locali
        ''' non vengono toccati; un elemento remoto con lo stesso identificatore di uno locale viene ignorato.
        ''' L'elenco risultante ha prima gli elementi di base (nel loro ordine), poi quelli locali. Non salva.
        ''' </summary>
        Public Function Merge(remote As CatalogFileData, origin As String) As MergeResult
            Dim result As New MergeResult()
            Dim local = _data.Entries.Where(Function(e) Not IsRemote(e)).ToList()
            Dim localIds As New HashSet(Of String)(local.Select(Function(e) e.Id), StringComparer.OrdinalIgnoreCase)
            Dim oldRemote = _data.Entries.Where(Function(e) IsRemote(e)).ToDictionary(Function(e) e.Id, StringComparer.OrdinalIgnoreCase)
            Dim incoming As New List(Of CatalogEntry)()
            Dim seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each r In remote.Entries
                If localIds.Contains(r.Id) OrElse Not seen.Add(r.Id) Then Continue For
                Dim e = r.Clone()
                e.Origin = origin
                e.Link.SourceId = ""
                Dim old As CatalogEntry = Nothing
                If Not oldRemote.TryGetValue(e.Id, old) Then
                    result.Added += 1
                ElseIf Not SameContent(old, e) Then
                    result.Changed += 1
                    result.ChangedIds.Add(e.Id)
                    ClearIcons(e.Id)
                End If
                incoming.Add(e)
            Next
            For Each id In oldRemote.Keys
                If seen.Contains(id) Then Continue For
                result.Removed += 1
                ClearIcons(id)
            Next
            _data.Entries = incoming.Concat(local).ToList()
            result.Total = incoming.Count
            Return result
        End Function

        ''' <summary>Toglie tutti gli elementi dell'elenco di base (fonte tolta dalle Impostazioni). Non salva.</summary>
        Public Function RemoveRemote() As Integer
            Dim ids = _data.Entries.Where(Function(e) IsRemote(e)).Select(Function(e) e.Id).ToList()
            For Each id In ids
                Remove(id)
            Next
            Return ids.Count
        End Function

        Private Shared Function SameContent(a As CatalogEntry, b As CatalogEntry) As Boolean
            Return String.Equals(System.Text.Json.JsonSerializer.Serialize(a), System.Text.Json.JsonSerializer.Serialize(b), StringComparison.Ordinal)
        End Function

        ''' <summary>Elenco da esportare: copie degli elementi indicati, senza provenienza (diventano un elenco di base).</summary>
        Public Shared Function ForExport(entries As IEnumerable(Of CatalogEntry)) As CatalogFileData
            Dim data As New CatalogFileData()
            For Each e In entries
                Dim c = e.Clone()
                c.Origin = ""
                c.Link.SourceId = ""
                data.Entries.Add(c)
            Next
            Return data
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
