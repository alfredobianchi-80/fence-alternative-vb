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
            commandsPanel = New System.Windows.Forms.FlowLayoutPanel()
            buttonSaveCurrent = New System.Windows.Forms.Button()
            buttonRestore = New System.Windows.Forms.Button()
            buttonBase = New System.Windows.Forms.Button()
            buttonRename = New System.Windows.Forms.Button()
            buttonDelete = New System.Windows.Forms.Button()
            buttonExport = New System.Windows.Forms.Button()
            buttonImport = New System.Windows.Forms.Button()
            buttonOpenFolder = New System.Windows.Forms.Button()
            filterLabel = New System.Windows.Forms.Label()
            filterComboBox = New System.Windows.Forms.ComboBox()
            buttonClose = New System.Windows.Forms.Button()
            splitContainer = New System.Windows.Forms.SplitContainer()
            previewHost = New System.Windows.Forms.Panel()
            previewLabel = New System.Windows.Forms.Label()
            previewPictureBox = New System.Windows.Forms.PictureBox()
            previewButtonsPanel = New System.Windows.Forms.FlowLayoutPanel()
            openImageButton = New System.Windows.Forms.Button()
            commandsPanel.SuspendLayout()
            CType(splitContainer, System.ComponentModel.ISupportInitialize).BeginInit()
            splitContainer.Panel1.SuspendLayout()
            splitContainer.Panel2.SuspendLayout()
            splitContainer.SuspendLayout()
            previewHost.SuspendLayout()
            CType(previewPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
            previewButtonsPanel.SuspendLayout()
            SuspendLayout()
            ' 
            ' commandsPanel
            ' 
            commandsPanel.AutoSize = True
            commandsPanel.Controls.Add(buttonSaveCurrent)
            commandsPanel.Controls.Add(buttonRestore)
            commandsPanel.Controls.Add(buttonBase)
            commandsPanel.Controls.Add(buttonRename)
            commandsPanel.Controls.Add(buttonDelete)
            commandsPanel.Controls.Add(buttonExport)
            commandsPanel.Controls.Add(buttonImport)
            commandsPanel.Controls.Add(buttonOpenFolder)
            commandsPanel.Controls.Add(filterLabel)
            commandsPanel.Controls.Add(filterComboBox)
            commandsPanel.Controls.Add(buttonClose)
            commandsPanel.Dock = System.Windows.Forms.DockStyle.Top
            commandsPanel.Location = New System.Drawing.Point(8, 8)
            commandsPanel.Name = "commandsPanel"
            commandsPanel.Padding = New System.Windows.Forms.Padding(0, 0, 0, 4)
            commandsPanel.Size = New System.Drawing.Size(1148, 40)
            commandsPanel.TabIndex = 0
            ' 
            ' buttonSaveCurrent
            ' 
            buttonSaveCurrent.AutoSize = True
            buttonSaveCurrent.Location = New System.Drawing.Point(0, 0)
            buttonSaveCurrent.Margin = New System.Windows.Forms.Padding(0, 0, 6, 6)
            buttonSaveCurrent.MinimumSize = New System.Drawing.Size(100, 30)
            buttonSaveCurrent.Name = "buttonSaveCurrent"
            buttonSaveCurrent.Size = New System.Drawing.Size(140, 30)
            buttonSaveCurrent.TabIndex = 0
            buttonSaveCurrent.Text = "Salva quella attuale…"
            buttonSaveCurrent.UseVisualStyleBackColor = True
            ' 
            ' buttonRestore
            ' 
            buttonRestore.AutoSize = True
            buttonRestore.Location = New System.Drawing.Point(146, 0)
            buttonRestore.Margin = New System.Windows.Forms.Padding(0, 0, 6, 6)
            buttonRestore.MinimumSize = New System.Drawing.Size(100, 30)
            buttonRestore.Name = "buttonRestore"
            buttonRestore.Size = New System.Drawing.Size(140, 30)
            buttonRestore.TabIndex = 1
            buttonRestore.Text = "Ripristina"
            buttonRestore.UseVisualStyleBackColor = True
            ' 
            ' buttonBase
            ' 
            buttonBase.AutoSize = True
            buttonBase.Margin = New System.Windows.Forms.Padding(0, 0, 6, 6)
            buttonBase.MinimumSize = New System.Drawing.Size(100, 30)
            buttonBase.Name = "buttonBase"
            buttonBase.Size = New System.Drawing.Size(140, 30)
            buttonBase.TabIndex = 2
            buttonBase.Text = "Imposta come base"
            buttonBase.UseVisualStyleBackColor = True
            ' 
            ' buttonRename
            ' 
            buttonRename.AutoSize = True
            buttonRename.Location = New System.Drawing.Point(292, 0)
            buttonRename.Margin = New System.Windows.Forms.Padding(0, 0, 6, 6)
            buttonRename.MinimumSize = New System.Drawing.Size(100, 30)
            buttonRename.Name = "buttonRename"
            buttonRename.Size = New System.Drawing.Size(140, 30)
            buttonRename.TabIndex = 2
            buttonRename.Text = "Rinomina…"
            buttonRename.UseVisualStyleBackColor = True
            ' 
            ' buttonDelete
            ' 
            buttonDelete.AutoSize = True
            buttonDelete.Location = New System.Drawing.Point(438, 0)
            buttonDelete.Margin = New System.Windows.Forms.Padding(0, 0, 6, 6)
            buttonDelete.MinimumSize = New System.Drawing.Size(100, 30)
            buttonDelete.Name = "buttonDelete"
            buttonDelete.Size = New System.Drawing.Size(140, 30)
            buttonDelete.TabIndex = 3
            buttonDelete.Text = "Elimina"
            buttonDelete.UseVisualStyleBackColor = True
            ' 
            ' buttonExport
            ' 
            buttonExport.AutoSize = True
            buttonExport.Location = New System.Drawing.Point(584, 0)
            buttonExport.Margin = New System.Windows.Forms.Padding(0, 0, 6, 6)
            buttonExport.MinimumSize = New System.Drawing.Size(100, 30)
            buttonExport.Name = "buttonExport"
            buttonExport.Size = New System.Drawing.Size(140, 30)
            buttonExport.TabIndex = 4
            buttonExport.Text = "Esporta…"
            buttonExport.UseVisualStyleBackColor = True
            ' 
            ' buttonImport
            ' 
            buttonImport.AutoSize = True
            buttonImport.Location = New System.Drawing.Point(730, 0)
            buttonImport.Margin = New System.Windows.Forms.Padding(0, 0, 6, 6)
            buttonImport.MinimumSize = New System.Drawing.Size(100, 30)
            buttonImport.Name = "buttonImport"
            buttonImport.Size = New System.Drawing.Size(140, 30)
            buttonImport.TabIndex = 5
            buttonImport.Text = "Importa…"
            buttonImport.UseVisualStyleBackColor = True
            ' 
            ' buttonOpenFolder
            ' 
            buttonOpenFolder.AutoSize = True
            buttonOpenFolder.Margin = New System.Windows.Forms.Padding(0, 0, 6, 6)
            buttonOpenFolder.MinimumSize = New System.Drawing.Size(100, 30)
            buttonOpenFolder.Name = "buttonOpenFolder"
            buttonOpenFolder.Size = New System.Drawing.Size(120, 30)
            buttonOpenFolder.TabIndex = 6
            buttonOpenFolder.Text = "Apri cartella"
            buttonOpenFolder.UseVisualStyleBackColor = True
            ' 
            ' filterLabel
            ' 
            filterLabel.AutoSize = True
            filterLabel.Location = New System.Drawing.Point(894, 7)
            filterLabel.Margin = New System.Windows.Forms.Padding(18, 7, 6, 0)
            filterLabel.Name = "filterLabel"
            filterLabel.Size = New System.Drawing.Size(48, 15)
            filterLabel.TabIndex = 6
            filterLabel.Text = "Mostra:"
            ' 
            ' filterComboBox
            ' 
            filterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            filterComboBox.FormattingEnabled = True
            filterComboBox.Location = New System.Drawing.Point(948, 3)
            filterComboBox.Margin = New System.Windows.Forms.Padding(0, 3, 18, 6)
            filterComboBox.Name = "filterComboBox"
            filterComboBox.Size = New System.Drawing.Size(170, 23)
            filterComboBox.TabIndex = 7
            ' 
            ' buttonClose
            ' 
            buttonClose.AutoSize = True
            buttonClose.Location = New System.Drawing.Point(1136, 0)
            buttonClose.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            buttonClose.MinimumSize = New System.Drawing.Size(100, 30)
            buttonClose.Name = "buttonClose"
            buttonClose.Size = New System.Drawing.Size(100, 30)
            buttonClose.TabIndex = 8
            buttonClose.Text = "Chiudi"
            buttonClose.UseVisualStyleBackColor = True
            ' 
            ' splitContainer
            ' 
            splitContainer.Dock = System.Windows.Forms.DockStyle.Fill
            splitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
            splitContainer.Location = New System.Drawing.Point(8, 48)
            splitContainer.Name = "splitContainer"
            ' 
            ' splitContainer.Panel1
            ' 
            splitContainer.Panel1.Controls.Add(snapshotList)
            splitContainer.Panel1MinSize = 250
            ' 
            ' splitContainer.Panel2
            ' 
            splitContainer.Panel2.Controls.Add(previewHost)
            splitContainer.Panel2.Controls.Add(previewButtonsPanel)
            splitContainer.Panel2.Padding = New System.Windows.Forms.Padding(4, 0, 0, 0)
            splitContainer.Panel2MinSize = 200
            splitContainer.Size = New System.Drawing.Size(1148, 431)
            splitContainer.SplitterDistance = 640
            splitContainer.SplitterWidth = 6
            splitContainer.TabIndex = 1
            ' 
            ' snapshotList
            ' 
            snapshotList.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {colName, colType, colCreated, colFences, colMonitors})
            snapshotList.Dock = System.Windows.Forms.DockStyle.Fill
            snapshotList.FullRowSelect = True
            snapshotList.HideSelection = False
            snapshotList.Location = New System.Drawing.Point(0, 0)
            snapshotList.MultiSelect = False
            snapshotList.Name = "snapshotList"
            snapshotList.Size = New System.Drawing.Size(640, 431)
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
            ' previewHost
            ' 
            previewHost.BackColor = System.Drawing.SystemColors.ControlDark
            previewHost.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            previewHost.Controls.Add(previewLabel)
            previewHost.Controls.Add(previewPictureBox)
            previewHost.Cursor = System.Windows.Forms.Cursors.Hand
            previewHost.Dock = System.Windows.Forms.DockStyle.Fill
            previewHost.Location = New System.Drawing.Point(4, 0)
            previewHost.Name = "previewHost"
            previewHost.Size = New System.Drawing.Size(498, 395)
            previewHost.TabIndex = 0
            ' 
            ' previewLabel
            ' 
            previewLabel.Dock = System.Windows.Forms.DockStyle.Fill
            previewLabel.ForeColor = System.Drawing.SystemColors.GrayText
            previewLabel.Location = New System.Drawing.Point(0, 0)
            previewLabel.Name = "previewLabel"
            previewLabel.Size = New System.Drawing.Size(496, 393)
            previewLabel.TabIndex = 0
            previewLabel.Text = "Seleziona un'istantanea per vedere l'immagine del desktop"
            previewLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            ' 
            ' previewPictureBox
            ' 
            previewPictureBox.Dock = System.Windows.Forms.DockStyle.Fill
            previewPictureBox.Location = New System.Drawing.Point(0, 0)
            previewPictureBox.Name = "previewPictureBox"
            previewPictureBox.Size = New System.Drawing.Size(496, 393)
            previewPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
            previewPictureBox.TabIndex = 1
            previewPictureBox.TabStop = False
            ' 
            ' previewButtonsPanel
            ' 
            previewButtonsPanel.AutoSize = True
            previewButtonsPanel.Controls.Add(openImageButton)
            previewButtonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom
            previewButtonsPanel.Location = New System.Drawing.Point(4, 395)
            previewButtonsPanel.Name = "previewButtonsPanel"
            previewButtonsPanel.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
            previewButtonsPanel.Size = New System.Drawing.Size(498, 36)
            previewButtonsPanel.TabIndex = 1
            ' 
            ' openImageButton
            ' 
            openImageButton.AutoSize = True
            openImageButton.Enabled = False
            openImageButton.Location = New System.Drawing.Point(0, 6)
            openImageButton.Margin = New System.Windows.Forms.Padding(0)
            openImageButton.MinimumSize = New System.Drawing.Size(100, 30)
            openImageButton.Name = "openImageButton"
            openImageButton.Size = New System.Drawing.Size(100, 30)
            openImageButton.TabIndex = 0
            openImageButton.Text = "Apri immagine"
            openImageButton.UseVisualStyleBackColor = True
            ' 
            ' SnapshotsForm
            ' 
            AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            ClientSize = New System.Drawing.Size(1164, 487)
            Controls.Add(splitContainer)
            Controls.Add(commandsPanel)
            MinimumSize = New System.Drawing.Size(860, 320)
            Name = "SnapshotsForm"
            Padding = New System.Windows.Forms.Padding(8)
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Text = "Fence Alternative VB – Istantanee"
            TopMost = True
            commandsPanel.ResumeLayout(False)
            commandsPanel.PerformLayout()
            splitContainer.Panel1.ResumeLayout(False)
            splitContainer.Panel2.ResumeLayout(False)
            splitContainer.Panel2.PerformLayout()
            CType(splitContainer, System.ComponentModel.ISupportInitialize).EndInit()
            splitContainer.ResumeLayout(False)
            previewHost.ResumeLayout(False)
            CType(previewPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
            previewButtonsPanel.ResumeLayout(False)
            previewButtonsPanel.PerformLayout()
            ResumeLayout(False)
            PerformLayout()

        End Sub

        Friend WithEvents snapshotList As System.Windows.Forms.ListView
        Friend WithEvents colName As System.Windows.Forms.ColumnHeader
        Friend WithEvents colType As System.Windows.Forms.ColumnHeader
        Friend WithEvents colCreated As System.Windows.Forms.ColumnHeader
        Friend WithEvents colFences As System.Windows.Forms.ColumnHeader
        Friend WithEvents colMonitors As System.Windows.Forms.ColumnHeader
        Friend WithEvents commandsPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents buttonSaveCurrent As System.Windows.Forms.Button
        Friend WithEvents buttonRestore As System.Windows.Forms.Button
        Friend WithEvents buttonBase As System.Windows.Forms.Button
        Friend WithEvents buttonRename As System.Windows.Forms.Button
        Friend WithEvents buttonDelete As System.Windows.Forms.Button
        Friend WithEvents buttonExport As System.Windows.Forms.Button
        Friend WithEvents buttonImport As System.Windows.Forms.Button
        Friend WithEvents buttonOpenFolder As System.Windows.Forms.Button
        Friend WithEvents filterLabel As System.Windows.Forms.Label
        Friend WithEvents filterComboBox As System.Windows.Forms.ComboBox
        Friend WithEvents buttonClose As System.Windows.Forms.Button
        Friend WithEvents splitContainer As System.Windows.Forms.SplitContainer
        Friend WithEvents previewHost As System.Windows.Forms.Panel
        Friend WithEvents previewLabel As System.Windows.Forms.Label
        Friend WithEvents previewPictureBox As System.Windows.Forms.PictureBox
        Friend WithEvents previewButtonsPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents openImageButton As System.Windows.Forms.Button
    End Class

End Namespace
