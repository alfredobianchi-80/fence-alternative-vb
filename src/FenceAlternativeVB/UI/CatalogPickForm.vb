Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows.Forms
Imports FenceAlternative.Fences
Imports FenceAlternative.Localization
Imports FenceAlternative.Model
Imports FenceAlternative.Util

Namespace UI

    ''' <summary>
    ''' "Nuovo collegamento da elenco…": scelta di uno o più elementi dell'elenco dei collegamenti (ricerca, categorie,
    ''' selezione multipla) da aggiungere al contenitore. "Gestisci elenco…" apre la finestra dell'elenco.
    ''' </summary>
    ''' <remarks>Controlli e disposizione in CatalogPickForm.Designer.vb (modificabile con l'editor grafico).</remarks>
    Friend NotInheritable Class CatalogPickForm

        Private ReadOnly _catalog As LinkCatalog
        Private ReadOnly _manage As Action
        Private ReadOnly _images As New ImageList()

        ''' <param name="manage">Apre la finestra "Elenco collegamenti" (poi l'elenco qui viene riletto).</param>
        Public Sub New(fenceTitle As String, catalog As LinkCatalog, manage As Action)
            InitializeComponent()
            Icon = AppIcon.Get(SystemInformation.SmallIconSize)
            _catalog = catalog
            _manage = manage
            CatalogListView.Setup(listView, _images)
            ApplyTexts(fenceTitle)
            RefreshList(Nothing)
            AddHandler _catalog.Changed, AddressOf Catalog_Changed
        End Sub

        Private Sub Catalog_Changed(sender As Object, e As EventArgs)
            If Not IsDisposed Then RefreshList(SelectedIds())
        End Sub

        ''' <summary>Testi nella lingua scelta (quelli nell'editor grafico sono solo di prova).</summary>
        Private Sub ApplyTexts(fenceTitle As String)
            Text = L.F("catalog.pickTitle", fenceTitle)
            searchLabel.Text = L.T("catalog.search")
            buttonAdd.Text = L.T("catalog.add")
            buttonCancel.Text = L.T("common.cancel")
            buttonManage.Text = L.T("catalog.manage")
        End Sub

        ''' <summary>Elementi scelti, nell'ordine dell'elenco.</summary>
        Public ReadOnly Property SelectedEntries As List(Of CatalogEntry)
            Get
                Return CatalogListView.Selected(listView, _catalog).Select(Function(e) e.Clone()).ToList()
            End Get
        End Property

        Private Sub RefreshList(selectIds As IEnumerable(Of String))
            CatalogListView.Fill(listView, _images, _catalog, searchTextBox.Text, selectIds)
            buttonAdd.Enabled = listView.SelectedItems.Count > 0
        End Sub

        Private Function SelectedIds() As List(Of String)
            Return CatalogListView.Selected(listView, _catalog).Select(Function(e) e.Id).ToList()
        End Function

        Private Sub buttonAdd_Click(sender As Object, e As EventArgs) Handles buttonAdd.Click
            If listView.SelectedItems.Count = 0 Then Return
            DialogResult = DialogResult.OK
            Close()
        End Sub

        Private Sub buttonManage_Click(sender As Object, e As EventArgs) Handles buttonManage.Click
            Dim keep = SelectedIds()
            _manage()
            RefreshList(keep)
        End Sub

        Private Sub searchTextBox_TextChanged(sender As Object, e As EventArgs) Handles searchTextBox.TextChanged
            RefreshList(SelectedIds())
            ' con un solo risultato lo si sceglie con Invio
            If listView.SelectedItems.Count = 0 AndAlso listView.Items.Count = 1 Then
                listView.Items(0).Selected = True
            End If
        End Sub

        Private Sub searchTextBox_KeyDown(sender As Object, e As KeyEventArgs) Handles searchTextBox.KeyDown
            If e.KeyCode = Keys.Down AndAlso listView.Items.Count > 0 Then
                listView.Focus()
                If listView.SelectedItems.Count = 0 Then listView.Items(0).Selected = True
                e.Handled = True
            End If
        End Sub

        Private Sub listView_SelectedIndexChanged(sender As Object, e As EventArgs) Handles listView.SelectedIndexChanged
            buttonAdd.Enabled = listView.SelectedItems.Count > 0
        End Sub

        Private Sub listView_DoubleClick(sender As Object, e As EventArgs) Handles listView.DoubleClick
            buttonAdd.PerformClick()
        End Sub

        Private Sub CatalogPickForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
            searchTextBox.Focus()
        End Sub

        Private Sub CatalogPickForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
            RemoveHandler _catalog.Changed, AddressOf Catalog_Changed
            listView.SmallImageList = Nothing
            _images.Dispose()
        End Sub

    End Class

End Namespace
