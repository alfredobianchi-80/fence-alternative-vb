Namespace UI

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class SnapshotsForm
        Inherits System.Windows.Forms.Form

        'Form esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then
                    components.Dispose()
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        'Richiesto da Progettazione Windows Form
        Private components As System.ComponentModel.IContainer

        'NOTA: la procedura che segue è richiesta da Progettazione Windows Form.
        'Può essere modificata in Progettazione Windows Form; non modificarla nell'editor del codice.
        'I testi qui sono solo di prova: quelli veri li mette ApplyTexts() nella lingua scelta.
        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            snapshotList = New System.Windows.Forms.ListView()
            colName = New System.Windows.Forms.ColumnHeader()
            colType = New System.Windows.Forms.ColumnHeader()
            colCreated = New System.Windows.Forms.ColumnHeader()
            colFences = New System.Windows.Forms.ColumnHeader()
            colMonitors = New System.Windows.Forms.ColumnHeader()
            previewPanel = New System.Windows.Forms.FlowLayoutPanel()
            previewHost = New System.Windows.Forms.Panel()
            previewLabel = New System.Windows.Forms.Label()
            previewPictureBox = New System.Windows.Forms.PictureBox()
            openImageButton = New System.Windows.Forms.Button()
            buttonsPanel = New System.Windows.Forms.FlowLayoutPanel()
            buttonSaveCurrent = New System.Windows.Forms.Button()
            buttonRestore = New System.Windows.Forms.Button()
            buttonRename = New System.Windows.Forms.Button()
            buttonDelete = New System.Windows.Forms.Button()
            buttonExport = New System.Windows.Forms.Button()
            buttonImport = New System.Windows.Forms.Button()
            buttonClose = New System.Windows.Forms.Button()
            previewPanel.SuspendLayout()
            previewHost.SuspendLayout()
            CType(previewPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
            buttonsPanel.SuspendLayout()
            SuspendLayout()
            ' 
            ' snapshotList
            ' 
            snapshotList.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {colName, colType, colCreated, colFences, colMonitors})
            snapshotList.Dock = System.Windows.Forms.DockStyle.Fill
            snapshotList.FullRowSelect = True
            snapshotList.Location = New System.Drawing.Point(8, 8)
            snapshotList.MultiSelect = False
            snapshotList.Name = "snapshotList"
            snapshotList.Size = New System.Drawing.Size(630, 471)
            snapshotList.TabIndex = 0
            snapshotList.UseCompatibleStateImageBehavior = False
            snapshotList.View = System.Windows.Forms.View.Details
            ' 
            ' colName
            ' 
            colName.Text = "Nome"
            colName.Width = 230
            ' 
            ' colType
            ' 
            colType.Text = "Tipo"
            colType.Width = 90
            ' 
            ' colCreated
            ' 
            colCreated.Text = "Creata"
            colCreated.Width = 140
            ' 
            ' colFences
            ' 
            colFences.Text = "Contenitori"
            colFences.Width = 80
            ' 
            ' colMonitors
            ' 
            colMonitors.Text = "Monitor"
            colMonitors.Width = 220
            ' 
            ' previewPanel
            ' 
            previewPanel.Controls.Add(previewHost)
            previewPanel.Controls.Add(openImageButton)
            previewPanel.Dock = System.Windows.Forms.DockStyle.Right
            previewPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            previewPanel.Location = New System.Drawing.Point(638, 8)
            previewPanel.Name = "previewPanel"
            previewPanel.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
            previewPanel.Size = New System.Drawing.Size(340, 471)
            previewPanel.TabIndex = 1
            previewPanel.WrapContents = False
            ' 
            ' previewHost
            ' 
            previewHost.BackColor = System.Drawing.SystemColors.ControlDark
            previewHost.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            previewHost.Controls.Add(previewLabel)
            previewHost.Controls.Add(previewPictureBox)
            previewHost.Cursor = System.Windows.Forms.Cursors.Hand
            previewHost.Location = New System.Drawing.Point(8, 0)
            previewHost.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            previewHost.Name = "previewHost"
            previewHost.Size = New System.Drawing.Size(320, 200)
            previewHost.TabIndex = 0
            ' 
            ' previewLabel
            ' 
            previewLabel.Dock = System.Windows.Forms.DockStyle.Fill
            previewLabel.ForeColor = System.Drawing.SystemColors.GrayText
            previewLabel.Location = New System.Drawing.Point(0, 0)
            previewLabel.Name = "previewLabel"
            previewLabel.Size = New System.Drawing.Size(318, 198)
            previewLabel.TabIndex = 0
            previewLabel.Text = "Seleziona un'istantanea per vedere l'immagine del desktop"
            previewLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            ' 
            ' previewPictureBox
            ' 
            previewPictureBox.Dock = System.Windows.Forms.DockStyle.Fill
            previewPictureBox.Location = New System.Drawing.Point(0, 0)
            previewPictureBox.Name = "previewPictureBox"
            previewPictureBox.Size = New System.Drawing.Size(318, 198)
            previewPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
            previewPictureBox.TabIndex = 1
            previewPictureBox.TabStop = False
            ' 
            ' openImageButton
            ' 
            openImageButton.AutoSize = True
            openImageButton.Enabled = False
            openImageButton.Location = New System.Drawing.Point(11, 209)
            openImageButton.Name = "openImageButton"
            openImageButton.Size = New System.Drawing.Size(100, 25)
            openImageButton.TabIndex = 1
            openImageButton.Text = "Apri immagine"
            openImageButton.UseVisualStyleBackColor = True
            ' 
            ' buttonsPanel
            ' 
            buttonsPanel.AutoSize = True
            buttonsPanel.Controls.Add(buttonSaveCurrent)
            buttonsPanel.Controls.Add(buttonRestore)
            buttonsPanel.Controls.Add(buttonRename)
            buttonsPanel.Controls.Add(buttonDelete)
            buttonsPanel.Controls.Add(buttonExport)
            buttonsPanel.Controls.Add(buttonImport)
            buttonsPanel.Controls.Add(buttonClose)
            buttonsPanel.Dock = System.Windows.Forms.DockStyle.Right
            buttonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            buttonsPanel.Location = New System.Drawing.Point(978, 8)
            buttonsPanel.Name = "buttonsPanel"
            buttonsPanel.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
            buttonsPanel.Size = New System.Drawing.Size(178, 471)
            buttonsPanel.TabIndex = 2
            ' 
            ' buttonSaveCurrent
            ' 
            buttonSaveCurrent.Location = New System.Drawing.Point(8, 0)
            buttonSaveCurrent.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            buttonSaveCurrent.Name = "buttonSaveCurrent"
            buttonSaveCurrent.Size = New System.Drawing.Size(170, 30)
            buttonSaveCurrent.TabIndex = 0
            buttonSaveCurrent.Text = "Salva quella attuale…"
            buttonSaveCurrent.UseVisualStyleBackColor = True
            ' 
            ' buttonRestore
            ' 
            buttonRestore.Location = New System.Drawing.Point(8, 36)
            buttonRestore.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            buttonRestore.Name = "buttonRestore"
            buttonRestore.Size = New System.Drawing.Size(170, 30)
            buttonRestore.TabIndex = 1
            buttonRestore.Text = "Ripristina"
            buttonRestore.UseVisualStyleBackColor = True
            ' 
            ' buttonRename
            ' 
            buttonRename.Location = New System.Drawing.Point(8, 72)
            buttonRename.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            buttonRename.Name = "buttonRename"
            buttonRename.Size = New System.Drawing.Size(170, 30)
            buttonRename.TabIndex = 2
            buttonRename.Text = "Rinomina…"
            buttonRename.UseVisualStyleBackColor = True
            ' 
            ' buttonDelete
            ' 
            buttonDelete.Location = New System.Drawing.Point(8, 108)
            buttonDelete.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            buttonDelete.Name = "buttonDelete"
            buttonDelete.Size = New System.Drawing.Size(170, 30)
            buttonDelete.TabIndex = 3
            buttonDelete.Text = "Elimina"
            buttonDelete.UseVisualStyleBackColor = True
            ' 
            ' buttonExport
            ' 
            buttonExport.Location = New System.Drawing.Point(8, 144)
            buttonExport.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            buttonExport.Name = "buttonExport"
            buttonExport.Size = New System.Drawing.Size(170, 30)
            buttonExport.TabIndex = 4
            buttonExport.Text = "Esporta…"
            buttonExport.UseVisualStyleBackColor = True
            ' 
            ' buttonImport
            ' 
            buttonImport.Location = New System.Drawing.Point(8, 180)
            buttonImport.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            buttonImport.Name = "buttonImport"
            buttonImport.Size = New System.Drawing.Size(170, 30)
            buttonImport.TabIndex = 5
            buttonImport.Text = "Importa…"
            buttonImport.UseVisualStyleBackColor = True
            ' 
            ' buttonClose
            ' 
            buttonClose.Location = New System.Drawing.Point(8, 216)
            buttonClose.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            buttonClose.Name = "buttonClose"
            buttonClose.Size = New System.Drawing.Size(170, 30)
            buttonClose.TabIndex = 6
            buttonClose.Text = "Chiudi"
            buttonClose.UseVisualStyleBackColor = True
            ' 
            ' SnapshotsForm
            ' 
            AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            ClientSize = New System.Drawing.Size(1164, 487)
            Controls.Add(snapshotList)
            Controls.Add(previewPanel)
            Controls.Add(buttonsPanel)
            MinimumSize = New System.Drawing.Size(860, 320)
            Name = "SnapshotsForm"
            Padding = New System.Windows.Forms.Padding(8)
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Text = "Fence Alternative VB – Istantanee"
            TopMost = True
            previewPanel.ResumeLayout(False)
            previewPanel.PerformLayout()
            previewHost.ResumeLayout(False)
            CType(previewPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
            buttonsPanel.ResumeLayout(False)
            ResumeLayout(False)
            PerformLayout()

        End Sub

        Friend WithEvents snapshotList As System.Windows.Forms.ListView
        Friend WithEvents colName As System.Windows.Forms.ColumnHeader
        Friend WithEvents colType As System.Windows.Forms.ColumnHeader
        Friend WithEvents colCreated As System.Windows.Forms.ColumnHeader
        Friend WithEvents colFences As System.Windows.Forms.ColumnHeader
        Friend WithEvents colMonitors As System.Windows.Forms.ColumnHeader
        Friend WithEvents previewPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents previewHost As System.Windows.Forms.Panel
        Friend WithEvents previewLabel As System.Windows.Forms.Label
        Friend WithEvents previewPictureBox As System.Windows.Forms.PictureBox
        Friend WithEvents openImageButton As System.Windows.Forms.Button
        Friend WithEvents buttonsPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents buttonSaveCurrent As System.Windows.Forms.Button
        Friend WithEvents buttonRestore As System.Windows.Forms.Button
        Friend WithEvents buttonRename As System.Windows.Forms.Button
        Friend WithEvents buttonDelete As System.Windows.Forms.Button
        Friend WithEvents buttonExport As System.Windows.Forms.Button
        Friend WithEvents buttonImport As System.Windows.Forms.Button
        Friend WithEvents buttonClose As System.Windows.Forms.Button
    End Class

End Namespace
