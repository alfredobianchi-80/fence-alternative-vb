Namespace UI

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class AboutForm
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
            Me.grid = New System.Windows.Forms.TableLayoutPanel()
            Me.iconPictureBox = New System.Windows.Forms.PictureBox()
            Me.textPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.titleLabel = New System.Windows.Forms.Label()
            Me.versionLabel = New System.Windows.Forms.Label()
            Me.builtLabel = New System.Windows.Forms.Label()
            Me.runtimeLabel = New System.Windows.Forms.Label()
            Me.descriptionLabel = New System.Windows.Forms.Label()
            Me.dataFolderLabel = New System.Windows.Forms.Label()
            Me.dataRow = New System.Windows.Forms.FlowLayoutPanel()
            Me.dataPathLabel = New System.Windows.Forms.Label()
            Me.openButton = New System.Windows.Forms.Button()
            Me.buttonOk = New System.Windows.Forms.Button()
            Me.grid.SuspendLayout()
            Me.textPanel.SuspendLayout()
            Me.dataRow.SuspendLayout()
            CType(Me.iconPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'grid
            '
            Me.grid.AutoSize = True
            Me.grid.ColumnCount = 2
            Me.grid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.grid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.grid.Controls.Add(Me.iconPictureBox, 0, 0)
            Me.grid.Controls.Add(Me.textPanel, 1, 0)
            Me.grid.Controls.Add(Me.buttonOk, 1, 1)
            Me.grid.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grid.Location = New System.Drawing.Point(16, 16)
            Me.grid.Name = "grid"
            Me.grid.RowCount = 2
            Me.grid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.grid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.grid.Size = New System.Drawing.Size(460, 260)
            Me.grid.TabIndex = 0
            '
            'iconPictureBox
            '
            Me.iconPictureBox.Location = New System.Drawing.Point(0, 0)
            Me.iconPictureBox.Margin = New System.Windows.Forms.Padding(0, 0, 16, 0)
            Me.iconPictureBox.Name = "iconPictureBox"
            Me.grid.SetRowSpan(Me.iconPictureBox, 6)
            Me.iconPictureBox.Size = New System.Drawing.Size(64, 64)
            Me.iconPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
            Me.iconPictureBox.TabIndex = 0
            Me.iconPictureBox.TabStop = False
            '
            'textPanel
            '
            Me.textPanel.AutoSize = True
            Me.textPanel.Controls.Add(Me.titleLabel)
            Me.textPanel.Controls.Add(Me.versionLabel)
            Me.textPanel.Controls.Add(Me.builtLabel)
            Me.textPanel.Controls.Add(Me.runtimeLabel)
            Me.textPanel.Controls.Add(Me.descriptionLabel)
            Me.textPanel.Controls.Add(Me.dataFolderLabel)
            Me.textPanel.Controls.Add(Me.dataRow)
            Me.textPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            Me.textPanel.Location = New System.Drawing.Point(83, 3)
            Me.textPanel.Name = "textPanel"
            Me.textPanel.Size = New System.Drawing.Size(370, 200)
            Me.textPanel.TabIndex = 1
            Me.textPanel.WrapContents = False
            '
            'titleLabel
            '
            Me.titleLabel.AutoSize = True
            Me.titleLabel.Font = New System.Drawing.Font("Segoe UI", 13.5!, System.Drawing.FontStyle.Bold)
            Me.titleLabel.Location = New System.Drawing.Point(3, 0)
            Me.titleLabel.Name = "titleLabel"
            Me.titleLabel.Size = New System.Drawing.Size(150, 15)
            Me.titleLabel.TabIndex = 0
            Me.titleLabel.Text = "Fence Alternative VB"
            '
            'versionLabel
            '
            Me.versionLabel.AutoSize = True
            Me.versionLabel.Location = New System.Drawing.Point(3, 22)
            Me.versionLabel.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.versionLabel.Name = "versionLabel"
            Me.versionLabel.Size = New System.Drawing.Size(150, 15)
            Me.versionLabel.TabIndex = 1
            Me.versionLabel.Text = "Versione 0.11.0"
            '
            'builtLabel
            '
            Me.builtLabel.AutoSize = True
            Me.builtLabel.Location = New System.Drawing.Point(3, 44)
            Me.builtLabel.Name = "builtLabel"
            Me.builtLabel.Size = New System.Drawing.Size(150, 15)
            Me.builtLabel.TabIndex = 2
            Me.builtLabel.Text = "Compilata il …"
            '
            'runtimeLabel
            '
            Me.runtimeLabel.AutoSize = True
            Me.runtimeLabel.Location = New System.Drawing.Point(3, 66)
            Me.runtimeLabel.Name = "runtimeLabel"
            Me.runtimeLabel.Size = New System.Drawing.Size(150, 15)
            Me.runtimeLabel.TabIndex = 3
            Me.runtimeLabel.Text = "Ambiente: .NET 8"
            '
            'descriptionLabel
            '
            Me.descriptionLabel.AutoSize = True
            Me.descriptionLabel.Location = New System.Drawing.Point(3, 88)
            Me.descriptionLabel.Margin = New System.Windows.Forms.Padding(3, 10, 3, 0)
            Me.descriptionLabel.MaximumSize = New System.Drawing.Size(360, 0)
            Me.descriptionLabel.Name = "descriptionLabel"
            Me.descriptionLabel.Size = New System.Drawing.Size(150, 15)
            Me.descriptionLabel.TabIndex = 4
            Me.descriptionLabel.Text = "Raggruppa e posiziona le icone del desktop di Windows in contenitori…"
            '
            'dataFolderLabel
            '
            Me.dataFolderLabel.AutoSize = True
            Me.dataFolderLabel.Location = New System.Drawing.Point(3, 110)
            Me.dataFolderLabel.Margin = New System.Windows.Forms.Padding(3, 10, 3, 0)
            Me.dataFolderLabel.Name = "dataFolderLabel"
            Me.dataFolderLabel.Size = New System.Drawing.Size(150, 15)
            Me.dataFolderLabel.TabIndex = 5
            Me.dataFolderLabel.Text = "Cartella dati:"
            '
            'dataRow
            '
            Me.dataRow.AutoSize = True
            Me.dataRow.Controls.Add(Me.dataPathLabel)
            Me.dataRow.Controls.Add(Me.openButton)
            Me.dataRow.Location = New System.Drawing.Point(3, 160)
            Me.dataRow.Name = "dataRow"
            Me.dataRow.Size = New System.Drawing.Size(300, 31)
            Me.dataRow.TabIndex = 6
            Me.dataRow.WrapContents = False
            '
            'dataPathLabel
            '
            Me.dataPathLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.dataPathLabel.AutoSize = True
            Me.dataPathLabel.ForeColor = System.Drawing.SystemColors.GrayText
            Me.dataPathLabel.Location = New System.Drawing.Point(3, 8)
            Me.dataPathLabel.Margin = New System.Windows.Forms.Padding(3, 7, 6, 0)
            Me.dataPathLabel.Name = "dataPathLabel"
            Me.dataPathLabel.Size = New System.Drawing.Size(200, 15)
            Me.dataPathLabel.TabIndex = 0
            Me.dataPathLabel.Text = "%AppData%\FenceAlternativeVB"
            '
            'openButton
            '
            Me.openButton.AutoSize = True
            Me.openButton.Location = New System.Drawing.Point(215, 3)
            Me.openButton.Name = "openButton"
            Me.openButton.Size = New System.Drawing.Size(75, 25)
            Me.openButton.TabIndex = 1
            Me.openButton.Text = "Apri"
            Me.openButton.UseVisualStyleBackColor = True
            '
            'buttonOk
            '
            Me.buttonOk.Anchor = System.Windows.Forms.AnchorStyles.Right
            Me.buttonOk.AutoSize = True
            Me.buttonOk.DialogResult = System.Windows.Forms.DialogResult.OK
            Me.buttonOk.Location = New System.Drawing.Point(378, 220)
            Me.buttonOk.Margin = New System.Windows.Forms.Padding(3, 14, 3, 0)
            Me.buttonOk.Name = "buttonOk"
            Me.buttonOk.Size = New System.Drawing.Size(75, 25)
            Me.buttonOk.TabIndex = 2
            Me.buttonOk.Text = "OK"
            Me.buttonOk.UseVisualStyleBackColor = True
            '
            'AboutForm
            '
            Me.AcceptButton = Me.buttonOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.AutoSize = True
            Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.CancelButton = Me.buttonOk
            Me.ClientSize = New System.Drawing.Size(492, 292)
            Me.Controls.Add(Me.grid)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "AboutForm"
            Me.Padding = New System.Windows.Forms.Padding(16)
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Informazioni su Fence Alternative VB"
            Me.TopMost = True
            CType(Me.iconPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grid.ResumeLayout(False)
            Me.grid.PerformLayout()
            Me.textPanel.ResumeLayout(False)
            Me.textPanel.PerformLayout()
            Me.dataRow.ResumeLayout(False)
            Me.dataRow.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents grid As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents iconPictureBox As System.Windows.Forms.PictureBox
        Friend WithEvents textPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents titleLabel As System.Windows.Forms.Label
        Friend WithEvents versionLabel As System.Windows.Forms.Label
        Friend WithEvents builtLabel As System.Windows.Forms.Label
        Friend WithEvents runtimeLabel As System.Windows.Forms.Label
        Friend WithEvents descriptionLabel As System.Windows.Forms.Label
        Friend WithEvents dataFolderLabel As System.Windows.Forms.Label
        Friend WithEvents dataRow As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents dataPathLabel As System.Windows.Forms.Label
        Friend WithEvents openButton As System.Windows.Forms.Button
        Friend WithEvents buttonOk As System.Windows.Forms.Button
    End Class

End Namespace
