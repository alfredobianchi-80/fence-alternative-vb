Namespace UI

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FenceSettingsForm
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
            Me.titlePanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.titleLabel = New System.Windows.Forms.Label()
            Me.titleTextBox = New System.Windows.Forms.TextBox()
            Me.appearanceHeader = New System.Windows.Forms.Label()
            Me.colorsPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.backgroundColorButton = New System.Windows.Forms.Button()
            Me.titleColorButton = New System.Windows.Forms.Button()
            Me.labelColorButton = New System.Windows.Forms.Button()
            Me.resetColorsButton = New System.Windows.Forms.Button()
            Me.opacityPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.opacityLabel = New System.Windows.Forms.Label()
            Me.opacityUpDown = New System.Windows.Forms.NumericUpDown()
            Me.fontSizePanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.fontSizeLabel = New System.Windows.Forms.Label()
            Me.fontSizeUpDown = New System.Windows.Forms.NumericUpDown()
            Me.fitWidthCheckBox = New System.Windows.Forms.CheckBox()
            Me.behaviorHeader = New System.Windows.Forms.Label()
            Me.alwaysVisibleCheckBox = New System.Windows.Forms.CheckBox()
            Me.receivesNewFilesCheckBox = New System.Windows.Forms.CheckBox()
            Me.locksHeader = New System.Windows.Forms.Label()
            Me.frozenCheckBox = New System.Windows.Forms.CheckBox()
            Me.lockPositionCheckBox = New System.Windows.Forms.CheckBox()
            Me.lockSizeCheckBox = New System.Windows.Forms.CheckBox()
            Me.buttonsPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.buttonApply = New System.Windows.Forms.Button()
            Me.buttonCancel = New System.Windows.Forms.Button()
            Me.buttonOk = New System.Windows.Forms.Button()
            Me.mainPanel.SuspendLayout()
            Me.titlePanel.SuspendLayout()
            Me.colorsPanel.SuspendLayout()
            Me.opacityPanel.SuspendLayout()
            Me.fontSizePanel.SuspendLayout()
            Me.buttonsPanel.SuspendLayout()
            CType(Me.opacityUpDown, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.fontSizeUpDown, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'mainPanel
            '
            Me.mainPanel.AutoSize = True
            Me.mainPanel.ColumnCount = 1
            Me.mainPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.mainPanel.Controls.Add(Me.titlePanel, 0, 0)
            Me.mainPanel.Controls.Add(Me.appearanceHeader, 0, 1)
            Me.mainPanel.Controls.Add(Me.colorsPanel, 0, 2)
            Me.mainPanel.Controls.Add(Me.opacityPanel, 0, 3)
            Me.mainPanel.Controls.Add(Me.fontSizePanel, 0, 4)
            Me.mainPanel.Controls.Add(Me.fitWidthCheckBox, 0, 5)
            Me.mainPanel.Controls.Add(Me.behaviorHeader, 0, 6)
            Me.mainPanel.Controls.Add(Me.alwaysVisibleCheckBox, 0, 7)
            Me.mainPanel.Controls.Add(Me.receivesNewFilesCheckBox, 0, 8)
            Me.mainPanel.Controls.Add(Me.locksHeader, 0, 9)
            Me.mainPanel.Controls.Add(Me.frozenCheckBox, 0, 10)
            Me.mainPanel.Controls.Add(Me.lockPositionCheckBox, 0, 11)
            Me.mainPanel.Controls.Add(Me.lockSizeCheckBox, 0, 12)
            Me.mainPanel.Controls.Add(Me.buttonsPanel, 0, 13)
            Me.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill
            Me.mainPanel.Location = New System.Drawing.Point(12, 12)
            Me.mainPanel.Name = "mainPanel"
            Me.mainPanel.RowCount = 14
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.Size = New System.Drawing.Size(520, 420)
            Me.mainPanel.TabIndex = 0
            '
            'titlePanel
            '
            Me.titlePanel.AutoSize = True
            Me.titlePanel.Controls.Add(Me.titleLabel)
            Me.titlePanel.Controls.Add(Me.titleTextBox)
            Me.titlePanel.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            Me.titlePanel.Name = "titlePanel"
            Me.titlePanel.Size = New System.Drawing.Size(500, 29)
            Me.titlePanel.TabIndex = 0
            '
            'titleLabel
            '
            Me.titleLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.titleLabel.AutoSize = True
            Me.titleLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.titleLabel.Name = "titleLabel"
            Me.titleLabel.Size = New System.Drawing.Size(120, 15)
            Me.titleLabel.TabIndex = 0
            Me.titleLabel.Text = "Titolo:"
            '
            'titleTextBox
            '
            Me.titleTextBox.Name = "titleTextBox"
            Me.titleTextBox.Size = New System.Drawing.Size(260, 23)
            Me.titleTextBox.TabIndex = 1
            '
            'appearanceHeader
            '
            Me.appearanceHeader.AutoSize = True
            Me.appearanceHeader.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.appearanceHeader.Margin = New System.Windows.Forms.Padding(0, 12, 0, 4)
            Me.appearanceHeader.Name = "appearanceHeader"
            Me.appearanceHeader.Size = New System.Drawing.Size(60, 15)
            Me.appearanceHeader.TabIndex = 1
            Me.appearanceHeader.Text = "Aspetto"
            '
            'colorsPanel
            '
            Me.colorsPanel.AutoSize = True
            Me.colorsPanel.Controls.Add(Me.backgroundColorButton)
            Me.colorsPanel.Controls.Add(Me.titleColorButton)
            Me.colorsPanel.Controls.Add(Me.labelColorButton)
            Me.colorsPanel.Controls.Add(Me.resetColorsButton)
            Me.colorsPanel.Name = "colorsPanel"
            Me.colorsPanel.Size = New System.Drawing.Size(500, 29)
            Me.colorsPanel.TabIndex = 2
            '
            'backgroundColorButton
            '
            Me.backgroundColorButton.AutoSize = True
            Me.backgroundColorButton.Name = "backgroundColorButton"
            Me.backgroundColorButton.Size = New System.Drawing.Size(110, 25)
            Me.backgroundColorButton.TabIndex = 0
            Me.backgroundColorButton.Text = "Sfondo…"
            Me.backgroundColorButton.UseVisualStyleBackColor = False
            '
            'titleColorButton
            '
            Me.titleColorButton.AutoSize = True
            Me.titleColorButton.Name = "titleColorButton"
            Me.titleColorButton.Size = New System.Drawing.Size(110, 25)
            Me.titleColorButton.TabIndex = 1
            Me.titleColorButton.Text = "Testo del titolo…"
            Me.titleColorButton.UseVisualStyleBackColor = False
            '
            'labelColorButton
            '
            Me.labelColorButton.AutoSize = True
            Me.labelColorButton.Name = "labelColorButton"
            Me.labelColorButton.Size = New System.Drawing.Size(110, 25)
            Me.labelColorButton.TabIndex = 2
            Me.labelColorButton.Text = "Testo delle icone…"
            Me.labelColorButton.UseVisualStyleBackColor = False
            '
            'resetColorsButton
            '
            Me.resetColorsButton.AutoSize = True
            Me.resetColorsButton.Name = "resetColorsButton"
            Me.resetColorsButton.Size = New System.Drawing.Size(110, 25)
            Me.resetColorsButton.TabIndex = 3
            Me.resetColorsButton.Text = "Ripristina colori predefiniti"
            Me.resetColorsButton.UseVisualStyleBackColor = True
            '
            'opacityPanel
            '
            Me.opacityPanel.AutoSize = True
            Me.opacityPanel.Controls.Add(Me.opacityLabel)
            Me.opacityPanel.Controls.Add(Me.opacityUpDown)
            Me.opacityPanel.Name = "opacityPanel"
            Me.opacityPanel.Size = New System.Drawing.Size(500, 29)
            Me.opacityPanel.TabIndex = 3
            '
            'opacityLabel
            '
            Me.opacityLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.opacityLabel.AutoSize = True
            Me.opacityLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.opacityLabel.Name = "opacityLabel"
            Me.opacityLabel.Size = New System.Drawing.Size(120, 15)
            Me.opacityLabel.TabIndex = 0
            Me.opacityLabel.Text = "Opacità dello sfondo (%):"
            '
            'opacityUpDown
            '
            Me.opacityUpDown.Increment = New Decimal(New Integer() {5, 0, 0, 0})
            Me.opacityUpDown.Maximum = New Decimal(New Integer() {100, 0, 0, 0})
            Me.opacityUpDown.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
            Me.opacityUpDown.Name = "opacityUpDown"
            Me.opacityUpDown.Size = New System.Drawing.Size(70, 23)
            Me.opacityUpDown.TabIndex = 1
            Me.opacityUpDown.Value = New Decimal(New Integer() {5, 0, 0, 0})
            '
            'fontSizePanel
            '
            Me.fontSizePanel.AutoSize = True
            Me.fontSizePanel.Controls.Add(Me.fontSizeLabel)
            Me.fontSizePanel.Controls.Add(Me.fontSizeUpDown)
            Me.fontSizePanel.Name = "fontSizePanel"
            Me.fontSizePanel.Size = New System.Drawing.Size(500, 29)
            Me.fontSizePanel.TabIndex = 4
            '
            'fontSizeLabel
            '
            Me.fontSizeLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.fontSizeLabel.AutoSize = True
            Me.fontSizeLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.fontSizeLabel.Name = "fontSizeLabel"
            Me.fontSizeLabel.Size = New System.Drawing.Size(120, 15)
            Me.fontSizeLabel.TabIndex = 0
            Me.fontSizeLabel.Text = "Dimensione del testo delle icone (punti):"
            '
            'fontSizeUpDown
            '
            Me.fontSizeUpDown.DecimalPlaces = 1
            Me.fontSizeUpDown.Increment = New Decimal(New Integer() {5, 0, 0, 65536})
            Me.fontSizeUpDown.Maximum = New Decimal(New Integer() {16, 0, 0, 0})
            Me.fontSizeUpDown.Minimum = New Decimal(New Integer() {7, 0, 0, 0})
            Me.fontSizeUpDown.Name = "fontSizeUpDown"
            Me.fontSizeUpDown.Size = New System.Drawing.Size(70, 23)
            Me.fontSizeUpDown.TabIndex = 1
            Me.fontSizeUpDown.Value = New Decimal(New Integer() {7, 0, 0, 0})
            '
            'fitWidthCheckBox
            '
            Me.fitWidthCheckBox.AutoSize = True
            Me.fitWidthCheckBox.Name = "fitWidthCheckBox"
            Me.fitWidthCheckBox.Size = New System.Drawing.Size(300, 19)
            Me.fitWidthCheckBox.TabIndex = 5
            Me.fitWidthCheckBox.Text = "Larghezza adattata alle icone (nessuno spazio a destra dell'ultima icona)"
            Me.fitWidthCheckBox.UseVisualStyleBackColor = True
            '
            'behaviorHeader
            '
            Me.behaviorHeader.AutoSize = True
            Me.behaviorHeader.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.behaviorHeader.Margin = New System.Windows.Forms.Padding(0, 12, 0, 4)
            Me.behaviorHeader.Name = "behaviorHeader"
            Me.behaviorHeader.Size = New System.Drawing.Size(60, 15)
            Me.behaviorHeader.TabIndex = 6
            Me.behaviorHeader.Text = "Comportamento"
            '
            'alwaysVisibleCheckBox
            '
            Me.alwaysVisibleCheckBox.AutoSize = True
            Me.alwaysVisibleCheckBox.Name = "alwaysVisibleCheckBox"
            Me.alwaysVisibleCheckBox.Size = New System.Drawing.Size(300, 19)
            Me.alwaysVisibleCheckBox.TabIndex = 7
            Me.alwaysVisibleCheckBox.Text = "Resta visibile con ""Nascondi"""
            Me.alwaysVisibleCheckBox.UseVisualStyleBackColor = True
            '
            'receivesNewFilesCheckBox
            '
            Me.receivesNewFilesCheckBox.AutoSize = True
            Me.receivesNewFilesCheckBox.Name = "receivesNewFilesCheckBox"
            Me.receivesNewFilesCheckBox.Size = New System.Drawing.Size(300, 19)
            Me.receivesNewFilesCheckBox.TabIndex = 8
            Me.receivesNewFilesCheckBox.Text = "Ricevi i nuovi file del desktop"
            Me.receivesNewFilesCheckBox.UseVisualStyleBackColor = True
            '
            'locksHeader
            '
            Me.locksHeader.AutoSize = True
            Me.locksHeader.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.locksHeader.Margin = New System.Windows.Forms.Padding(0, 12, 0, 4)
            Me.locksHeader.Name = "locksHeader"
            Me.locksHeader.Size = New System.Drawing.Size(60, 15)
            Me.locksHeader.TabIndex = 9
            Me.locksHeader.Text = "Blocchi"
            '
            'frozenCheckBox
            '
            Me.frozenCheckBox.AutoSize = True
            Me.frozenCheckBox.Name = "frozenCheckBox"
            Me.frozenCheckBox.Size = New System.Drawing.Size(300, 19)
            Me.frozenCheckBox.TabIndex = 10
            Me.frozenCheckBox.Text = "Congela il contenuto"
            Me.frozenCheckBox.UseVisualStyleBackColor = True
            '
            'lockPositionCheckBox
            '
            Me.lockPositionCheckBox.AutoSize = True
            Me.lockPositionCheckBox.Name = "lockPositionCheckBox"
            Me.lockPositionCheckBox.Size = New System.Drawing.Size(300, 19)
            Me.lockPositionCheckBox.TabIndex = 11
            Me.lockPositionCheckBox.Text = "Blocca posizione"
            Me.lockPositionCheckBox.UseVisualStyleBackColor = True
            '
            'lockSizeCheckBox
            '
            Me.lockSizeCheckBox.AutoSize = True
            Me.lockSizeCheckBox.Name = "lockSizeCheckBox"
            Me.lockSizeCheckBox.Size = New System.Drawing.Size(300, 19)
            Me.lockSizeCheckBox.TabIndex = 12
            Me.lockSizeCheckBox.Text = "Blocca dimensione"
            Me.lockSizeCheckBox.UseVisualStyleBackColor = True
            '
            'buttonsPanel
            '
            Me.buttonsPanel.AutoSize = True
            Me.buttonsPanel.Controls.Add(Me.buttonApply)
            Me.buttonsPanel.Controls.Add(Me.buttonCancel)
            Me.buttonsPanel.Controls.Add(Me.buttonOk)
            Me.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Fill
            Me.buttonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.buttonsPanel.Margin = New System.Windows.Forms.Padding(0, 14, 0, 0)
            Me.buttonsPanel.Name = "buttonsPanel"
            Me.buttonsPanel.Size = New System.Drawing.Size(500, 31)
            Me.buttonsPanel.TabIndex = 13
            '
            'buttonApply
            '
            Me.buttonApply.AutoSize = True
            Me.buttonApply.Name = "buttonApply"
            Me.buttonApply.Size = New System.Drawing.Size(75, 25)
            Me.buttonApply.TabIndex = 2
            Me.buttonApply.Text = "Applica"
            Me.buttonApply.UseVisualStyleBackColor = True
            '
            'buttonCancel
            '
            Me.buttonCancel.AutoSize = True
            Me.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.buttonCancel.Name = "buttonCancel"
            Me.buttonCancel.Size = New System.Drawing.Size(75, 25)
            Me.buttonCancel.TabIndex = 1
            Me.buttonCancel.Text = "Annulla"
            Me.buttonCancel.UseVisualStyleBackColor = True
            '
            'buttonOk
            '
            Me.buttonOk.AutoSize = True
            Me.buttonOk.DialogResult = System.Windows.Forms.DialogResult.OK
            Me.buttonOk.Name = "buttonOk"
            Me.buttonOk.Size = New System.Drawing.Size(75, 25)
            Me.buttonOk.TabIndex = 0
            Me.buttonOk.Text = "OK"
            Me.buttonOk.UseVisualStyleBackColor = True
            '
            'FenceSettingsForm
            '
            Me.AcceptButton = Me.buttonOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.AutoSize = True
            Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.CancelButton = Me.buttonCancel
            Me.ClientSize = New System.Drawing.Size(544, 444)
            Me.Controls.Add(Me.mainPanel)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "FenceSettingsForm"
            Me.Padding = New System.Windows.Forms.Padding(12)
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Configura contenitore"
            Me.TopMost = True
            CType(Me.opacityUpDown, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.fontSizeUpDown, System.ComponentModel.ISupportInitialize).EndInit()
            Me.mainPanel.ResumeLayout(False)
            Me.mainPanel.PerformLayout()
            Me.titlePanel.ResumeLayout(False)
            Me.titlePanel.PerformLayout()
            Me.colorsPanel.ResumeLayout(False)
            Me.colorsPanel.PerformLayout()
            Me.opacityPanel.ResumeLayout(False)
            Me.opacityPanel.PerformLayout()
            Me.fontSizePanel.ResumeLayout(False)
            Me.fontSizePanel.PerformLayout()
            Me.buttonsPanel.ResumeLayout(False)
            Me.buttonsPanel.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents mainPanel As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents titlePanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents titleLabel As System.Windows.Forms.Label
        Friend WithEvents titleTextBox As System.Windows.Forms.TextBox
        Friend WithEvents appearanceHeader As System.Windows.Forms.Label
        Friend WithEvents colorsPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents backgroundColorButton As System.Windows.Forms.Button
        Friend WithEvents titleColorButton As System.Windows.Forms.Button
        Friend WithEvents labelColorButton As System.Windows.Forms.Button
        Friend WithEvents resetColorsButton As System.Windows.Forms.Button
        Friend WithEvents opacityPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents opacityLabel As System.Windows.Forms.Label
        Friend WithEvents opacityUpDown As System.Windows.Forms.NumericUpDown
        Friend WithEvents fontSizePanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents fontSizeLabel As System.Windows.Forms.Label
        Friend WithEvents fontSizeUpDown As System.Windows.Forms.NumericUpDown
        Friend WithEvents fitWidthCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents behaviorHeader As System.Windows.Forms.Label
        Friend WithEvents alwaysVisibleCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents receivesNewFilesCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents locksHeader As System.Windows.Forms.Label
        Friend WithEvents frozenCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents lockPositionCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents lockSizeCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents buttonsPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents buttonApply As System.Windows.Forms.Button
        Friend WithEvents buttonCancel As System.Windows.Forms.Button
        Friend WithEvents buttonOk As System.Windows.Forms.Button
    End Class

End Namespace
