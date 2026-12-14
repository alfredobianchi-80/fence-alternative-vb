Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms
Imports FenceAlternative.Fences
Imports FenceAlternative.Localization
Imports FenceAlternative.Model

Namespace UI

    ''' <summary>Riempimento comune dell'elenco dei collegamenti nelle finestre "Elenco collegamenti" e "Nuovo collegamento da elenco".</summary>
    Friend NotInheritable Class CatalogListView

        Private Sub New()
        End Sub

        ''' <summary>Lato delle icone nell'elenco (una volta e mezzo le piccole icone di sistema).</summary>
        Public Shared ReadOnly Property IconPx As Integer
            Get
                Return Math.Max(16, SystemInformation.SmallIconSize.Height * 3 \ 2)
            End Get
        End Property

        ''' <summary>Colonne Nome, Percorso, Descrizione e lista delle immagini (da chiamare una volta).</summary>
        Public Shared Sub Setup(list As ListView, images As ImageList)
            images.ColorDepth = ColorDepth.Depth32Bit
            images.ImageSize = New Size(IconPx, IconPx)
            list.SmallImageList = images
            list.View = View.Details
            list.FullRowSelect = True
            list.HideSelection = False
            list.Columns.Clear()
            list.Columns.Add(L.T("catalog.colName"), 200)
            list.Columns.Add(L.T("catalog.colDescription"), 220)
            list.Columns.Add(L.T("catalog.colPath"), 260)
            list.Columns.Add(L.T("catalog.colOrigin"), 110)
        End Sub

        ''' <summary>
        ''' Mostra gli elementi che contengono il testo cercato (in nome, percorso, descrizione o categoria), raggruppati
        ''' per categoria in ordine alfabetico (quelli senza categoria in fondo), e seleziona quelli indicati.
        ''' </summary>
        ''' <param name="hide">Elementi da non mostrare ("Mostra solo disponibili"), o null.</param>
        Public Shared Sub Fill(list As ListView, images As ImageList, catalog As LinkCatalog, filter As String, selectIds As IEnumerable(Of String),
                               Optional hide As ISet(Of String) = Nothing)
            Dim keep As New HashSet(Of String)(If(selectIds, Enumerable.Empty(Of String)()), StringComparer.OrdinalIgnoreCase)
            filter = If(filter, "").Trim()
            list.BeginUpdate()
            Try
                list.Items.Clear()
                list.Groups.Clear()
                images.Images.Clear()
                Dim shown = catalog.Entries.Where(Function(e) Matches(e, filter) AndAlso (hide Is Nothing OrElse Not hide.Contains(e.Id))).ToList()
                Dim categories = shown.Select(Function(e) e.Category.Trim()).Where(Function(c) c.Length > 0) _
                                      .Distinct(StringComparer.CurrentCultureIgnoreCase) _
                                      .OrderBy(Function(c) c, StringComparer.CurrentCultureIgnoreCase).ToList()
                Dim groups As New Dictionary(Of String, ListViewGroup)(StringComparer.CurrentCultureIgnoreCase)
                For Each c In categories
                    groups(c) = list.Groups.Add(c, c)
                Next
                Dim none As ListViewGroup = Nothing
                If categories.Count > 0 AndAlso shown.Any(Function(e) e.Category.Trim().Length = 0) Then
                    none = list.Groups.Add("", L.T("catalog.noCategory"))
                End If
                list.ShowGroups = categories.Count > 0
                For Each e In shown
                    Dim img = catalog.Icon(e, IconPx)
                    Dim imageIndex As Integer = -1
                    If img IsNot Nothing Then
                        images.Images.Add(img)
                        imageIndex = images.Images.Count - 1
                    End If
                    Dim item As New ListViewItem(LinkCatalog.DisplayName(e), imageIndex) With {.Tag = e.Id}
                    item.SubItems.Add(e.Description)
                    item.SubItems.Add(LinkCatalog.PathText(e))
                    item.SubItems.Add(L.T(If(LinkCatalog.IsRemote(e), "catalog.originRemote", "catalog.originLocal")))
                    Dim c = e.Category.Trim()
                    If c.Length > 0 Then
                        item.Group = groups(c)
                    ElseIf none IsNot Nothing Then
                        item.Group = none
                    End If
                    item.Selected = keep.Contains(e.Id)
                    list.Items.Add(item)
                Next
            Finally
                list.EndUpdate()
            End Try
            Dim first = list.SelectedItems.Cast(Of ListViewItem)().FirstOrDefault()
            If first IsNot Nothing Then
                first.Focused = True
                first.EnsureVisible()
            End If
        End Sub

        Private Shared Function Matches(e As CatalogEntry, filter As String) As Boolean
            If filter.Length = 0 Then Return True
            For Each value In {LinkCatalog.DisplayName(e), e.Link.Path, e.Link.Arguments, e.Description, e.Category}
                If value IsNot Nothing AndAlso value.IndexOf(filter, StringComparison.CurrentCultureIgnoreCase) >= 0 Then Return True
            Next
            Return False
        End Function

        ''' <summary>Elementi selezionati, nell'ordine dell'elenco.</summary>
        Public Shared Function Selected(list As ListView, catalog As LinkCatalog) As List(Of CatalogEntry)
            Dim ids As New HashSet(Of String)(list.SelectedItems.Cast(Of ListViewItem)().Select(Function(i) CStr(i.Tag)), StringComparer.OrdinalIgnoreCase)
            Return catalog.Entries.Where(Function(e) ids.Contains(e.Id)).ToList()
        End Function

    End Class

End Namespace
