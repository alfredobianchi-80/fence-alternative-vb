Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports FenceAlternative.Fences
Imports FenceAlternative.Localization
Imports FenceAlternative.Model
Imports FenceAlternative.Shell
Imports FenceAlternative.Util

Namespace UI

    ''' <summary>
    ''' Gestione dell'elenco dei collegamenti predefiniti (elenco.json): nuovo, modifica, duplica, elimina, ordine;
    ''' trascinando dentro collegamenti, programmi o file si creano nuovi elementi. Ogni modifica viene salvata subito.
    ''' Dopo la modifica di un elemento propone di aggiornare le voci dei contenitori copiate da esso.
    ''' </summary>
    ''' <remarks>Controlli e disposizione in CatalogForm.Designer.vb (modificabile con l'editor grafico).</remarks>
    Friend NotInheritable Class CatalogForm

        Private ReadOnly _catalog As LinkCatalog
        Private ReadOnly _countItems As Func(Of String, Integer)
        Private ReadOnly _updateItems As Func(Of String, Integer)
        Private ReadOnly _images As New ImageList()
        Private ReadOnly _updateNow As Func(Of IWin32Window, Task)

        ''' <param name="countItems">Quante voci dei contenitori vengono dall'elemento (per la domanda dopo la modifica).</param>
        ''' <param name="updateItems">Riallinea quelle voci all'elemento modificato.</param>
        ''' <param name="updateNow">"Aggiorna ora": scarica l'elenco di base e mostra l'esito (null = pulsante nascosto).</param>
        Public Sub New(catalog As LinkCatalog, countItems As Func(Of String, Integer), updateItems As Func(Of String, Integer),
                       updateNow As Func(Of IWin32Window, Task))
            InitializeComponent()
            Icon = AppIcon.Get(SystemInformation.SmallIconSize)
            _catalog = catalog
            _countItems = countItems
            _updateItems = updateItems
            _updateNow = updateNow
            updateButton.Visible = updateNow IsNot Nothing
            CatalogListView.Setup(listView, _images)
            ApplyTexts()
            RefreshList(Nothing)
            ' l'elenco di base può cambiare mentre la finestra è aperta (aggiornamento automatico)
            AddHandler _catalog.Changed, AddressOf Catalog_Changed
        End Sub

        Private Sub Catalog_Changed(sender As Object, e As EventArgs)
            If IsDisposed Then Return
            If availableCheckBox.Checked Then
                StartAvailabilityCheck()
            Else
                RefreshList(SelectedIds())
            End If
        End Sub

        ' ---------------------------------------------------------------- Mostra solo disponibili

        ' elementi il cui file o cartella non esiste (null = verifica non ancora fatta o in corso)
        Private _unavailable As HashSet(Of String)
        Private _checkVersion As Integer

        ''' <summary>Verifica in background quali elementi non sono disponibili, poi aggiorna l'elenco.</summary>
        Private Async Sub StartAvailabilityCheck()
            _checkVersion += 1
            Dim version = _checkVersion
            _unavailable = Nothing
            If Not availableCheckBox.Checked Then
                RefreshList(SelectedIds())
                Return
            End If
            RefreshList(SelectedIds())
            Dim snapshot = _catalog.Entries.Select(Function(x) x.Clone()).ToList()
            Dim result = Await CatalogAvailability.FindUnavailableAsync(snapshot)
            If IsDisposed OrElse version <> _checkVersion Then Return
            _unavailable = result
            RefreshList(SelectedIds())
        End Sub

        ''' <summary>Elementi da nascondere ora (con "Mostra solo disponibili" e verifica conclusa).</summary>
        Private Function HiddenIds() As ISet(Of String)
            Return If(availableCheckBox.Checked, _unavailable, Nothing)
        End Function

        Private Sub UpdateAvailabilityLabel()
            If Not availableCheckBox.Checked Then
                availabilityLabel.Text = ""
            ElseIf _unavailable Is Nothing Then
                availabilityLabel.Text = L.T("catalog.checking")
            Else
                Dim n = _catalog.Entries.Where(Function(x) _unavailable.Contains(x.Id)).Count()
                availabilityLabel.Text = If(n = 0, "", L.F("catalog.hiddenUnavailable", n))
            End If
        End Sub

        Private Sub availableCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles availableCheckBox.CheckedChanged
            StartAvailabilityCheck()
        End Sub


        ''' <summary>Testi nella lingua scelta (quelli nell'editor grafico sono solo di prova).</summary>
        Private Sub ApplyTexts()
            Text = L.T("catalog.title")
            searchLabel.Text = L.T("catalog.search")
            availableCheckBox.Text = L.T("catalog.onlyAvailable")
            newButton.Text = L.T("catalog.new")
            editButton.Text = L.T("catalog.edit")
            duplicateButton.Text = L.T("catalog.duplicate")
            deleteButton.Text = L.T("catalog.delete")
            upButton.Text = L.T("catalog.up")
            exportButton.Text = L.T("catalog.export")
            updateButton.Text = L.T("catalog.updateNow")
            downButton.Text = L.T("catalog.down")
            sortButton.Text = L.T("catalog.sortCategory")
            closeButton.Text = L.T("catalog.close")
            hintLabel.Text = L.T("catalog.dropHint")
        End Sub

        Private _refreshing As Boolean

        Private Sub RefreshList(selectIds As IEnumerable(Of String))
            If _refreshing Then Return
            _refreshing = True
            Try
                CatalogListView.Fill(listView, _images, _catalog, searchTextBox.Text, selectIds, HiddenIds())
            Finally
                _refreshing = False
            End Try
            UpdateAvailabilityLabel()
            UpdateButtons()
        End Sub

        Private Function SelectedEntries() As List(Of CatalogEntry)
            Return CatalogListView.Selected(listView, _catalog)
        End Function

        Private Function SelectedIds() As List(Of String)
            Return SelectedEntries().Select(Function(e) e.Id).ToList()
        End Function

        Private Sub UpdateButtons()
            Dim selected = SelectedEntries()
            Dim n = selected.Count
            ' elementi dell'elenco di base: in sola lettura (Duplica ne crea una copia personale)
            Dim anyRemote = selected.Any(Function(x) LinkCatalog.IsRemote(x))
            editButton.Enabled = n = 1
            duplicateButton.Enabled = n > 0
            deleteButton.Enabled = n > 0 AndAlso Not anyRemote
            upButton.Enabled = n = 1 AndAlso Not anyRemote
            downButton.Enabled = n = 1 AndAlso Not anyRemote
            sortButton.Enabled = selected.Any(Function(x) Not LinkCatalog.IsRemote(x))
        End Sub

        ' ---------------------------------------------------------------- Comandi

        Private Sub newButton_Click(sender As Object, e As EventArgs) Handles newButton.Click
            Dim current = SelectedEntries().FirstOrDefault()
            Using f As New LinkItemForm(Nothing, Nothing, Nothing)
                Try
                    f.SetCatalogMode(True, _catalog.Categories(), If(current?.Category, ""), "")
                    If f.ShowDialog(Me) <> DialogResult.OK Then Return
                    Dim entry As New CatalogEntry With {.Link = f.Link, .Category = f.Category, .Description = f.Description}
                    If f.IconChangeResult = LinkItemForm.IconChange.SetImage AndAlso f.IconImage IsNot Nothing Then
                        entry.IconPng = If(IconPicker.ToPngBase64(f.IconImage), "")
                    End If
                    Dim added = _catalog.Add(entry, current?.Id)
                    _catalog.Save()
                    RefreshList({added.Id})
                Finally
                    f.IconImage?.Dispose()
                End Try
            End Using
        End Sub

        Private Sub editButton_Click(sender As Object, e As EventArgs) Handles editButton.Click
            Dim selected = SelectedEntries()
            If selected.Count <> 1 Then Return
            If LinkCatalog.IsRemote(selected(0)) Then
                MessageBox.Show(Me, L.F("catalog.remoteReadOnly", LinkCatalog.DisplayName(selected(0))), Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim entry = selected(0).Clone()
            Dim currentIcon = If(String.IsNullOrEmpty(entry.IconPng), Nothing, _catalog.Icon(entry, 48))
            Using f As New LinkItemForm(entry.Link, LinkCatalog.DisplayName(entry), currentIcon)
                Try
                    f.SetCatalogMode(False, _catalog.Categories(), entry.Category, entry.Description)
                    If f.ShowDialog(Me) <> DialogResult.OK Then Return
                    entry.Link = f.Link
                    entry.Category = f.Category
                    entry.Description = f.Description
                    Select Case f.IconChangeResult
                        Case LinkItemForm.IconChange.SetImage
                            If f.IconImage IsNot Nothing Then entry.IconPng = If(IconPicker.ToPngBase64(f.IconImage), "")
                        Case LinkItemForm.IconChange.Reset
                            entry.IconPng = ""
                    End Select
                Finally
                    f.IconImage?.Dispose()
                End Try
            End Using
            _catalog.Replace(entry)
            _catalog.Save()
            RefreshList({entry.Id})
            ' voci dei contenitori copiate da questo elemento: si possono riallineare subito
            Dim n = _countItems(entry.Id)
            If n > 0 AndAlso MessageBox.Show(Me, L.F("catalog.updateItems", n), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                _updateItems(entry.Id)
            End If
        End Sub

        Private Sub duplicateButton_Click(sender As Object, e As EventArgs) Handles duplicateButton.Click
            Dim ids As New List(Of String)()
            For Each entry In SelectedEntries()
                ids.Add(_catalog.Add(entry, entry.Id).Id)
            Next
            If ids.Count = 0 Then Return
            _catalog.Save()
            RefreshList(ids)
        End Sub

        Private Sub deleteButton_Click(sender As Object, e As EventArgs) Handles deleteButton.Click
            Dim selected = SelectedEntries()
            If selected.Count = 0 OrElse selected.Any(Function(x) LinkCatalog.IsRemote(x)) Then Return
            Dim question = If(selected.Count = 1, L.F("catalog.deleteOne", LinkCatalog.DisplayName(selected(0))), L.F("catalog.deleteMany", selected.Count))
            If MessageBox.Show(Me, question, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            For Each entry In selected
                _catalog.Remove(entry.Id)
            Next
            _catalog.Save()
            RefreshList(Nothing)
        End Sub

        Private Sub upButton_Click(sender As Object, e As EventArgs) Handles upButton.Click
            MoveSelected(-1)
        End Sub

        Private Sub downButton_Click(sender As Object, e As EventArgs) Handles downButton.Click
            MoveSelected(1)
        End Sub

        ''' <summary>"Ordina A→Z": ordine alfabetico degli elementi personali della categoria del primo elemento selezionato.</summary>
        Private Sub sortButton_Click(sender As Object, e As EventArgs) Handles sortButton.Click
            Dim first = SelectedEntries().FirstOrDefault(Function(x) Not LinkCatalog.IsRemote(x))
            If first Is Nothing Then Return
            Dim ids = SelectedIds()
            If Not _catalog.SortCategory(first.Category) Then Return
            _catalog.Save()
            RefreshList(ids)
        End Sub

        Private Sub MoveSelected(delta As Integer)
            If SelectedEntries().Any(Function(x) LinkCatalog.IsRemote(x)) Then Return
            Dim ids = SelectedIds()
            If ids.Count <> 1 OrElse Not _catalog.Move(ids(0), delta) Then Return
            _catalog.Save()
            RefreshList(ids)
        End Sub

        ''' <summary>
        ''' "Esporta…": salva gli elementi selezionati (o, senza selezione, quelli personali) in un file nello stesso
        ''' formato di elenco.json, da pubblicare come elenco di base.
        ''' </summary>
        Private Sub exportButton_Click(sender As Object, e As EventArgs) Handles exportButton.Click
            Dim entries = SelectedEntries()
            If entries.Count = 0 Then entries = _catalog.Entries.Where(Function(x) Not LinkCatalog.IsRemote(x)).ToList()
            If entries.Count = 0 Then entries = _catalog.Entries.ToList()
            If entries.Count = 0 Then Return
            Using dlg As New SaveFileDialog With {
                .Title = L.T("catalog.exportTitle"),
                .Filter = L.T("catalog.exportFilter"),
                .FileName = "elenco-collegamenti.json",
                .OverwritePrompt = True
            }
                If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
                Try
                    Storage.ExportCatalog(LinkCatalog.ForExport(entries), dlg.FileName)
                    MessageBox.Show(Me, L.F("catalog.exported", entries.Count, dlg.FileName), Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    Log.Error($"Esportazione dell'elenco in {dlg.FileName}", ex)
                    MessageBox.Show(Me, L.F("catalog.exportFailed", ex.Message), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            End Using
        End Sub

        Private Async Sub updateButton_Click(sender As Object, e As EventArgs) Handles updateButton.Click
            If _updateNow Is Nothing Then Return
            updateButton.Enabled = False
            Try
                Await _updateNow(Me)
            Finally
                If Not IsDisposed Then
                    updateButton.Enabled = True
                    RefreshList(SelectedIds())
                End If
            End Try
        End Sub

        ' ---------------------------------------------------------------- Elenco

        Private Sub searchTextBox_TextChanged(sender As Object, e As EventArgs) Handles searchTextBox.TextChanged
            RefreshList(SelectedIds())
        End Sub

        Private Sub searchTextBox_KeyDown(sender As Object, e As KeyEventArgs) Handles searchTextBox.KeyDown
            If e.KeyCode = Keys.Down AndAlso listView.Items.Count > 0 Then
                listView.Focus()
                If listView.SelectedItems.Count = 0 Then listView.Items(0).Selected = True
                e.Handled = True
            End If
        End Sub

        Private Sub listView_SelectedIndexChanged(sender As Object, e As EventArgs) Handles listView.SelectedIndexChanged
            UpdateButtons()
        End Sub

        Private Sub listView_DoubleClick(sender As Object, e As EventArgs) Handles listView.DoubleClick
            editButton.PerformClick()
        End Sub

        Private Sub listView_KeyDown(sender As Object, e As KeyEventArgs) Handles listView.KeyDown
            Select Case e.KeyCode
                Case Keys.Delete : deleteButton.PerformClick() : e.Handled = True
                Case Keys.Enter : editButton.PerformClick() : e.Handled = True
                Case Keys.A
                    If e.Control Then
                        For Each item As ListViewItem In listView.Items
                            item.Selected = True
                        Next
                        e.Handled = True
                    End If
            End Select
        End Sub

        ' ---------------------------------------------------------------- Trascinamento di file

        Private Sub listView_DragEnter(sender As Object, e As DragEventArgs) Handles listView.DragEnter
            e.Effect = If(e.Data IsNot Nothing AndAlso e.Data.GetDataPresent(DataFormats.FileDrop), DragDropEffects.Copy, DragDropEffects.None)
        End Sub

        ''' <summary>Collegamenti (.lnk/.url) letti come in un contenitore di collegamenti; altri file come riferimento al percorso.</summary>
        Private Sub listView_DragDrop(sender As Object, e As DragEventArgs) Handles listView.DragDrop
            Dim paths = TryCast(e.Data?.GetData(DataFormats.FileDrop), String())
            If paths Is Nothing OrElse paths.Length = 0 Then Return
            Dim category = If(SelectedEntries().FirstOrDefault()?.Category, "")
            Dim ids As New List(Of String)()
            For Each p In paths
                Dim entry As New CatalogEntry With {.Category = category}
                If LinkItems.IsShortcutFile(p) Then
                    Dim r = ShellLinkReader.Read(p)
                    If r?.Program Is Nothing Then
                        MessageBox.Show(Me, L.F("links.convertFailed", Path.GetFileName(p)), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Continue For
                    End If
                    entry.Link = r.Program
                    If r.Icon IsNot Nothing Then
                        entry.IconPng = If(IconPicker.ToPngBase64(r.Icon), "")
                        r.Icon.Dispose()
                    End If
                Else
                    entry.Link = New ProgramLink With {.Path = p, .Name = LinkItems.FallbackName(p)}
                End If
                ids.Add(_catalog.Add(entry).Id)
            Next
            If ids.Count = 0 Then Return
            _catalog.Save()
            RefreshList(ids)
        End Sub

        Private Sub CatalogForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
            RemoveHandler _catalog.Changed, AddressOf Catalog_Changed
            listView.SmallImageList = Nothing
            _images.Dispose()
        End Sub

    End Class

End Namespace
