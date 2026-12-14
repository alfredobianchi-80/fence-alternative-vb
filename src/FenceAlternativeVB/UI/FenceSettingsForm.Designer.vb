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
            Me.folderHeader = New System.Windows.Forms.Label()
            Me.folderPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.folderLabel = New System.Windows.Forms.Label()
            Me.folderTextBox = New System.Windows.Forms.TextBox()
            Me.folderBrowseButton = New System.Windows.Forms.Button()
            Me.folderOptionsPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.folderSortLabel = New System.Windows.Forms.Label()
            Me.folderSortComboBox = New System.Windows.Forms.ComboBox()
            Me.folderFilterLabel = New System.Windows.Forms.Label()
            Me.folderFilterTextBox = New System.Windows.Forms.TextBox()
            Me.folderLimitPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.folderMaxLabel = New System.Windows.Forms.Label()
            Me.folderMaxUpDown = New System.Windows.Forms.NumericUpDown()
            Me.folderViewLabel = New System.Windows.Forms.Label()
            Me.folderViewComboBox = New System.Windows.Forms.ComboBox()
            Me.appearanceHeader = New System.Windows.Forms.Label()
            Me.colorsGrid = New System.Windows.Forms.TableLayoutPanel()
            Me.backgroundColorLabel = New System.Windows.Forms.Label()
            Me.backgroundColorButton = New System.Windows.Forms.Button()
            Me.titleColorLabel = New System.Windows.Forms.Label()
            Me.titleColorButton = New System.Windows.Forms.Button()
            Me.labelColorLabel = New System.Windows.Forms.Label()
            Me.labelColorButton = New System.Windows.Forms.Button()
            Me.resetColorsPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.resetColorsButton = New System.Windows.Forms.Button()
            Me.opacityPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.opacityLabel = New System.Windows.Forms.Label()
            Me.opacityUpDown = New System.Windows.Forms.NumericUpDown()
            Me.opacity15Button = New System.Windows.Forms.Button()
            Me.opacity25Button = New System.Windows.Forms.Button()
            Me.opacity35Button = New System.Windows.Forms.Button()
            Me.opacity50Button = New System.Windows.Forms.Button()
            Me.opacity65Button = New System.Windows.Forms.Button()
            Me.opacity80Button = New System.Windows.Forms.Button()
            Me.opacity100Button = New System.Windows.Forms.Button()
            Me.fontsGrid = New System.Windows.Forms.TableLayoutPanel()
            Me.titleFontLabel = New System.Windows.Forms.Label()
            Me.titleFontButton = New System.Windows.Forms.Button()
            Me.labelFontLabel = New System.Windows.Forms.Label()
            Me.labelFontButton = New System.Windows.Forms.Button()
            Me.fitWidthCheckBox = New System.Windows.Forms.CheckBox()
            Me.fitHeightCheckBox = New System.Windows.Forms.CheckBox()
            Me.resetAppearancePanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.resetAppearanceButton = New System.Windows.Forms.Button()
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
            Me.folderPanel.SuspendLayout()
            Me.folderOptionsPanel.SuspendLayout()
            Me.folderLimitPanel.SuspendLayout()
            Me.colorsGrid.SuspendLayout()
            Me.resetColorsPanel.SuspendLayout()
            Me.opacityPanel.SuspendLayout()
            Me.fontsGrid.SuspendLayout()
            Me.resetAppearancePanel.SuspendLayout()
            Me.buttonsPanel.SuspendLayout()
            CType(Me.folderMaxUpDown, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.opacityUpDown, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'mainPanel
            '
            Me.mainPanel.AutoSize = True
            Me.mainPanel.ColumnCount = 1
            Me.mainPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.mainPanel.Controls.Add(Me.titlePanel, 0, 0)
            Me.mainPanel.Controls.Add(Me.folderHeader, 0, 1)
            Me.mainPanel.Controls.Add(Me.folderPanel, 0, 2)
            Me.mainPanel.Controls.Add(Me.folderOptionsPanel, 0, 3)
            Me.mainPanel.Controls.Add(Me.folderLimitPanel, 0, 4)
            Me.mainPanel.Controls.Add(Me.appearanceHeader, 0, 5)
            Me.mainPanel.Controls.Add(Me.colorsGrid, 0, 6)
            Me.mainPanel.Controls.Add(Me.resetColorsPanel, 0, 7)
            Me.mainPanel.Controls.Add(Me.opacityPanel, 0, 8)
            Me.mainPanel.Controls.Add(Me.fontsGrid, 0, 9)
            Me.mainPanel.Controls.Add(Me.fitWidthCheckBox, 0, 10)
            Me.mainPanel.Controls.Add(Me.fitHeightCheckBox, 0, 11)
            Me.mainPanel.Controls.Add(Me.resetAppearancePanel, 0, 12)
            Me.mainPanel.Controls.Add(Me.behaviorHeader, 0, 13)
            Me.mainPanel.Controls.Add(Me.alwaysVisibleCheckBox, 0, 14)
            Me.mainPanel.Controls.Add(Me.receivesNewFilesCheckBox, 0, 15)
            Me.mainPanel.Controls.Add(Me.locksHeader, 0, 16)
            Me.mainPanel.Controls.Add(Me.frozenCheckBox, 0, 17)
            Me.mainPanel.Controls.Add(Me.lockPositionCheckBox, 0, 18)
            Me.mainPanel.Controls.Add(Me.lockSizeCheckBox, 0, 19)
            Me.mainPanel.Controls.Add(Me.buttonsPanel, 0, 20)
            Me.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill
            Me.mainPanel.Location = New System.Drawing.Point(12, 12)
            Me.mainPanel.Name = "mainPanel"
            Me.mainPanel.RowCount = 21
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
            'folderHeader
            '
            Me.folderHeader.AutoSize = True
            Me.folderHeader.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.folderHeader.Margin = New System.Windows.Forms.Padding(0, 12, 0, 4)
            Me.folderHeader.Name = "folderHeader"
            Me.folderHeader.Size = New System.Drawing.Size(60, 15)
            Me.folderHeader.TabIndex = 1
            Me.folderHeader.Text = "Cartella"
            '
            'folderPanel
            '
            Me.folderPanel.AutoSize = True
            Me.folderPanel.Controls.Add(Me.folderLabel)
            Me.folderPanel.Controls.Add(Me.folderTextBox)
            Me.folderPanel.Controls.Add(Me.folderBrowseButton)
            Me.folderPanel.Name = "folderPanel"
            Me.folderPanel.Size = New System.Drawing.Size(500, 29)
            Me.folderPanel.TabIndex = 2
            '
            'folderLabel
            '
            Me.folderLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.folderLabel.AutoSize = True
            Me.folderLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.folderLabel.Name = "folderLabel"
            Me.folderLabel.Size = New System.Drawing.Size(120, 15)
            Me.folderLabel.TabIndex = 0
            Me.folderLabel.Text = "Cartella:"
            '
            'folderTextBox
            '
            Me.folderTextBox.Name = "folderTextBox"
            Me.folderTextBox.Size = New System.Drawing.Size(320, 23)
            Me.folderTextBox.TabIndex = 1
            '
            'folderBrowseButton
            '
            Me.folderBrowseButton.AutoSize = True
            Me.folderBrowseButton.Name = "folderBrowseButton"
            Me.folderBrowseButton.Size = New System.Drawing.Size(110, 25)
            Me.folderBrowseButton.TabIndex = 2
            Me.folderBrowseButton.Text = "Sfoglia…"
            Me.folderBrowseButton.UseVisualStyleBackColor = True
            '
            'folderOptionsPanel
            '
            Me.folderOptionsPanel.AutoSize = True
            Me.folderOptionsPanel.Controls.Add(Me.folderSortLabel)
            Me.folderOptionsPanel.Controls.Add(Me.folderSortComboBox)
            Me.folderOptionsPanel.Controls.Add(Me.folderFilterLabel)
            Me.folderOptionsPanel.Controls.Add(Me.folderFilterTextBox)
            Me.folderOptionsPanel.Name = "folderOptionsPanel"
            Me.folderOptionsPanel.Size = New System.Drawing.Size(500, 29)
            Me.folderOptionsPanel.TabIndex = 3
            '
            'folderSortLabel
            '
            Me.folderSortLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.folderSortLabel.AutoSize = True
            Me.folderSortLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.folderSortLabel.Name = "folderSortLabel"
            Me.folderSortLabel.Size = New System.Drawing.Size(120, 15)
            Me.folderSortLabel.TabIndex = 0
            Me.folderSortLabel.Text = "Ordina:"
            '
            'folderSortComboBox
            '
            Me.folderSortComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.folderSortComboBox.FormattingEnabled = True
            Me.folderSortComboBox.Name = "folderSortComboBox"
            Me.folderSortComboBox.Size = New System.Drawing.Size(200, 23)
            Me.folderSortComboBox.TabIndex = 1
            '
            'folderFilterLabel
            '
            Me.folderFilterLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.folderFilterLabel.AutoSize = True
            Me.folderFilterLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.folderFilterLabel.Name = "folderFilterLabel"
            Me.folderFilterLabel.Size = New System.Drawing.Size(120, 15)
            Me.folderFilterLabel.TabIndex = 2
            Me.folderFilterLabel.Text = "Filtro:"
            '
            'folderFilterTextBox
            '
            Me.folderFilterTextBox.Name = "folderFilterTextBox"
            Me.folderFilterTextBox.Size = New System.Drawing.Size(150, 23)
            Me.folderFilterTextBox.TabIndex = 3
            '
            'folderLimitPanel
            '
            Me.folderLimitPanel.AutoSize = True
            Me.folderLimitPanel.Controls.Add(Me.folderMaxLabel)
            Me.folderLimitPanel.Controls.Add(Me.folderMaxUpDown)
            Me.folderLimitPanel.Controls.Add(Me.folderViewLabel)
            Me.folderLimitPanel.Controls.Add(Me.folderViewComboBox)
            Me.folderLimitPanel.Name = "folderLimitPanel"
            Me.folderLimitPanel.Size = New System.Drawing.Size(500, 29)
            Me.folderLimitPanel.TabIndex = 4
            '
            'folderMaxLabel
            '
            Me.folderMaxLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.folderMaxLabel.AutoSize = True
            Me.folderMaxLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.folderMaxLabel.Name = "folderMaxLabel"
            Me.folderMaxLabel.Size = New System.Drawing.Size(120, 15)
            Me.folderMaxLabel.TabIndex = 0
            Me.folderMaxLabel.Text = "Elementi mostrati:"
            '
            'folderMaxUpDown
            '
            Me.folderMaxUpDown.Increment = New Decimal(New Integer() {10, 0, 0, 0})
            Me.folderMaxUpDown.Maximum = New Decimal(New Integer() {2000, 0, 0, 0})
            Me.folderMaxUpDown.Minimum = New Decimal(New Integer() {10, 0, 0, 0})
            Me.folderMaxUpDown.Name = "folderMaxUpDown"
            Me.folderMaxUpDown.Size = New System.Drawing.Size(70, 23)
            Me.folderMaxUpDown.TabIndex = 1
            Me.folderMaxUpDown.Value = New Decimal(New Integer() {10, 0, 0, 0})
            '
            'folderViewLabel
            '
            Me.folderViewLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.folderViewLabel.AutoSize = True
            Me.folderViewLabel.Margin = New System.Windows.Forms.Padding(18, 6, 6, 0)
            Me.folderViewLabel.Name = "folderViewLabel"
            Me.folderViewLabel.Size = New System.Drawing.Size(90, 15)
            Me.folderViewLabel.TabIndex = 2
            Me.folderViewLabel.Text = "Visualizzazione:"
            '
            'folderViewComboBox
            '
            Me.folderViewComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.folderViewComboBox.FormattingEnabled = True
            Me.folderViewComboBox.Name = "folderViewComboBox"
            Me.folderViewComboBox.Size = New System.Drawing.Size(120, 23)
            Me.folderViewComboBox.TabIndex = 3
            '
            'appearanceHeader
            '
            Me.appearanceHeader.AutoSize = True
            Me.appearanceHeader.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.appearanceHeader.Margin = New System.Windows.Forms.Padding(0, 12, 0, 4)
            Me.appearanceHeader.Name = "appearanceHeader"
            Me.appearanceHeader.Size = New System.Drawing.Size(60, 15)
            Me.appearanceHeader.TabIndex = 5
            Me.appearanceHeader.Text = "Aspetto"
            '
            'colorsGrid
            '
            Me.colorsGrid.AutoSize = True
            Me.colorsGrid.ColumnCount = 2
            Me.colorsGrid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.colorsGrid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.colorsGrid.Controls.Add(Me.backgroundColorLabel, 0, 0)
            Me.colorsGrid.Controls.Add(Me.backgroundColorButton, 1, 0)
            Me.colorsGrid.Controls.Add(Me.titleColorLabel, 0, 1)
            Me.colorsGrid.Controls.Add(Me.titleColorButton, 1, 1)
            Me.colorsGrid.Controls.Add(Me.labelColorLabel, 0, 2)
            Me.colorsGrid.Controls.Add(Me.labelColorButton, 1, 2)
            Me.colorsGrid.Margin = New System.Windows.Forms.Padding(0, 0, 0, 4)
            Me.colorsGrid.Name = "colorsGrid"
            Me.colorsGrid.RowCount = 3
            Me.colorsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.colorsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.colorsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.colorsGrid.Size = New System.Drawing.Size(400, 93)
            Me.colorsGrid.TabIndex = 6
            '
            'backgroundColorLabel
            '
            Me.backgroundColorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.backgroundColorLabel.AutoSize = True
            Me.backgroundColorLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.backgroundColorLabel.Name = "backgroundColorLabel"
            Me.backgroundColorLabel.Size = New System.Drawing.Size(120, 15)
            Me.backgroundColorLabel.TabIndex = 0
            Me.backgroundColorLabel.Text = "Sfondo:"
            '
            'backgroundColorButton
            '
            Me.backgroundColorButton.Name = "backgroundColorButton"
            Me.backgroundColorButton.Size = New System.Drawing.Size(200, 27)
            Me.backgroundColorButton.TabIndex = 1
            Me.backgroundColorButton.Text = "Cambia…"
            Me.backgroundColorButton.UseVisualStyleBackColor = False
            '
            'titleColorLabel
            '
            Me.titleColorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.titleColorLabel.AutoSize = True
            Me.titleColorLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.titleColorLabel.Name = "titleColorLabel"
            Me.titleColorLabel.Size = New System.Drawing.Size(120, 15)
            Me.titleColorLabel.TabIndex = 2
            Me.titleColorLabel.Text = "Testo del titolo:"
            '
            'titleColorButton
            '
            Me.titleColorButton.Name = "titleColorButton"
            Me.titleColorButton.Size = New System.Drawing.Size(200, 27)
            Me.titleColorButton.TabIndex = 3
            Me.titleColorButton.Text = "Testo di esempio"
            Me.titleColorButton.UseVisualStyleBackColor = False
            '
            'labelColorLabel
            '
            Me.labelColorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.labelColorLabel.AutoSize = True
            Me.labelColorLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.labelColorLabel.Name = "labelColorLabel"
            Me.labelColorLabel.Size = New System.Drawing.Size(120, 15)
            Me.labelColorLabel.TabIndex = 4
            Me.labelColorLabel.Text = "Testo delle icone:"
            '
            'labelColorButton
            '
            Me.labelColorButton.Name = "labelColorButton"
            Me.labelColorButton.Size = New System.Drawing.Size(200, 27)
            Me.labelColorButton.TabIndex = 5
            Me.labelColorButton.Text = "Testo di esempio"
            Me.labelColorButton.UseVisualStyleBackColor = False
            '
            'resetColorsPanel
            '
            Me.resetColorsPanel.AutoSize = True
            Me.resetColorsPanel.Controls.Add(Me.resetColorsButton)
            Me.resetColorsPanel.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            Me.resetColorsPanel.Name = "resetColorsPanel"
            Me.resetColorsPanel.Size = New System.Drawing.Size(500, 29)
            Me.resetColorsPanel.TabIndex = 7
            '
            'resetColorsButton
            '
            Me.resetColorsButton.AutoSize = True
            Me.resetColorsButton.Name = "resetColorsButton"
            Me.resetColorsButton.Size = New System.Drawing.Size(110, 25)
            Me.resetColorsButton.TabIndex = 0
            Me.resetColorsButton.Text = "Ripristina colori predefiniti"
            Me.resetColorsButton.UseVisualStyleBackColor = True
            '
            'opacityPanel
            '
            Me.opacityPanel.AutoSize = True
            Me.opacityPanel.Controls.Add(Me.opacityLabel)
            Me.opacityPanel.Controls.Add(Me.opacityUpDown)
            Me.opacityPanel.Controls.Add(Me.opacity15Button)
            Me.opacityPanel.Controls.Add(Me.opacity25Button)
            Me.opacityPanel.Controls.Add(Me.opacity35Button)
            Me.opacityPanel.Controls.Add(Me.opacity50Button)
            Me.opacityPanel.Controls.Add(Me.opacity65Button)
            Me.opacityPanel.Controls.Add(Me.opacity80Button)
            Me.opacityPanel.Controls.Add(Me.opacity100Button)
            Me.opacityPanel.Name = "opacityPanel"
            Me.opacityPanel.Size = New System.Drawing.Size(500, 29)
            Me.opacityPanel.TabIndex = 8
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
            'opacity15Button
            '
            Me.opacity15Button.Margin = New System.Windows.Forms.Padding(1, 3, 1, 3)
            Me.opacity15Button.Name = "opacity15Button"
            Me.opacity15Button.Size = New System.Drawing.Size(36, 25)
            Me.opacity15Button.TabIndex = 2
            Me.opacity15Button.Text = "15"
            Me.opacity15Button.UseVisualStyleBackColor = True
            '
            'opacity25Button
            '
            Me.opacity25Button.Margin = New System.Windows.Forms.Padding(1, 3, 1, 3)
            Me.opacity25Button.Name = "opacity25Button"
            Me.opacity25Button.Size = New System.Drawing.Size(36, 25)
            Me.opacity25Button.TabIndex = 3
            Me.opacity25Button.Text = "25"
            Me.opacity25Button.UseVisualStyleBackColor = True
            '
            'opacity35Button
            '
            Me.opacity35Button.Margin = New System.Windows.Forms.Padding(1, 3, 1, 3)
            Me.opacity35Button.Name = "opacity35Button"
            Me.opacity35Button.Size = New System.Drawing.Size(36, 25)
            Me.opacity35Button.TabIndex = 4
            Me.opacity35Button.Text = "35"
            Me.opacity35Button.UseVisualStyleBackColor = True
            '
            'opacity50Button
            '
            Me.opacity50Button.Margin = New System.Windows.Forms.Padding(1, 3, 1, 3)
            Me.opacity50Button.Name = "opacity50Button"
            Me.opacity50Button.Size = New System.Drawing.Size(36, 25)
            Me.opacity50Button.TabIndex = 5
            Me.opacity50Button.Text = "50"
            Me.opacity50Button.UseVisualStyleBackColor = True
            '
            'opacity65Button
            '
            Me.opacity65Button.Margin = New System.Windows.Forms.Padding(1, 3, 1, 3)
            Me.opacity65Button.Name = "opacity65Button"
            Me.opacity65Button.Size = New System.Drawing.Size(36, 25)
            Me.opacity65Button.TabIndex = 6
            Me.opacity65Button.Text = "65"
            Me.opacity65Button.UseVisualStyleBackColor = True
            '
            'opacity80Button
            '
            Me.opacity80Button.Margin = New System.Windows.Forms.Padding(1, 3, 1, 3)
            Me.opacity80Button.Name = "opacity80Button"
            Me.opacity80Button.Size = New System.Drawing.Size(36, 25)
            Me.opacity80Button.TabIndex = 7
            Me.opacity80Button.Text = "80"
            Me.opacity80Button.UseVisualStyleBackColor = True
            '
            'opacity100Button
            '
            Me.opacity100Button.Margin = New System.Windows.Forms.Padding(1, 3, 1, 3)
            Me.opacity100Button.Name = "opacity100Button"
            Me.opacity100Button.Size = New System.Drawing.Size(36, 25)
            Me.opacity100Button.TabIndex = 8
            Me.opacity100Button.Text = "100"
            Me.opacity100Button.UseVisualStyleBackColor = True
            '
            'fontsGrid
            '
            Me.fontsGrid.AutoSize = True
            Me.fontsGrid.ColumnCount = 2
            Me.fontsGrid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.fontsGrid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.fontsGrid.Controls.Add(Me.titleFontLabel, 0, 0)
            Me.fontsGrid.Controls.Add(Me.titleFontButton, 1, 0)
            Me.fontsGrid.Controls.Add(Me.labelFontLabel, 0, 1)
            Me.fontsGrid.Controls.Add(Me.labelFontButton, 1, 1)
            Me.fontsGrid.Margin = New System.Windows.Forms.Padding(0, 0, 0, 4)
            Me.fontsGrid.Name = "fontsGrid"
            Me.fontsGrid.RowCount = 2
            Me.fontsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fontsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fontsGrid.Size = New System.Drawing.Size(480, 62)
            Me.fontsGrid.TabIndex = 9
            '
            'titleFontLabel
            '
            Me.titleFontLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.titleFontLabel.AutoSize = True
            Me.titleFontLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.titleFontLabel.Name = "titleFontLabel"
            Me.titleFontLabel.Size = New System.Drawing.Size(120, 15)
            Me.titleFontLabel.TabIndex = 0
            Me.titleFontLabel.Text = "Carattere del titolo:"
            '
            'titleFontButton
            '
            Me.titleFontButton.Name = "titleFontButton"
            Me.titleFontButton.Size = New System.Drawing.Size(280, 27)
            Me.titleFontButton.TabIndex = 1
            Me.titleFontButton.Text = "Segoe UI, 9,5 pt, grassetto"
            Me.titleFontButton.UseVisualStyleBackColor = True
            '
            'labelFontLabel
            '
            Me.labelFontLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.labelFontLabel.AutoSize = True
            Me.labelFontLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.labelFontLabel.Name = "labelFontLabel"
            Me.labelFontLabel.Size = New System.Drawing.Size(120, 15)
            Me.labelFontLabel.TabIndex = 2
            Me.labelFontLabel.Text = "Carattere dei nomi delle icone:"
            '
            'labelFontButton
            '
            Me.labelFontButton.Name = "labelFontButton"
            Me.labelFontButton.Size = New System.Drawing.Size(280, 27)
            Me.labelFontButton.TabIndex = 3
            Me.labelFontButton.Text = "Segoe UI, 9 pt"
            Me.labelFontButton.UseVisualStyleBackColor = True
            '
            'fitWidthCheckBox
            '
            Me.fitWidthCheckBox.AutoSize = True
            Me.fitWidthCheckBox.Name = "fitWidthCheckBox"
            Me.fitWidthCheckBox.Size = New System.Drawing.Size(300, 19)
            Me.fitWidthCheckBox.TabIndex = 10
            Me.fitWidthCheckBox.Text = "Larghezza adattata alle icone (nessuno spazio a destra dell'ultima icona)"
            Me.fitWidthCheckBox.UseVisualStyleBackColor = True
            '
            'fitHeightCheckBox
            '
            Me.fitHeightCheckBox.AutoSize = True
            Me.fitHeightCheckBox.Name = "fitHeightCheckBox"
            Me.fitHeightCheckBox.Size = New System.Drawing.Size(300, 19)
            Me.fitHeightCheckBox.TabIndex = 11
            Me.fitHeightCheckBox.Text = "Altezza adattata alle icone (nessuno spazio sotto l'ultima riga)"
            Me.fitHeightCheckBox.UseVisualStyleBackColor = True
            '
            'resetAppearancePanel
            '
            Me.resetAppearancePanel.AutoSize = True
            Me.resetAppearancePanel.Controls.Add(Me.resetAppearanceButton)
            Me.resetAppearancePanel.Margin = New System.Windows.Forms.Padding(0, 6, 0, 0)
            Me.resetAppearancePanel.Name = "resetAppearancePanel"
            Me.resetAppearancePanel.Size = New System.Drawing.Size(500, 29)
            Me.resetAppearancePanel.TabIndex = 11
            '
            'resetAppearanceButton
            '
            Me.resetAppearanceButton.AutoSize = True
            Me.resetAppearanceButton.Name = "resetAppearanceButton"
            Me.resetAppearanceButton.Size = New System.Drawing.Size(110, 25)
            Me.resetAppearanceButton.TabIndex = 0
            Me.resetAppearanceButton.Text = "Ripristina valori predefiniti"
            Me.resetAppearanceButton.UseVisualStyleBackColor = True
            '
            'behaviorHeader
            '
            Me.behaviorHeader.AutoSize = True
            Me.behaviorHeader.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.behaviorHeader.Margin = New System.Windows.Forms.Padding(0, 12, 0, 4)
            Me.behaviorHeader.Name = "behaviorHeader"
            Me.behaviorHeader.Size = New System.Drawing.Size(60, 15)
            Me.behaviorHeader.TabIndex = 12
            Me.behaviorHeader.Text = "Comportamento"
            '
            'alwaysVisibleCheckBox
            '
            Me.alwaysVisibleCheckBox.AutoSize = True
            Me.alwaysVisibleCheckBox.Name = "alwaysVisibleCheckBox"
            Me.alwaysVisibleCheckBox.Size = New System.Drawing.Size(300, 19)
            Me.alwaysVisibleCheckBox.TabIndex = 13
            Me.alwaysVisibleCheckBox.Text = "Resta visibile con ""Nascondi"""
            Me.alwaysVisibleCheckBox.UseVisualStyleBackColor = True
            '
            'receivesNewFilesCheckBox
            '
            Me.receivesNewFilesCheckBox.AutoSize = True
            Me.receivesNewFilesCheckBox.Name = "receivesNewFilesCheckBox"
            Me.receivesNewFilesCheckBox.Size = New System.Drawing.Size(300, 19)
            Me.receivesNewFilesCheckBox.TabIndex = 14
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
            Me.locksHeader.TabIndex = 15
            Me.locksHeader.Text = "Blocchi"
            '
            'frozenCheckBox
            '
            Me.frozenCheckBox.AutoSize = True
            Me.frozenCheckBox.Name = "frozenCheckBox"
            Me.frozenCheckBox.Size = New System.Drawing.Size(300, 19)
            Me.frozenCheckBox.TabIndex = 16
            Me.frozenCheckBox.Text = "Congela il contenuto"
            Me.frozenCheckBox.UseVisualStyleBackColor = True
            '
            'lockPositionCheckBox
            '
            Me.lockPositionCheckBox.AutoSize = True
            Me.lockPositionCheckBox.Name = "lockPositionCheckBox"
            Me.lockPositionCheckBox.Size = New System.Drawing.Size(300, 19)
            Me.lockPositionCheckBox.TabIndex = 17
            Me.lockPositionCheckBox.Text = "Blocca posizione"
            Me.lockPositionCheckBox.UseVisualStyleBackColor = True
            '
            'lockSizeCheckBox
            '
            Me.lockSizeCheckBox.AutoSize = True
            Me.lockSizeCheckBox.Name = "lockSizeCheckBox"
            Me.lockSizeCheckBox.Size = New System.Drawing.Size(300, 19)
            Me.lockSizeCheckBox.TabIndex = 18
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
            Me.buttonsPanel.TabIndex = 19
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
            Me.ClientSize = New System.Drawing.Size(604, 585)
            Me.Controls.Add(Me.mainPanel)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "FenceSettingsForm"
            Me.Padding = New System.Windows.Forms.Padding(12)
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Configura contenitore"
            Me.TopMost = True
            CType(Me.folderMaxUpDown, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.opacityUpDown, System.ComponentModel.ISupportInitialize).EndInit()
            Me.mainPanel.ResumeLayout(False)
            Me.mainPanel.PerformLayout()
            Me.titlePanel.ResumeLayout(False)
            Me.titlePanel.PerformLayout()
            Me.folderPanel.ResumeLayout(False)
            Me.folderPanel.PerformLayout()
            Me.folderOptionsPanel.ResumeLayout(False)
            Me.folderOptionsPanel.PerformLayout()
            Me.folderLimitPanel.ResumeLayout(False)
            Me.folderLimitPanel.PerformLayout()
            Me.colorsGrid.ResumeLayout(False)
            Me.colorsGrid.PerformLayout()
            Me.resetColorsPanel.ResumeLayout(False)
            Me.resetColorsPanel.PerformLayout()
            Me.opacityPanel.ResumeLayout(False)
            Me.opacityPanel.PerformLayout()
            Me.fontsGrid.ResumeLayout(False)
            Me.fontsGrid.PerformLayout()
            Me.resetAppearancePanel.ResumeLayout(False)
            Me.resetAppearancePanel.PerformLayout()
            Me.buttonsPanel.ResumeLayout(False)
            Me.buttonsPanel.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents mainPanel As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents titlePanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents titleLabel As System.Windows.Forms.Label
        Friend WithEvents titleTextBox As System.Windows.Forms.TextBox
        Friend WithEvents folderHeader As System.Windows.Forms.Label
        Friend WithEvents folderPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents folderLabel As System.Windows.Forms.Label
        Friend WithEvents folderTextBox As System.Windows.Forms.TextBox
        Friend WithEvents folderBrowseButton As System.Windows.Forms.Button
        Friend WithEvents folderOptionsPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents folderSortLabel As System.Windows.Forms.Label
        Friend WithEvents folderSortComboBox As System.Windows.Forms.ComboBox
        Friend WithEvents folderFilterLabel As System.Windows.Forms.Label
        Friend WithEvents folderFilterTextBox As System.Windows.Forms.TextBox
        Friend WithEvents folderLimitPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents folderMaxLabel As System.Windows.Forms.Label
        Friend WithEvents folderMaxUpDown As System.Windows.Forms.NumericUpDown
        Friend WithEvents folderViewLabel As System.Windows.Forms.Label
        Friend WithEvents folderViewComboBox As System.Windows.Forms.ComboBox
        Friend WithEvents appearanceHeader As System.Windows.Forms.Label
        Friend WithEvents colorsGrid As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents backgroundColorLabel As System.Windows.Forms.Label
        Friend WithEvents backgroundColorButton As System.Windows.Forms.Button
        Friend WithEvents titleColorLabel As System.Windows.Forms.Label
        Friend WithEvents titleColorButton As System.Windows.Forms.Button
        Friend WithEvents labelColorLabel As System.Windows.Forms.Label
        Friend WithEvents labelColorButton As System.Windows.Forms.Button
        Friend WithEvents resetColorsPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents resetColorsButton As System.Windows.Forms.Button
        Friend WithEvents opacityPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents opacityLabel As System.Windows.Forms.Label
        Friend WithEvents opacityUpDown As System.Windows.Forms.NumericUpDown
        Friend WithEvents opacity15Button As System.Windows.Forms.Button
        Friend WithEvents opacity25Button As System.Windows.Forms.Button
        Friend WithEvents opacity35Button As System.Windows.Forms.Button
        Friend WithEvents opacity50Button As System.Windows.Forms.Button
        Friend WithEvents opacity65Button As System.Windows.Forms.Button
        Friend WithEvents opacity80Button As System.Windows.Forms.Button
        Friend WithEvents opacity100Button As System.Windows.Forms.Button
        Friend WithEvents fontsGrid As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents titleFontLabel As System.Windows.Forms.Label
        Friend WithEvents titleFontButton As System.Windows.Forms.Button
        Friend WithEvents labelFontLabel As System.Windows.Forms.Label
        Friend WithEvents labelFontButton As System.Windows.Forms.Button
        Friend WithEvents fitWidthCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents fitHeightCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents resetAppearancePanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents resetAppearanceButton As System.Windows.Forms.Button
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
