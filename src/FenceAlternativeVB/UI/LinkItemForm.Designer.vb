Namespace UI

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LinkItemForm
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
            Me.mainPanel = New System.Windows.Forms.TableLayoutPanel()
            Me.kindLabel = New System.Windows.Forms.Label()
            Me.kindPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.programRadioButton = New System.Windows.Forms.RadioButton()
            Me.fileRadioButton = New System.Windows.Forms.RadioButton()
            Me.pathLabel = New System.Windows.Forms.Label()
            Me.pathTextBox = New System.Windows.Forms.TextBox()
            Me.browseButton = New System.Windows.Forms.Button()
            Me.argumentsLabel = New System.Windows.Forms.Label()
            Me.argumentsTextBox = New System.Windows.Forms.TextBox()
            Me.workingDirLabel = New System.Windows.Forms.Label()
            Me.workingDirTextBox = New System.Windows.Forms.TextBox()
            Me.workingDirButton = New System.Windows.Forms.Button()
            Me.windowLabel = New System.Windows.Forms.Label()
            Me.windowComboBox = New System.Windows.Forms.ComboBox()
            Me.nameLabel = New System.Windows.Forms.Label()
            Me.nameTextBox = New System.Windows.Forms.TextBox()
            Me.iconLabel = New System.Windows.Forms.Label()
            Me.iconPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.categoryLabel = New System.Windows.Forms.Label()
            Me.categoryComboBox = New System.Windows.Forms.ComboBox()
            Me.descriptionLabel = New System.Windows.Forms.Label()
            Me.descriptionTextBox = New System.Windows.Forms.TextBox()
            Me.iconPictureBox = New System.Windows.Forms.PictureBox()
            Me.iconFileButton = New System.Windows.Forms.Button()
            Me.iconImageButton = New System.Windows.Forms.Button()
            Me.iconResetButton = New System.Windows.Forms.Button()
            Me.buttonsPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.buttonCancel = New System.Windows.Forms.Button()
            Me.buttonOk = New System.Windows.Forms.Button()
            Me.mainPanel.SuspendLayout()
            Me.kindPanel.SuspendLayout()
            Me.iconPanel.SuspendLayout()
            Me.buttonsPanel.SuspendLayout()
            CType(Me.iconPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'mainPanel
            '
            Me.mainPanel.AutoSize = True
            Me.mainPanel.ColumnCount = 3
            Me.mainPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.mainPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.mainPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.mainPanel.Controls.Add(Me.kindLabel, 0, 0)
            Me.mainPanel.Controls.Add(Me.kindPanel, 1, 0)
            Me.mainPanel.Controls.Add(Me.pathLabel, 0, 1)
            Me.mainPanel.Controls.Add(Me.pathTextBox, 1, 1)
            Me.mainPanel.Controls.Add(Me.browseButton, 2, 1)
            Me.mainPanel.Controls.Add(Me.argumentsLabel, 0, 2)
            Me.mainPanel.Controls.Add(Me.argumentsTextBox, 1, 2)
            Me.mainPanel.Controls.Add(Me.workingDirLabel, 0, 3)
            Me.mainPanel.Controls.Add(Me.workingDirTextBox, 1, 3)
            Me.mainPanel.Controls.Add(Me.workingDirButton, 2, 3)
            Me.mainPanel.Controls.Add(Me.windowLabel, 0, 4)
            Me.mainPanel.Controls.Add(Me.windowComboBox, 1, 4)
            Me.mainPanel.Controls.Add(Me.nameLabel, 0, 5)
            Me.mainPanel.Controls.Add(Me.nameTextBox, 1, 5)
            Me.mainPanel.Controls.Add(Me.iconLabel, 0, 6)
            Me.mainPanel.Controls.Add(Me.iconPanel, 1, 6)
            Me.mainPanel.Controls.Add(Me.categoryLabel, 0, 7)
            Me.mainPanel.Controls.Add(Me.categoryComboBox, 1, 7)
            Me.mainPanel.Controls.Add(Me.descriptionLabel, 0, 8)
            Me.mainPanel.Controls.Add(Me.descriptionTextBox, 1, 8)
            Me.mainPanel.Dock = System.Windows.Forms.DockStyle.Top
            Me.mainPanel.Location = New System.Drawing.Point(12, 12)
            Me.mainPanel.Name = "mainPanel"
            Me.mainPanel.RowCount = 9
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.Size = New System.Drawing.Size(536, 270)
            Me.mainPanel.TabIndex = 0
            '
            'kindLabel
            '
            Me.kindLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.kindLabel.AutoSize = True
            Me.kindLabel.Name = "kindLabel"
            Me.kindLabel.Size = New System.Drawing.Size(100, 15)
            Me.kindLabel.TabIndex = 0
            Me.kindLabel.Text = "Tipo:"
            Me.mainPanel.SetColumnSpan(Me.kindPanel, 2)
            '
            'pathLabel
            '
            Me.pathLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.pathLabel.AutoSize = True
            Me.pathLabel.Name = "pathLabel"
            Me.pathLabel.Size = New System.Drawing.Size(100, 15)
            Me.pathLabel.TabIndex = 1
            Me.pathLabel.Text = "Percorso:"
            '
            'pathTextBox
            '
            Me.pathTextBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pathTextBox.Name = "pathTextBox"
            Me.pathTextBox.Size = New System.Drawing.Size(300, 23)
            Me.pathTextBox.TabIndex = 2
            '
            'browseButton
            '
            Me.browseButton.AutoSize = True
            Me.browseButton.Name = "browseButton"
            Me.browseButton.Size = New System.Drawing.Size(90, 27)
            Me.browseButton.TabIndex = 3
            Me.browseButton.Text = "Sfoglia…"
            Me.browseButton.UseVisualStyleBackColor = True
            '
            'argumentsLabel
            '
            Me.argumentsLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.argumentsLabel.AutoSize = True
            Me.argumentsLabel.Name = "argumentsLabel"
            Me.argumentsLabel.Size = New System.Drawing.Size(100, 15)
            Me.argumentsLabel.TabIndex = 4
            Me.argumentsLabel.Text = "Parametri:"
            Me.mainPanel.SetColumnSpan(Me.argumentsTextBox, 2)
            '
            'argumentsTextBox
            '
            Me.argumentsTextBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.argumentsTextBox.Name = "argumentsTextBox"
            Me.argumentsTextBox.Size = New System.Drawing.Size(300, 23)
            Me.argumentsTextBox.TabIndex = 5
            '
            'workingDirLabel
            '
            Me.workingDirLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.workingDirLabel.AutoSize = True
            Me.workingDirLabel.Name = "workingDirLabel"
            Me.workingDirLabel.Size = New System.Drawing.Size(100, 15)
            Me.workingDirLabel.TabIndex = 6
            Me.workingDirLabel.Text = "Cartella di lavoro:"
            '
            'workingDirTextBox
            '
            Me.workingDirTextBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.workingDirTextBox.Name = "workingDirTextBox"
            Me.workingDirTextBox.Size = New System.Drawing.Size(300, 23)
            Me.workingDirTextBox.TabIndex = 7
            '
            'workingDirButton
            '
            Me.workingDirButton.AutoSize = True
            Me.workingDirButton.Name = "workingDirButton"
            Me.workingDirButton.Size = New System.Drawing.Size(90, 27)
            Me.workingDirButton.TabIndex = 8
            Me.workingDirButton.Text = "Sfoglia…"
            Me.workingDirButton.UseVisualStyleBackColor = True
            '
            'windowLabel
            '
            Me.windowLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.windowLabel.AutoSize = True
            Me.windowLabel.Name = "windowLabel"
            Me.windowLabel.Size = New System.Drawing.Size(100, 15)
            Me.windowLabel.TabIndex = 9
            Me.windowLabel.Text = "Finestra all'avvio:"
            Me.mainPanel.SetColumnSpan(Me.windowComboBox, 2)
            '
            'nameLabel
            '
            Me.nameLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.nameLabel.AutoSize = True
            Me.nameLabel.Name = "nameLabel"
            Me.nameLabel.Size = New System.Drawing.Size(100, 15)
            Me.nameLabel.TabIndex = 10
            Me.nameLabel.Text = "Nome mostrato:"
            Me.mainPanel.SetColumnSpan(Me.nameTextBox, 2)
            '
            'nameTextBox
            '
            Me.nameTextBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.nameTextBox.Name = "nameTextBox"
            Me.nameTextBox.Size = New System.Drawing.Size(300, 23)
            Me.nameTextBox.TabIndex = 11
            '
            'iconLabel
            '
            Me.iconLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.iconLabel.AutoSize = True
            Me.iconLabel.Name = "iconLabel"
            Me.iconLabel.Size = New System.Drawing.Size(100, 15)
            Me.iconLabel.TabIndex = 12
            Me.iconLabel.Text = "Icona:"
            Me.mainPanel.SetColumnSpan(Me.iconPanel, 2)
            '
            'kindPanel
            '
            Me.kindPanel.AutoSize = True
            Me.kindPanel.Controls.Add(Me.programRadioButton)
            Me.kindPanel.Controls.Add(Me.fileRadioButton)
            Me.kindPanel.Name = "kindPanel"
            Me.kindPanel.Size = New System.Drawing.Size(200, 25)
            Me.kindPanel.TabIndex = 1
            '
            'programRadioButton
            '
            Me.programRadioButton.AutoSize = True
            Me.programRadioButton.Name = "programRadioButton"
            Me.programRadioButton.Size = New System.Drawing.Size(90, 19)
            Me.programRadioButton.TabIndex = 0
            Me.programRadioButton.TabStop = True
            Me.programRadioButton.Text = "Programma"
            Me.programRadioButton.UseVisualStyleBackColor = True
            '
            'fileRadioButton
            '
            Me.fileRadioButton.AutoSize = True
            Me.fileRadioButton.Name = "fileRadioButton"
            Me.fileRadioButton.Size = New System.Drawing.Size(90, 19)
            Me.fileRadioButton.TabIndex = 1
            Me.fileRadioButton.TabStop = True
            Me.fileRadioButton.Text = "File"
            Me.fileRadioButton.UseVisualStyleBackColor = True
            '
            'windowComboBox
            '
            Me.windowComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.windowComboBox.FormattingEnabled = True
            Me.windowComboBox.Name = "windowComboBox"
            Me.windowComboBox.Size = New System.Drawing.Size(200, 23)
            Me.windowComboBox.TabIndex = 9
            '
            'iconPanel
            '
            Me.iconPanel.AutoSize = True
            Me.iconPanel.Controls.Add(Me.iconPictureBox)
            Me.iconPanel.Controls.Add(Me.iconFileButton)
            Me.iconPanel.Controls.Add(Me.iconImageButton)
            Me.iconPanel.Controls.Add(Me.iconResetButton)
            Me.iconPanel.Name = "iconPanel"
            Me.iconPanel.Size = New System.Drawing.Size(420, 56)
            Me.iconPanel.TabIndex = 13
            '
            'iconPictureBox
            '
            Me.iconPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.iconPictureBox.Name = "iconPictureBox"
            Me.iconPictureBox.Size = New System.Drawing.Size(50, 50)
            Me.iconPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
            Me.iconPictureBox.TabIndex = 0
            Me.iconPictureBox.TabStop = False
            '
            'iconFileButton
            '
            Me.iconFileButton.AutoSize = True
            Me.iconFileButton.Margin = New System.Windows.Forms.Padding(6, 13, 0, 3)
            Me.iconFileButton.Name = "iconFileButton"
            Me.iconFileButton.Size = New System.Drawing.Size(110, 27)
            Me.iconFileButton.TabIndex = 1
            Me.iconFileButton.Text = "Da file di icone…"
            Me.iconFileButton.UseVisualStyleBackColor = True
            '
            'iconImageButton
            '
            Me.iconImageButton.AutoSize = True
            Me.iconImageButton.Margin = New System.Windows.Forms.Padding(6, 13, 0, 3)
            Me.iconImageButton.Name = "iconImageButton"
            Me.iconImageButton.Size = New System.Drawing.Size(110, 27)
            Me.iconImageButton.TabIndex = 2
            Me.iconImageButton.Text = "Da immagine…"
            Me.iconImageButton.UseVisualStyleBackColor = True
            '
            'iconResetButton
            '
            Me.iconResetButton.AutoSize = True
            Me.iconResetButton.Margin = New System.Windows.Forms.Padding(6, 13, 0, 3)
            Me.iconResetButton.Name = "iconResetButton"
            Me.iconResetButton.Size = New System.Drawing.Size(110, 27)
            Me.iconResetButton.TabIndex = 3
            Me.iconResetButton.Text = "Predefinita"
            Me.iconResetButton.UseVisualStyleBackColor = True
            '
            'categoryLabel
            '
            Me.categoryLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.categoryLabel.AutoSize = True
            Me.categoryLabel.Name = "categoryLabel"
            Me.categoryLabel.Size = New System.Drawing.Size(100, 15)
            Me.categoryLabel.TabIndex = 14
            Me.categoryLabel.Text = "Categoria:"
            Me.categoryLabel.Visible = False
            Me.mainPanel.SetColumnSpan(Me.categoryComboBox, 2)
            '
            'categoryComboBox
            '
            Me.categoryComboBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.categoryComboBox.FormattingEnabled = True
            Me.categoryComboBox.Name = "categoryComboBox"
            Me.categoryComboBox.Size = New System.Drawing.Size(300, 23)
            Me.categoryComboBox.TabIndex = 15
            Me.categoryComboBox.Visible = False
            '
            'descriptionLabel
            '
            Me.descriptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.descriptionLabel.AutoSize = True
            Me.descriptionLabel.Name = "descriptionLabel"
            Me.descriptionLabel.Size = New System.Drawing.Size(100, 15)
            Me.descriptionLabel.TabIndex = 16
            Me.descriptionLabel.Text = "Descrizione:"
            Me.descriptionLabel.Visible = False
            Me.mainPanel.SetColumnSpan(Me.descriptionTextBox, 2)
            '
            'descriptionTextBox
            '
            Me.descriptionTextBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.descriptionTextBox.Name = "descriptionTextBox"
            Me.descriptionTextBox.Size = New System.Drawing.Size(300, 23)
            Me.descriptionTextBox.TabIndex = 17
            Me.descriptionTextBox.Visible = False
            '
            'buttonsPanel
            '
            Me.buttonsPanel.AutoSize = True
            Me.buttonsPanel.Controls.Add(Me.buttonCancel)
            Me.buttonsPanel.Controls.Add(Me.buttonOk)
            Me.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.buttonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.buttonsPanel.Name = "buttonsPanel"
            Me.buttonsPanel.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.buttonsPanel.Size = New System.Drawing.Size(536, 41)
            Me.buttonsPanel.TabIndex = 1
            '
            'buttonCancel
            '
            Me.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.buttonCancel.Name = "buttonCancel"
            Me.buttonCancel.Size = New System.Drawing.Size(90, 28)
            Me.buttonCancel.TabIndex = 0
            Me.buttonCancel.Text = "Annulla"
            Me.buttonCancel.UseVisualStyleBackColor = True
            '
            'buttonOk
            '
            Me.buttonOk.Name = "buttonOk"
            Me.buttonOk.Size = New System.Drawing.Size(90, 28)
            Me.buttonOk.TabIndex = 1
            Me.buttonOk.Text = "OK"
            Me.buttonOk.UseVisualStyleBackColor = True
            '
            'LinkItemForm
            '
            Me.AcceptButton = Me.buttonOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.CancelButton = Me.buttonCancel
            Me.ClientSize = New System.Drawing.Size(560, 340)
            Me.Controls.Add(Me.mainPanel)
            Me.Controls.Add(Me.buttonsPanel)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "LinkItemForm"
            Me.Padding = New System.Windows.Forms.Padding(12)
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Nuovo collegamento"
            Me.TopMost = True
            Me.mainPanel.ResumeLayout(False)
            Me.mainPanel.PerformLayout()
            Me.kindPanel.ResumeLayout(False)
            Me.kindPanel.PerformLayout()
            Me.iconPanel.ResumeLayout(False)
            Me.iconPanel.PerformLayout()
            Me.buttonsPanel.ResumeLayout(False)
            Me.buttonsPanel.PerformLayout()
            CType(Me.iconPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents mainPanel As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents categoryLabel As System.Windows.Forms.Label
        Friend WithEvents categoryComboBox As System.Windows.Forms.ComboBox
        Friend WithEvents descriptionLabel As System.Windows.Forms.Label
        Friend WithEvents descriptionTextBox As System.Windows.Forms.TextBox
        Friend WithEvents kindLabel As System.Windows.Forms.Label
        Friend WithEvents kindPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents programRadioButton As System.Windows.Forms.RadioButton
        Friend WithEvents fileRadioButton As System.Windows.Forms.RadioButton
        Friend WithEvents pathLabel As System.Windows.Forms.Label
        Friend WithEvents pathTextBox As System.Windows.Forms.TextBox
        Friend WithEvents browseButton As System.Windows.Forms.Button
        Friend WithEvents argumentsLabel As System.Windows.Forms.Label
        Friend WithEvents argumentsTextBox As System.Windows.Forms.TextBox
        Friend WithEvents workingDirLabel As System.Windows.Forms.Label
        Friend WithEvents workingDirTextBox As System.Windows.Forms.TextBox
        Friend WithEvents workingDirButton As System.Windows.Forms.Button
        Friend WithEvents windowLabel As System.Windows.Forms.Label
        Friend WithEvents windowComboBox As System.Windows.Forms.ComboBox
        Friend WithEvents nameLabel As System.Windows.Forms.Label
        Friend WithEvents nameTextBox As System.Windows.Forms.TextBox
        Friend WithEvents iconLabel As System.Windows.Forms.Label
        Friend WithEvents iconPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents iconPictureBox As System.Windows.Forms.PictureBox
        Friend WithEvents iconFileButton As System.Windows.Forms.Button
        Friend WithEvents iconImageButton As System.Windows.Forms.Button
        Friend WithEvents iconResetButton As System.Windows.Forms.Button
        Friend WithEvents buttonsPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents buttonCancel As System.Windows.Forms.Button
        Friend WithEvents buttonOk As System.Windows.Forms.Button
    End Class

End Namespace
