Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Diagnostics
Imports System.IO
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports FenceAlternative.Desktop
Imports FenceAlternative.Localization
Imports FenceAlternative.Model
Imports FenceAlternative.Util

Namespace UI

    ''' <summary>Elenco delle istantanee: ripristino, rinomina, eliminazione, esportazione e importazione.</summary>
    ''' <remarks>Controlli e disposizione in SnapshotsForm.Designer.vb (modificabile con l'editor grafico).</remarks>
    Friend NotInheritable Class SnapshotsForm

        Private ReadOnly _restore As Func(Of Snapshot, Boolean)
        Private ReadOnly _create As Func(Of String, Snapshot)
        Private ReadOnly _settings As AppSettings
        Private _all As New List(Of Snapshot)()

        ''' <param name="settings">Dove la finestra ricorda dimensioni, larghezza dell'elenco e filtro (il salvataggio lo fa chi la apre).</param>
        Public Sub New(restore As Func(Of Snapshot, Boolean), create As Func(Of String, Snapshot), settings As AppSettings)
            InitializeComponent()
            ApplyTexts()
            Icon = AppIcon.Get(SystemInformation.SmallIconSize)
            _restore = restore
            _create = create
            _settings = settings
            filterComboBox.SelectedIndex = Math.Clamp(settings.SnapshotsFilter, 0, filterComboBox.Items.Count - 1)
            Reload()
        End Sub

        ''' <summary>Testi nella lingua scelta (quelli nell'editor grafico sono solo di prova).</summary>
        Private Sub ApplyTexts()
            Text = L.T("snapshots.title")
            colName.Text = L.T("snapshots.colName")
            colType.Text = L.T("snapshots.colType")
            colCreated.Text = L.T("snapshots.colCreated")
            colFences.Text = L.T("snapshots.colFences")
            colMonitors.Text = L.T("snapshots.colMonitors")
            previewLabel.Text = L.T("snapshots.selectForImage")
            openImageButton.Text = L.T("snapshots.openImage")
            buttonSaveCurrent.Text = L.T("snapshots.saveCurrent")
            buttonRestore.Text = L.T("snapshots.restore")
            buttonRename.Text = L.T("snapshots.rename")
            buttonDelete.Text = L.T("snapshots.delete")
            buttonExport.Text = L.T("snapshots.export")
            buttonImport.Text = L.T("snapshots.import")
            buttonOpenFolder.Text = L.T("snapshots.openFolder")
            buttonClose.Text = L.T("snapshots.close")
            filterLabel.Text = L.T("snapshots.filter")
            filterComboBox.Items.Clear()
            filterComboBox.Items.AddRange(New Object() {L.T("snapshots.filterAll"), L.T("snapshots.filterAuto"), L.T("snapshots.filterManual")})
        End Sub

        ' ---------------------------------------------------------------- Dimensioni ricordate

        ''' <summary>Rapporto tra i pixel del monitor della finestra e quelli a 96 DPI con cui si salvano le dimensioni.</summary>
        Private ReadOnly Property DpiScale As Double
            Get
                Return DeviceDpi / 96.0
            End Get
        End Property

        Private Sub SnapshotsForm_Load(sender As Object, e As EventArgs) Handles Me.Load
            Try
                Dim area = Screen.FromControl(Me).WorkingArea
                If _settings.SnapshotsWindowWidth > 0 AndAlso _settings.SnapshotsWindowHeight > 0 Then
                    Size = New Size(Math.Min(CInt(_settings.SnapshotsWindowWidth * DpiScale), area.Width),
                                    Math.Min(CInt(_settings.SnapshotsWindowHeight * DpiScale), area.Height))
                    CenterToScreen()
                End If
                If _settings.SnapshotsListWidth > 0 Then
                    Dim max = splitContainer.Width - splitContainer.Panel2MinSize - splitContainer.SplitterWidth
                    Dim w = Math.Min(CInt(_settings.SnapshotsListWidth * DpiScale), max)
                    If w >= splitContainer.Panel1MinSize Then splitContainer.SplitterDistance = w
                End If
            Catch ex As Exception
                Log.Error("Dimensioni della finestra delle istantanee", ex)
            End Try
        End Sub

        Private Sub SnapshotsForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
            Dim sz = If(WindowState = FormWindowState.Normal, Size, RestoreBounds.Size)
            _settings.SnapshotsWindowWidth = CInt(sz.Width / DpiScale)
            _settings.SnapshotsWindowHeight = CInt(sz.Height / DpiScale)
            _settings.SnapshotsListWidth = CInt(splitContainer.SplitterDistance / DpiScale)
            _settings.SnapshotsFilter = Math.Max(0, filterComboBox.SelectedIndex)
        End Sub

        ' ---------------------------------------------------------------- Eventi dei controlli

        Private Sub snapshotList_DoubleClick(sender As Object, e As EventArgs) Handles snapshotList.DoubleClick
            DoRestore()
        End Sub

        Private Sub filterComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles filterComboBox.SelectedIndexChanged
            Populate()
        End Sub

        Private Sub snapshotList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles snapshotList.SelectedIndexChanged
            UpdatePreview()
            UpdateBaseButton()
        End Sub

        Private Sub preview_DoubleClick(sender As Object, e As EventArgs) Handles previewPictureBox.DoubleClick, previewLabel.DoubleClick, previewHost.DoubleClick
            OpenImage()
        End Sub

        Private Sub openImageButton_Click(sender As Object, e As EventArgs) Handles openImageButton.Click
            OpenImage()
        End Sub

        Private Sub buttonSaveCurrent_Click(sender As Object, e As EventArgs) Handles buttonSaveCurrent.Click
            DoSaveCurrent()
        End Sub

        Private Sub buttonRestore_Click(sender As Object, e As EventArgs) Handles buttonRestore.Click
            DoRestore()
        End Sub

        ' ---------------------------------------------------------------- Istantanea di base

        ''' <summary>È l'istantanea di base (solo quelle con nome, nella cartella Istantanee)?</summary>
        Private Function IsBase(s As Snapshot) As Boolean
            Return s IsNot Nothing AndAlso Not s.IsAutomatic AndAlso s.FilePath IsNot Nothing AndAlso
                   Not String.IsNullOrEmpty(_settings.BaseSnapshotFile) AndAlso
                   String.Equals(Path.GetFileName(s.FilePath), _settings.BaseSnapshotFile, StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>Pulsante "Imposta come base" / "Togli come base", secondo l'istantanea selezionata.</summary>
        Private Sub UpdateBaseButton()
            Dim s = Selected
            buttonBase.Enabled = s IsNot Nothing AndAlso Not s.IsAutomatic
            buttonBase.Text = L.T(If(IsBase(s), "snapshots.unsetBase", "snapshots.setBase"))
        End Sub

        Private Sub buttonBase_Click(sender As Object, e As EventArgs) Handles buttonBase.Click
            Dim s = Selected
            If s Is Nothing OrElse s.IsAutomatic OrElse s.FilePath Is Nothing Then Return
            _settings.BaseSnapshotFile = If(IsBase(s), "", Path.GetFileName(s.FilePath))
            Populate()
        End Sub

        Private Sub buttonRename_Click(sender As Object, e As EventArgs) Handles buttonRename.Click
            DoRename()
        End Sub

        Private Sub buttonDelete_Click(sender As Object, e As EventArgs) Handles buttonDelete.Click
            DoDelete()
        End Sub

        Private Sub buttonExport_Click(sender As Object, e As EventArgs) Handles buttonExport.Click
            DoExport()
        End Sub

        Private Sub buttonImport_Click(sender As Object, e As EventArgs) Handles buttonImport.Click
            DoImport()
        End Sub

        ''' <summary>
        ''' "Apri cartella": Esplora file sulla cartella dell'istantanea selezionata, con il file selezionato
        ''' (Istantanee o Istantanee\Automatiche); senza selezione, la cartella Istantanee.
        ''' </summary>
        Private Sub buttonOpenFolder_Click(sender As Object, e As EventArgs) Handles buttonOpenFolder.Click
            Try
                Dim s = Selected
                If s?.FilePath IsNot Nothing AndAlso File.Exists(s.FilePath) Then
                    Process.Start(New ProcessStartInfo("explorer.exe", $"/select,""{s.FilePath}""") With {.UseShellExecute = True})?.Dispose()
                Else
                    Directory.CreateDirectory(AppPaths.SnapshotsDir)
                    Process.Start(New ProcessStartInfo("explorer.exe", $"""{AppPaths.SnapshotsDir}""") With {.UseShellExecute = True})?.Dispose()
                End If
            Catch ex As Exception
                Log.Error("Apertura della cartella delle istantanee", ex)
            End Try
        End Sub

        Private Sub buttonClose_Click(sender As Object, e As EventArgs) Handles buttonClose.Click
            Close()
        End Sub

        Private Sub SnapshotsForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
            previewPictureBox.Image?.Dispose()
            previewPictureBox.Image = Nothing
        End Sub

        ' ---------------------------------------------------------------- Anteprima

        ''' <summary>
        ''' Mostra l'immagine dell'istantanea selezionata a piena risoluzione (la PictureBox la adatta in Zoom
        ''' quando si ridimensiona l'anteprima), senza tenere bloccato il file.
        ''' </summary>
        Private Sub UpdatePreview()
            previewPictureBox.Image?.Dispose()
            previewPictureBox.Image = Nothing
            Dim s = Selected
            Dim imagePath = s?.ImagePath
            Dim has As Boolean = imagePath IsNot Nothing AndAlso File.Exists(imagePath)
            openImageButton.Enabled = has
            If s Is Nothing Then
                previewLabel.Text = L.T("snapshots.selectForImage")
                previewLabel.Visible = True
                Return
            End If
            If Not has Then
                previewLabel.Text = L.T("snapshots.noImage")
                previewLabel.Visible = True
                Return
            End If
            Try
                Using fs = File.OpenRead(imagePath)
                    Using img = Image.FromStream(fs)
                        previewPictureBox.Image = New Bitmap(img)
                        previewLabel.Visible = False
                    End Using
                End Using
            Catch ex As Exception
                Log.Error($"Anteprima dell'immagine {imagePath}", ex)
                previewLabel.Text = L.T("snapshots.noImage")
                previewLabel.Visible = True
            End Try
        End Sub

        ''' <summary>Apre l'immagine a grandezza piena con il visualizzatore predefinito di Windows.</summary>
        Private Sub OpenImage()
            Dim imagePath = Selected?.ImagePath
            If imagePath Is Nothing OrElse Not File.Exists(imagePath) Then Return
            Try
                System.Diagnostics.Process.Start(New System.Diagnostics.ProcessStartInfo(imagePath) With {.UseShellExecute = True})
            Catch ex As Exception
                Log.Error($"Apertura dell'immagine {imagePath}", ex)
            End Try
        End Sub

        ' ---------------------------------------------------------------- Elenco e comandi

        ''' <summary>Rilegge le istantanee dal disco e aggiorna l'elenco.</summary>
        Private Sub Reload()
            _all = New List(Of Snapshot)(Storage.LoadAllSnapshots())
            Populate()
        End Sub

        ''' <summary>Riempie l'elenco con le istantanee che passano il filtro, mantenendo la selezione se possibile.</summary>
        Private Sub Populate()
            Dim keep = Selected?.FilePath
            snapshotList.BeginUpdate()
            snapshotList.Items.Clear()
            For Each s In _all
                Select Case filterComboBox.SelectedIndex
                    Case 1 : If Not s.IsAutomatic Then Continue For
                    Case 2 : If s.IsAutomatic Then Continue For
                End Select
                ' l'istantanea di base è segnata con una stella accanto al nome
                Dim item As New ListViewItem(New String() {
                    If(IsBase(s), "★ " & s.Name, s.Name), L.T(If(s.IsAutomatic, "snapshots.typeAuto", "snapshots.typeManual")),
                    s.Created.ToString("g"), s.Layout.Fences.Count.ToString(), s.Monitors
                }) With {.Tag = s}
                snapshotList.Items.Add(item)
                If keep IsNot Nothing AndAlso String.Equals(s.FilePath, keep, StringComparison.OrdinalIgnoreCase) Then item.Selected = True
            Next
            snapshotList.EndUpdate()
            UpdatePreview()
            UpdateBaseButton()
        End Sub

        Private ReadOnly Property Selected As Snapshot
            Get
                Return If(snapshotList.SelectedItems.Count > 0, TryCast(snapshotList.SelectedItems(0).Tag, Snapshot), Nothing)
            End Get
        End Property

        Private Sub DoSaveCurrent()
            Dim name = InputDialog.Ask(L.T("snapshot.saveTitle"), L.T("snapshot.namePrompt"), L.F("snapshot.defaultName", DateTime.Now))
            If name Is Nothing Then Return
            Using image = DesktopCapture.Capture()
                Storage.SaveSnapshot(_create(name), image)
            End Using
            Reload()
        End Sub

        Private Sub DoRestore()
            Dim s = Selected
            If s Is Nothing Then Return
            If MessageBox.Show(Me, L.F("snapshots.confirmRestore", s.Name, L.T("snapshot.autoBeforeRestore")),
                    L.T("snapshots.restoreTitle"), MessageBoxButtons.OKCancel, MessageBoxIcon.Question) <> DialogResult.OK Then Return
            If Not _restore(s) Then
                MessageBox.Show(Me, L.T("snapshots.restoreDeferred"), L.T("snapshots.restoreTitle"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            Reload()
        End Sub

        Private Sub DoRename()
            Dim s = Selected
            If s Is Nothing Then Return
            Dim name = InputDialog.Ask(L.T("snapshots.renameTitle"), L.T("item.renamePrompt"), s.Name)
            If name Is Nothing Then Return
            s.Name = name
            Storage.SaveSnapshot(s)
            Reload()
        End Sub

        Private Sub DoDelete()
            Dim s = Selected
            If s Is Nothing Then Return
            If MessageBox.Show(Me, L.F("snapshots.confirmDelete", s.Name), L.T("snapshots.deleteTitle"),
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            If IsBase(s) Then _settings.BaseSnapshotFile = "" ' eliminata: non c'è più un'istantanea di base
            Storage.DeleteSnapshot(s)
            Reload()
        End Sub

        Private Sub DoExport()
            Dim s = Selected
            If s Is Nothing Then Return
            Using sfd As New SaveFileDialog With {
                .Filter = L.T("snapshots.fileFilter"),
                .FileName = String.Concat(s.Name.Split(Path.GetInvalidFileNameChars())) & ".json"
            }
                If sfd.ShowDialog(Me) <> DialogResult.OK Then Return
                Storage.ExportSnapshot(s, sfd.FileName)
            End Using
        End Sub

        Private Sub DoImport()
            Using ofd As New OpenFileDialog With {.Filter = L.T("snapshots.fileFilter"), .Multiselect = True}
                If ofd.ShowDialog(Me) <> DialogResult.OK Then Return
                Dim failed As New List(Of String)()
                For Each file In ofd.FileNames
                    If Not Storage.ImportSnapshot(file) Then failed.Add(Path.GetFileName(file))
                Next
                If failed.Count > 0 Then
                    MessageBox.Show(Me, L.F("snapshots.importInvalid", String.Join(ControlChars.Lf, failed)), L.T("snapshots.importTitle"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End Using
            Reload()
        End Sub

    End Class

End Namespace
