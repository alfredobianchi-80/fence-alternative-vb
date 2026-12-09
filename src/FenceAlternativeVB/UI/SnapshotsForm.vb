Imports System
Imports System.Collections.Generic
Imports System.Drawing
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

        Public Sub New(restore As Func(Of Snapshot, Boolean), create As Func(Of String, Snapshot))
            InitializeComponent()
            ApplyTexts()
            Icon = AppIcon.Get(SystemInformation.SmallIconSize)
            _restore = restore
            _create = create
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
            buttonClose.Text = L.T("snapshots.close")
        End Sub

        ' ---------------------------------------------------------------- Eventi dei controlli

        Private Sub snapshotList_DoubleClick(sender As Object, e As EventArgs) Handles snapshotList.DoubleClick
            DoRestore()
        End Sub

        Private Sub snapshotList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles snapshotList.SelectedIndexChanged
            UpdatePreview()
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

        Private Sub buttonClose_Click(sender As Object, e As EventArgs) Handles buttonClose.Click
            Close()
        End Sub

        Private Sub SnapshotsForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
            previewPictureBox.Image?.Dispose()
            previewPictureBox.Image = Nothing
        End Sub

        ' ---------------------------------------------------------------- Anteprima

        ''' <summary>Mostra l'immagine dell'istantanea selezionata (ridotta, senza tenere bloccato il file).</summary>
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
                        Dim w As Integer = previewPictureBox.ClientSize.Width * 2, h As Integer = Math.Max(1, CInt(CLng(w) * img.Height \ Math.Max(1, img.Width)))
                        previewPictureBox.Image = New Bitmap(img, w, h)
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

        Private Sub Reload()
            snapshotList.Items.Clear()
            For Each s In Storage.LoadAllSnapshots()
                Dim item As New ListViewItem(New String() {
                    s.Name, L.T(If(s.IsAutomatic, "snapshots.typeAuto", "snapshots.typeManual")),
                    s.Created.ToString("g"), s.Layout.Fences.Count.ToString(), s.Monitors
                }) With {.Tag = s}
                snapshotList.Items.Add(item)
            Next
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
