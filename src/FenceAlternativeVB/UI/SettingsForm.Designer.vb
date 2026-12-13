Namespace UI

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class SettingsForm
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
            Me.tabs = New System.Windows.Forms.TabControl()
            Me.tabGeneral = New System.Windows.Forms.TabPage()
            Me.generalPanel = New System.Windows.Forms.TableLayoutPanel()
            Me.languagePanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.languageLabel = New System.Windows.Forms.Label()
            Me.languageComboBox = New System.Windows.Forms.ComboBox()
            Me.autostartCheckBox = New System.Windows.Forms.CheckBox()
            Me.trayVisibleCheckBox = New System.Windows.Forms.CheckBox()
            Me.desktopMenuCheckBox = New System.Windows.Forms.CheckBox()
            Me.doubleClickCheckBox = New System.Windows.Forms.CheckBox()
            Me.drawFenceCheckBox = New System.Windows.Forms.CheckBox()
            Me.restoreLooseCheckBox = New System.Windows.Forms.CheckBox()
            Me.tabFences = New System.Windows.Forms.TabPage()
            Me.fencesPanel = New System.Windows.Forms.TableLayoutPanel()
            Me.newFilesPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.newFilesLabel = New System.Windows.Forms.Label()
            Me.newFilesComboBox = New System.Windows.Forms.ComboBox()
            Me.gridPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.gridLabel = New System.Windows.Forms.Label()
            Me.gridUpDown = New System.Windows.Forms.NumericUpDown()
            Me.gridSnapSizeCheckBox = New System.Windows.Forms.CheckBox()
            Me.newFencesHeader = New System.Windows.Forms.Label()
            Me.colorsGrid = New System.Windows.Forms.TableLayoutPanel()
            Me.defaultColorLabel = New System.Windows.Forms.Label()
            Me.defaultColorButton = New System.Windows.Forms.Button()
            Me.titleColorLabel = New System.Windows.Forms.Label()
            Me.titleColorButton = New System.Windows.Forms.Button()
            Me.labelColorLabel = New System.Windows.Forms.Label()
            Me.labelColorButton = New System.Windows.Forms.Button()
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
            Me.catalogButton = New System.Windows.Forms.Button()
            Me.catalogHeader = New System.Windows.Forms.Label()
            Me.catalogSourcePanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.catalogSourceLabel = New System.Windows.Forms.Label()
            Me.catalogSourceTextBox = New System.Windows.Forms.TextBox()
            Me.catalogUpdatePanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.catalogStartupCheckBox = New System.Windows.Forms.CheckBox()
            Me.catalogIntervalLabel = New System.Windows.Forms.Label()
            Me.catalogIntervalComboBox = New System.Windows.Forms.ComboBox()
            Me.catalogStatusPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.catalogUpdateButton = New System.Windows.Forms.Button()
            Me.catalogStatusLabel = New System.Windows.Forms.Label()
            Me.catalogHttpLabel = New System.Windows.Forms.Label()
            Me.folderMaxPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.folderMaxLabel = New System.Windows.Forms.Label()
            Me.folderMaxUpDown = New System.Windows.Forms.NumericUpDown()
            Me.tabSnapshots = New System.Windows.Forms.TabPage()
            Me.snapshotsPanel = New System.Windows.Forms.TableLayoutPanel()
            Me.autoDelayPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.autoDelayLabel = New System.Windows.Forms.Label()
            Me.autoDelayUpDown = New System.Windows.Forms.NumericUpDown()
            Me.autoKeepPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.autoKeepLabel = New System.Windows.Forms.Label()
            Me.autoKeepUpDown = New System.Windows.Forms.NumericUpDown()
            Me.tabAdvanced = New System.Windows.Forms.TabPage()
            Me.advancedPanel = New System.Windows.Forms.TableLayoutPanel()
            Me.showHiddenPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.showHiddenLabel = New System.Windows.Forms.Label()
            Me.showHiddenComboBox = New System.Windows.Forms.ComboBox()
            Me.restoreShowHiddenCheckBox = New System.Windows.Forms.CheckBox()
            Me.portableCheckBox = New System.Windows.Forms.CheckBox()
            Me.dataPathLabel = New System.Windows.Forms.Label()
            Me.buttonsPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.buttonCancel = New System.Windows.Forms.Button()
            Me.buttonOk = New System.Windows.Forms.Button()
            Me.tabs.SuspendLayout()
            Me.tabGeneral.SuspendLayout()
            Me.generalPanel.SuspendLayout()
            Me.languagePanel.SuspendLayout()
            Me.tabFences.SuspendLayout()
            Me.fencesPanel.SuspendLayout()
            Me.newFilesPanel.SuspendLayout()
            Me.gridPanel.SuspendLayout()
            Me.colorsGrid.SuspendLayout()
            Me.opacityPanel.SuspendLayout()
            Me.fontsGrid.SuspendLayout()
            Me.folderMaxPanel.SuspendLayout()
            Me.tabSnapshots.SuspendLayout()
            Me.snapshotsPanel.SuspendLayout()
            Me.autoDelayPanel.SuspendLayout()
            Me.autoKeepPanel.SuspendLayout()
            Me.tabAdvanced.SuspendLayout()
            Me.advancedPanel.SuspendLayout()
            Me.showHiddenPanel.SuspendLayout()
            Me.buttonsPanel.SuspendLayout()
            CType(Me.gridUpDown, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.opacityUpDown, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.folderMaxUpDown, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.autoDelayUpDown, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.autoKeepUpDown, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'tabs
            '
            Me.tabs.Controls.Add(Me.tabGeneral)
            Me.tabs.Controls.Add(Me.tabFences)
            Me.tabs.Controls.Add(Me.tabSnapshots)
            Me.tabs.Controls.Add(Me.tabAdvanced)
            Me.tabs.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabs.Location = New System.Drawing.Point(12, 12)
            Me.tabs.Name = "tabs"
            Me.tabs.SelectedIndex = 0
            Me.tabs.Size = New System.Drawing.Size(600, 430)
            Me.tabs.TabIndex = 0
            '
            'tabGeneral
            '
            Me.tabGeneral.AutoScroll = True
            Me.tabGeneral.Controls.Add(Me.generalPanel)
            Me.tabGeneral.Location = New System.Drawing.Point(4, 24)
            Me.tabGeneral.Name = "tabGeneral"
            Me.tabGeneral.Padding = New System.Windows.Forms.Padding(10)
            Me.tabGeneral.Size = New System.Drawing.Size(552, 372)
            Me.tabGeneral.TabIndex = 0
            Me.tabGeneral.Text = "Generale"
            Me.tabGeneral.UseVisualStyleBackColor = True
            '
            'generalPanel
            '
            Me.generalPanel.AutoSize = True
            Me.generalPanel.ColumnCount = 1
            Me.generalPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.generalPanel.Controls.Add(Me.languagePanel, 0, 0)
            Me.generalPanel.Controls.Add(Me.autostartCheckBox, 0, 1)
            Me.generalPanel.Controls.Add(Me.trayVisibleCheckBox, 0, 2)
            Me.generalPanel.Controls.Add(Me.desktopMenuCheckBox, 0, 3)
            Me.generalPanel.Controls.Add(Me.doubleClickCheckBox, 0, 4)
            Me.generalPanel.Controls.Add(Me.drawFenceCheckBox, 0, 5)
            Me.generalPanel.Controls.Add(Me.restoreLooseCheckBox, 0, 6)
            Me.generalPanel.Dock = System.Windows.Forms.DockStyle.Top
            Me.generalPanel.Location = New System.Drawing.Point(10, 10)
            Me.generalPanel.Name = "generalPanel"
            Me.generalPanel.RowCount = 7
            Me.generalPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.generalPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.generalPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.generalPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.generalPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.generalPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.generalPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.generalPanel.Size = New System.Drawing.Size(532, 200)
            Me.generalPanel.TabIndex = 0
            '
            'languagePanel
            '
            Me.languagePanel.AutoSize = True
            Me.languagePanel.Controls.Add(Me.languageLabel)
            Me.languagePanel.Controls.Add(Me.languageComboBox)
            Me.languagePanel.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.languagePanel.Name = "languagePanel"
            Me.languagePanel.Size = New System.Drawing.Size(400, 29)
            Me.languagePanel.TabIndex = 0
            '
            'languageLabel
            '
            Me.languageLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.languageLabel.AutoSize = True
            Me.languageLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.languageLabel.Name = "languageLabel"
            Me.languageLabel.Size = New System.Drawing.Size(120, 15)
            Me.languageLabel.TabIndex = 0
            Me.languageLabel.Text = "Lingua:"
            '
            'languageComboBox
            '
            Me.languageComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.languageComboBox.FormattingEnabled = True
            Me.languageComboBox.Name = "languageComboBox"
            Me.languageComboBox.Size = New System.Drawing.Size(260, 23)
            Me.languageComboBox.TabIndex = 1
            '
            'autostartCheckBox
            '
            Me.autostartCheckBox.AutoSize = True
            Me.autostartCheckBox.Location = New System.Drawing.Point(3, 33)
            Me.autostartCheckBox.Name = "autostartCheckBox"
            Me.autostartCheckBox.Size = New System.Drawing.Size(400, 19)
            Me.autostartCheckBox.TabIndex = 1
            Me.autostartCheckBox.Text = "Avvia con Windows"
            Me.autostartCheckBox.UseVisualStyleBackColor = True
            '
            'trayVisibleCheckBox
            '
            Me.trayVisibleCheckBox.AutoSize = True
            Me.trayVisibleCheckBox.Location = New System.Drawing.Point(3, 63)
            Me.trayVisibleCheckBox.Name = "trayVisibleCheckBox"
            Me.trayVisibleCheckBox.Size = New System.Drawing.Size(400, 19)
            Me.trayVisibleCheckBox.TabIndex = 2
            Me.trayVisibleCheckBox.Text = "Icona sempre visibile accanto all'orologio"
            Me.trayVisibleCheckBox.UseVisualStyleBackColor = True
            '
            'desktopMenuCheckBox
            '
            Me.desktopMenuCheckBox.AutoSize = True
            Me.desktopMenuCheckBox.Location = New System.Drawing.Point(3, 93)
            Me.desktopMenuCheckBox.Name = "desktopMenuCheckBox"
            Me.desktopMenuCheckBox.Size = New System.Drawing.Size(400, 19)
            Me.desktopMenuCheckBox.TabIndex = 3
            Me.desktopMenuCheckBox.Text = "Voce ""Fence Alternative VB"" nel menu del clic destro sul desktop"
            Me.desktopMenuCheckBox.UseVisualStyleBackColor = True
            '
            'doubleClickCheckBox
            '
            Me.doubleClickCheckBox.AutoSize = True
            Me.doubleClickCheckBox.Location = New System.Drawing.Point(3, 123)
            Me.doubleClickCheckBox.Name = "doubleClickCheckBox"
            Me.doubleClickCheckBox.Size = New System.Drawing.Size(400, 19)
            Me.doubleClickCheckBox.TabIndex = 4
            Me.doubleClickCheckBox.Text = "Doppio clic su un punto vuoto del desktop: nascondi/mostra icone e contenitori"
            Me.doubleClickCheckBox.UseVisualStyleBackColor = True
            '
            'drawFenceCheckBox
            '
            Me.drawFenceCheckBox.AutoSize = True
            Me.drawFenceCheckBox.Location = New System.Drawing.Point(3, 153)
            Me.drawFenceCheckBox.Name = "drawFenceCheckBox"
            Me.drawFenceCheckBox.Size = New System.Drawing.Size(400, 19)
            Me.drawFenceCheckBox.TabIndex = 5
            Me.drawFenceCheckBox.Text = "Crea un contenitore disegnando un rettangolo col tasto destro sul desktop"
            Me.drawFenceCheckBox.UseVisualStyleBackColor = True
            '
            'restoreLooseCheckBox
            '
            Me.restoreLooseCheckBox.AutoSize = True
            Me.restoreLooseCheckBox.Location = New System.Drawing.Point(3, 183)
            Me.restoreLooseCheckBox.Name = "restoreLooseCheckBox"
            Me.restoreLooseCheckBox.Size = New System.Drawing.Size(400, 19)
            Me.restoreLooseCheckBox.TabIndex = 6
            Me.restoreLooseCheckBox.Text = "All'avvio rimetti al loro posto anche le icone fuori dai contenitori"
            Me.restoreLooseCheckBox.UseVisualStyleBackColor = True
            '
            'tabFences
            '
            Me.tabFences.AutoScroll = True
            Me.tabFences.Controls.Add(Me.fencesPanel)
            Me.tabFences.Location = New System.Drawing.Point(4, 24)
            Me.tabFences.Name = "tabFences"
            Me.tabFences.Padding = New System.Windows.Forms.Padding(10)
            Me.tabFences.Size = New System.Drawing.Size(552, 372)
            Me.tabFences.TabIndex = 1
            Me.tabFences.Text = "Contenitori"
            Me.tabFences.UseVisualStyleBackColor = True
            '
            'fencesPanel
            '
            Me.fencesPanel.AutoSize = True
            Me.fencesPanel.ColumnCount = 1
            Me.fencesPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.fencesPanel.Controls.Add(Me.newFilesPanel, 0, 0)
            Me.fencesPanel.Controls.Add(Me.gridPanel, 0, 1)
            Me.fencesPanel.Controls.Add(Me.gridSnapSizeCheckBox, 0, 2)
            Me.fencesPanel.Controls.Add(Me.newFencesHeader, 0, 3)
            Me.fencesPanel.Controls.Add(Me.colorsGrid, 0, 4)
            Me.fencesPanel.Controls.Add(Me.opacityPanel, 0, 5)
            Me.fencesPanel.Controls.Add(Me.fontsGrid, 0, 6)
            Me.fencesPanel.Controls.Add(Me.fitWidthCheckBox, 0, 7)
            Me.fencesPanel.Controls.Add(Me.folderMaxPanel, 0, 8)
            Me.fencesPanel.Controls.Add(Me.catalogHeader, 0, 9)
            Me.fencesPanel.Controls.Add(Me.catalogButton, 0, 10)
            Me.fencesPanel.Controls.Add(Me.catalogSourcePanel, 0, 11)
            Me.fencesPanel.Controls.Add(Me.catalogHttpLabel, 0, 12)
            Me.fencesPanel.Controls.Add(Me.catalogUpdatePanel, 0, 13)
            Me.fencesPanel.Controls.Add(Me.catalogStatusPanel, 0, 14)
            Me.fencesPanel.Dock = System.Windows.Forms.DockStyle.Top
            Me.fencesPanel.Location = New System.Drawing.Point(10, 10)
            Me.fencesPanel.Name = "fencesPanel"
            Me.fencesPanel.RowCount = 15
            Me.fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fencesPanel.Size = New System.Drawing.Size(532, 200)
            Me.fencesPanel.TabIndex = 0
            '
            'newFilesPanel
            '
            Me.newFilesPanel.AutoSize = True
            Me.newFilesPanel.Controls.Add(Me.newFilesLabel)
            Me.newFilesPanel.Controls.Add(Me.newFilesComboBox)
            Me.newFilesPanel.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.newFilesPanel.Name = "newFilesPanel"
            Me.newFilesPanel.Size = New System.Drawing.Size(400, 29)
            Me.newFilesPanel.TabIndex = 0
            '
            'newFilesLabel
            '
            Me.newFilesLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.newFilesLabel.AutoSize = True
            Me.newFilesLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.newFilesLabel.Name = "newFilesLabel"
            Me.newFilesLabel.Size = New System.Drawing.Size(120, 15)
            Me.newFilesLabel.TabIndex = 0
            Me.newFilesLabel.Text = "Nuovi file del desktop nel contenitore:"
            '
            'newFilesComboBox
            '
            Me.newFilesComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.newFilesComboBox.FormattingEnabled = True
            Me.newFilesComboBox.Name = "newFilesComboBox"
            Me.newFilesComboBox.Size = New System.Drawing.Size(260, 23)
            Me.newFilesComboBox.TabIndex = 1
            '
            'gridPanel
            '
            Me.gridPanel.AutoSize = True
            Me.gridPanel.Controls.Add(Me.gridLabel)
            Me.gridPanel.Controls.Add(Me.gridUpDown)
            Me.gridPanel.Name = "gridPanel"
            Me.gridPanel.Size = New System.Drawing.Size(400, 29)
            Me.gridPanel.TabIndex = 1
            '
            'gridLabel
            '
            Me.gridLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.gridLabel.AutoSize = True
            Me.gridLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.gridLabel.Name = "gridLabel"
            Me.gridLabel.Size = New System.Drawing.Size(120, 15)
            Me.gridLabel.TabIndex = 0
            Me.gridLabel.Text = "Griglia dei contenitori (pixel, 0 = disattivata):"
            '
            'gridUpDown
            '
            Me.gridUpDown.Increment = New Decimal(New Integer() {5, 0, 0, 0})
            Me.gridUpDown.Maximum = New Decimal(New Integer() {200, 0, 0, 0})
            Me.gridUpDown.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
            Me.gridUpDown.Name = "gridUpDown"
            Me.gridUpDown.Size = New System.Drawing.Size(70, 23)
            Me.gridUpDown.TabIndex = 1
            Me.gridUpDown.Value = New Decimal(New Integer() {0, 0, 0, 0})
            '
            'gridSnapSizeCheckBox
            '
            Me.gridSnapSizeCheckBox.AutoSize = True
            Me.gridSnapSizeCheckBox.Location = New System.Drawing.Point(3, 63)
            Me.gridSnapSizeCheckBox.Name = "gridSnapSizeCheckBox"
            Me.gridSnapSizeCheckBox.Size = New System.Drawing.Size(400, 19)
            Me.gridSnapSizeCheckBox.TabIndex = 2
            Me.gridSnapSizeCheckBox.Text = "Anche la dimensione dei contenitori a multipli della griglia"
            Me.gridSnapSizeCheckBox.UseVisualStyleBackColor = True
            '
            'newFencesHeader
            '
            Me.newFencesHeader.AutoSize = True
            Me.newFencesHeader.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.newFencesHeader.Margin = New System.Windows.Forms.Padding(0, 12, 0, 4)
            Me.newFencesHeader.Name = "newFencesHeader"
            Me.newFencesHeader.Size = New System.Drawing.Size(200, 15)
            Me.newFencesHeader.TabIndex = 3
            Me.newFencesHeader.Text = "Valori predefiniti dei nuovi contenitori"
            '
            'colorsGrid
            '
            Me.colorsGrid.AutoSize = True
            Me.colorsGrid.ColumnCount = 2
            Me.colorsGrid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.colorsGrid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.colorsGrid.Controls.Add(Me.defaultColorLabel, 0, 0)
            Me.colorsGrid.Controls.Add(Me.defaultColorButton, 1, 0)
            Me.colorsGrid.Controls.Add(Me.titleColorLabel, 0, 1)
            Me.colorsGrid.Controls.Add(Me.titleColorButton, 1, 1)
            Me.colorsGrid.Controls.Add(Me.labelColorLabel, 0, 2)
            Me.colorsGrid.Controls.Add(Me.labelColorButton, 1, 2)
            Me.colorsGrid.Name = "colorsGrid"
            Me.colorsGrid.RowCount = 3
            Me.colorsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.colorsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.colorsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.colorsGrid.Size = New System.Drawing.Size(400, 93)
            Me.colorsGrid.TabIndex = 4
            '
            'defaultColorLabel
            '
            Me.defaultColorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.defaultColorLabel.AutoSize = True
            Me.defaultColorLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.defaultColorLabel.Name = "defaultColorLabel"
            Me.defaultColorLabel.Size = New System.Drawing.Size(100, 15)
            Me.defaultColorLabel.TabIndex = 0
            Me.defaultColorLabel.Text = "Sfondo:"
            '
            'defaultColorButton
            '
            Me.defaultColorButton.Name = "defaultColorButton"
            Me.defaultColorButton.Size = New System.Drawing.Size(200, 27)
            Me.defaultColorButton.TabIndex = 1
            Me.defaultColorButton.Text = "Cambia…"
            Me.defaultColorButton.UseVisualStyleBackColor = False
            '
            'titleColorLabel
            '
            Me.titleColorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.titleColorLabel.AutoSize = True
            Me.titleColorLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.titleColorLabel.Name = "titleColorLabel"
            Me.titleColorLabel.Size = New System.Drawing.Size(100, 15)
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
            Me.labelColorLabel.Size = New System.Drawing.Size(100, 15)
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
            Me.opacityPanel.Size = New System.Drawing.Size(400, 29)
            Me.opacityPanel.TabIndex = 5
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
            Me.fontsGrid.Name = "fontsGrid"
            Me.fontsGrid.RowCount = 2
            Me.fontsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fontsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.fontsGrid.Size = New System.Drawing.Size(480, 62)
            Me.fontsGrid.TabIndex = 6
            '
            'titleFontLabel
            '
            Me.titleFontLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.titleFontLabel.AutoSize = True
            Me.titleFontLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.titleFontLabel.Name = "titleFontLabel"
            Me.titleFontLabel.Size = New System.Drawing.Size(100, 15)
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
            Me.labelFontLabel.Size = New System.Drawing.Size(100, 15)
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
            Me.fitWidthCheckBox.Location = New System.Drawing.Point(3, 213)
            Me.fitWidthCheckBox.Name = "fitWidthCheckBox"
            Me.fitWidthCheckBox.Size = New System.Drawing.Size(400, 19)
            Me.fitWidthCheckBox.TabIndex = 7
            Me.fitWidthCheckBox.Text = "Larghezza adattata alle icone (nessuno spazio a destra dell'ultima icona)"
            Me.fitWidthCheckBox.UseVisualStyleBackColor = True
            '
            'catalogButton
            '
            Me.catalogButton.AutoSize = True
            Me.catalogButton.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
            Me.catalogButton.Name = "catalogButton"
            Me.catalogButton.Size = New System.Drawing.Size(160, 28)
            Me.catalogButton.TabIndex = 9
            Me.catalogButton.Text = "Elenco collegamenti…"
            Me.catalogButton.UseVisualStyleBackColor = True
            '
            'catalogHeader
            '
            Me.catalogHeader.AutoSize = True
            Me.catalogHeader.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.catalogHeader.Margin = New System.Windows.Forms.Padding(0, 12, 0, 4)
            Me.catalogHeader.Name = "catalogHeader"
            Me.catalogHeader.Size = New System.Drawing.Size(200, 15)
            Me.catalogHeader.TabIndex = 10
            Me.catalogHeader.Text = "Elenco collegamenti"
            '
            'catalogSourcePanel
            '
            Me.catalogSourcePanel.AutoSize = True
            Me.catalogSourcePanel.Controls.Add(Me.catalogSourceLabel)
            Me.catalogSourcePanel.Controls.Add(Me.catalogSourceTextBox)
            Me.catalogSourcePanel.Name = "catalogSourcePanel"
            Me.catalogSourcePanel.Size = New System.Drawing.Size(500, 29)
            Me.catalogSourcePanel.TabIndex = 11
            '
            'catalogSourceLabel
            '
            Me.catalogSourceLabel.AutoSize = True
            Me.catalogSourceLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.catalogSourceLabel.Name = "catalogSourceLabel"
            Me.catalogSourceLabel.Size = New System.Drawing.Size(120, 15)
            Me.catalogSourceLabel.TabIndex = 0
            Me.catalogSourceLabel.Text = "Elenco di base da:"
            '
            'catalogSourceTextBox
            '
            Me.catalogSourceTextBox.Name = "catalogSourceTextBox"
            Me.catalogSourceTextBox.Size = New System.Drawing.Size(340, 23)
            Me.catalogSourceTextBox.TabIndex = 1
            '
            'catalogHttpLabel
            '
            Me.catalogHttpLabel.AutoSize = True
            Me.catalogHttpLabel.ForeColor = System.Drawing.Color.DarkOrange
            Me.catalogHttpLabel.Margin = New System.Windows.Forms.Padding(3, 0, 3, 3)
            Me.catalogHttpLabel.Name = "catalogHttpLabel"
            Me.catalogHttpLabel.Size = New System.Drawing.Size(300, 15)
            Me.catalogHttpLabel.TabIndex = 12
            Me.catalogHttpLabel.Text = "http:// non è cifrato: si consiglia https://"
            Me.catalogHttpLabel.Visible = False
            '
            'catalogUpdatePanel
            '
            Me.catalogUpdatePanel.AutoSize = True
            Me.catalogUpdatePanel.Controls.Add(Me.catalogStartupCheckBox)
            Me.catalogUpdatePanel.Controls.Add(Me.catalogIntervalLabel)
            Me.catalogUpdatePanel.Controls.Add(Me.catalogIntervalComboBox)
            Me.catalogUpdatePanel.Name = "catalogUpdatePanel"
            Me.catalogUpdatePanel.Size = New System.Drawing.Size(500, 29)
            Me.catalogUpdatePanel.TabIndex = 13
            '
            'catalogStartupCheckBox
            '
            Me.catalogStartupCheckBox.AutoSize = True
            Me.catalogStartupCheckBox.Margin = New System.Windows.Forms.Padding(3, 5, 12, 3)
            Me.catalogStartupCheckBox.Name = "catalogStartupCheckBox"
            Me.catalogStartupCheckBox.Size = New System.Drawing.Size(130, 19)
            Me.catalogStartupCheckBox.TabIndex = 0
            Me.catalogStartupCheckBox.Text = "Aggiorna all'avvio"
            Me.catalogStartupCheckBox.UseVisualStyleBackColor = True
            '
            'catalogIntervalLabel
            '
            Me.catalogIntervalLabel.AutoSize = True
            Me.catalogIntervalLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.catalogIntervalLabel.Name = "catalogIntervalLabel"
            Me.catalogIntervalLabel.Size = New System.Drawing.Size(80, 15)
            Me.catalogIntervalLabel.TabIndex = 1
            Me.catalogIntervalLabel.Text = "Aggiorna ogni:"
            '
            'catalogIntervalComboBox
            '
            Me.catalogIntervalComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.catalogIntervalComboBox.FormattingEnabled = True
            Me.catalogIntervalComboBox.Name = "catalogIntervalComboBox"
            Me.catalogIntervalComboBox.Size = New System.Drawing.Size(180, 23)
            Me.catalogIntervalComboBox.TabIndex = 2
            '
            'catalogStatusPanel
            '
            Me.catalogStatusPanel.AutoSize = True
            Me.catalogStatusPanel.Controls.Add(Me.catalogUpdateButton)
            Me.catalogStatusPanel.Controls.Add(Me.catalogStatusLabel)
            Me.catalogStatusPanel.Name = "catalogStatusPanel"
            Me.catalogStatusPanel.Size = New System.Drawing.Size(500, 34)
            Me.catalogStatusPanel.TabIndex = 14
            '
            'catalogUpdateButton
            '
            Me.catalogUpdateButton.AutoSize = True
            Me.catalogUpdateButton.Name = "catalogUpdateButton"
            Me.catalogUpdateButton.Size = New System.Drawing.Size(110, 28)
            Me.catalogUpdateButton.TabIndex = 0
            Me.catalogUpdateButton.Text = "Aggiorna ora"
            Me.catalogUpdateButton.UseVisualStyleBackColor = True
            '
            'catalogStatusLabel
            '
            Me.catalogStatusLabel.AutoSize = True
            Me.catalogStatusLabel.ForeColor = System.Drawing.SystemColors.GrayText
            Me.catalogStatusLabel.Margin = New System.Windows.Forms.Padding(6, 9, 3, 0)
            Me.catalogStatusLabel.MaximumSize = New System.Drawing.Size(380, 0)
            Me.catalogStatusLabel.Name = "catalogStatusLabel"
            Me.catalogStatusLabel.Size = New System.Drawing.Size(200, 15)
            Me.catalogStatusLabel.TabIndex = 1
            Me.catalogStatusLabel.Text = "Ultimo aggiornamento: –"
            '
            'folderMaxPanel
            '
            Me.folderMaxPanel.AutoSize = True
            Me.folderMaxPanel.Controls.Add(Me.folderMaxLabel)
            Me.folderMaxPanel.Controls.Add(Me.folderMaxUpDown)
            Me.folderMaxPanel.Name = "folderMaxPanel"
            Me.folderMaxPanel.Size = New System.Drawing.Size(400, 29)
            Me.folderMaxPanel.TabIndex = 8
            '
            'folderMaxLabel
            '
            Me.folderMaxLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.folderMaxLabel.AutoSize = True
            Me.folderMaxLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.folderMaxLabel.Name = "folderMaxLabel"
            Me.folderMaxLabel.Size = New System.Drawing.Size(120, 15)
            Me.folderMaxLabel.TabIndex = 0
            Me.folderMaxLabel.Text = "Elementi mostrati nei contenitori Cartella:"
            '
            'folderMaxUpDown
            '
            Me.folderMaxUpDown.Increment = New Decimal(New Integer() {10, 0, 0, 0})
            Me.folderMaxUpDown.Maximum = New Decimal(New Integer() {2000, 0, 0, 0})
            Me.folderMaxUpDown.Minimum = New Decimal(New Integer() {10, 0, 0, 0})
            Me.folderMaxUpDown.Name = "folderMaxUpDown"
            Me.folderMaxUpDown.Size = New System.Drawing.Size(80, 23)
            Me.folderMaxUpDown.TabIndex = 1
            Me.folderMaxUpDown.Value = New Decimal(New Integer() {10, 0, 0, 0})
            '
            'tabSnapshots
            '
            Me.tabSnapshots.AutoScroll = True
            Me.tabSnapshots.Controls.Add(Me.snapshotsPanel)
            Me.tabSnapshots.Location = New System.Drawing.Point(4, 24)
            Me.tabSnapshots.Name = "tabSnapshots"
            Me.tabSnapshots.Padding = New System.Windows.Forms.Padding(10)
            Me.tabSnapshots.Size = New System.Drawing.Size(552, 372)
            Me.tabSnapshots.TabIndex = 2
            Me.tabSnapshots.Text = "Istantanee"
            Me.tabSnapshots.UseVisualStyleBackColor = True
            '
            'snapshotsPanel
            '
            Me.snapshotsPanel.AutoSize = True
            Me.snapshotsPanel.ColumnCount = 1
            Me.snapshotsPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.snapshotsPanel.Controls.Add(Me.autoDelayPanel, 0, 0)
            Me.snapshotsPanel.Controls.Add(Me.autoKeepPanel, 0, 1)
            Me.snapshotsPanel.Dock = System.Windows.Forms.DockStyle.Top
            Me.snapshotsPanel.Location = New System.Drawing.Point(10, 10)
            Me.snapshotsPanel.Name = "snapshotsPanel"
            Me.snapshotsPanel.RowCount = 2
            Me.snapshotsPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.snapshotsPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.snapshotsPanel.Size = New System.Drawing.Size(532, 200)
            Me.snapshotsPanel.TabIndex = 0
            '
            'autoDelayPanel
            '
            Me.autoDelayPanel.AutoSize = True
            Me.autoDelayPanel.Controls.Add(Me.autoDelayLabel)
            Me.autoDelayPanel.Controls.Add(Me.autoDelayUpDown)
            Me.autoDelayPanel.Name = "autoDelayPanel"
            Me.autoDelayPanel.Size = New System.Drawing.Size(400, 29)
            Me.autoDelayPanel.TabIndex = 0
            '
            'autoDelayLabel
            '
            Me.autoDelayLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.autoDelayLabel.AutoSize = True
            Me.autoDelayLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.autoDelayLabel.Name = "autoDelayLabel"
            Me.autoDelayLabel.Size = New System.Drawing.Size(120, 15)
            Me.autoDelayLabel.TabIndex = 0
            Me.autoDelayLabel.Text = "Salvataggio automatico dopo (secondi senza modifiche):"
            '
            'autoDelayUpDown
            '
            Me.autoDelayUpDown.Increment = New Decimal(New Integer() {5, 0, 0, 0})
            Me.autoDelayUpDown.Maximum = New Decimal(New Integer() {3600, 0, 0, 0})
            Me.autoDelayUpDown.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
            Me.autoDelayUpDown.Name = "autoDelayUpDown"
            Me.autoDelayUpDown.Size = New System.Drawing.Size(80, 23)
            Me.autoDelayUpDown.TabIndex = 1
            Me.autoDelayUpDown.Value = New Decimal(New Integer() {5, 0, 0, 0})
            '
            'autoKeepPanel
            '
            Me.autoKeepPanel.AutoSize = True
            Me.autoKeepPanel.Controls.Add(Me.autoKeepLabel)
            Me.autoKeepPanel.Controls.Add(Me.autoKeepUpDown)
            Me.autoKeepPanel.Name = "autoKeepPanel"
            Me.autoKeepPanel.Size = New System.Drawing.Size(400, 29)
            Me.autoKeepPanel.TabIndex = 1
            '
            'autoKeepLabel
            '
            Me.autoKeepLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.autoKeepLabel.AutoSize = True
            Me.autoKeepLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.autoKeepLabel.Name = "autoKeepLabel"
            Me.autoKeepLabel.Size = New System.Drawing.Size(120, 15)
            Me.autoKeepLabel.TabIndex = 0
            Me.autoKeepLabel.Text = "Salvataggi automatici da conservare:"
            '
            'autoKeepUpDown
            '
            Me.autoKeepUpDown.Maximum = New Decimal(New Integer() {200, 0, 0, 0})
            Me.autoKeepUpDown.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            Me.autoKeepUpDown.Name = "autoKeepUpDown"
            Me.autoKeepUpDown.Size = New System.Drawing.Size(80, 23)
            Me.autoKeepUpDown.TabIndex = 1
            Me.autoKeepUpDown.Value = New Decimal(New Integer() {1, 0, 0, 0})
            '
            'tabAdvanced
            '
            Me.tabAdvanced.AutoScroll = True
            Me.tabAdvanced.Controls.Add(Me.advancedPanel)
            Me.tabAdvanced.Location = New System.Drawing.Point(4, 24)
            Me.tabAdvanced.Name = "tabAdvanced"
            Me.tabAdvanced.Padding = New System.Windows.Forms.Padding(10)
            Me.tabAdvanced.Size = New System.Drawing.Size(552, 372)
            Me.tabAdvanced.TabIndex = 3
            Me.tabAdvanced.Text = "Avanzate"
            Me.tabAdvanced.UseVisualStyleBackColor = True
            '
            'advancedPanel
            '
            Me.advancedPanel.AutoSize = True
            Me.advancedPanel.ColumnCount = 1
            Me.advancedPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.advancedPanel.Controls.Add(Me.showHiddenPanel, 0, 0)
            Me.advancedPanel.Controls.Add(Me.restoreShowHiddenCheckBox, 0, 1)
            Me.advancedPanel.Controls.Add(Me.portableCheckBox, 0, 2)
            Me.advancedPanel.Controls.Add(Me.dataPathLabel, 0, 3)
            Me.advancedPanel.Dock = System.Windows.Forms.DockStyle.Top
            Me.advancedPanel.Location = New System.Drawing.Point(10, 10)
            Me.advancedPanel.Name = "advancedPanel"
            Me.advancedPanel.RowCount = 4
            Me.advancedPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.advancedPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.advancedPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.advancedPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.advancedPanel.Size = New System.Drawing.Size(532, 200)
            Me.advancedPanel.TabIndex = 0
            '
            'showHiddenPanel
            '
            Me.showHiddenPanel.AutoSize = True
            Me.showHiddenPanel.Controls.Add(Me.showHiddenLabel)
            Me.showHiddenPanel.Controls.Add(Me.showHiddenComboBox)
            Me.showHiddenPanel.Name = "showHiddenPanel"
            Me.showHiddenPanel.Size = New System.Drawing.Size(400, 29)
            Me.showHiddenPanel.TabIndex = 0
            '
            'showHiddenLabel
            '
            Me.showHiddenLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.showHiddenLabel.AutoSize = True
            Me.showHiddenLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.showHiddenLabel.Name = "showHiddenLabel"
            Me.showHiddenLabel.Size = New System.Drawing.Size(120, 15)
            Me.showHiddenLabel.TabIndex = 0
            Me.showHiddenLabel.Text = """Elementi nascosti"" attivo all'avvio:"
            '
            'showHiddenComboBox
            '
            Me.showHiddenComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.showHiddenComboBox.FormattingEnabled = True
            Me.showHiddenComboBox.Name = "showHiddenComboBox"
            Me.showHiddenComboBox.Size = New System.Drawing.Size(260, 23)
            Me.showHiddenComboBox.TabIndex = 1
            '
            'restoreShowHiddenCheckBox
            '
            Me.restoreShowHiddenCheckBox.AutoSize = True
            Me.restoreShowHiddenCheckBox.Location = New System.Drawing.Point(3, 33)
            Me.restoreShowHiddenCheckBox.Name = "restoreShowHiddenCheckBox"
            Me.restoreShowHiddenCheckBox.Size = New System.Drawing.Size(400, 19)
            Me.restoreShowHiddenCheckBox.TabIndex = 1
            Me.restoreShowHiddenCheckBox.Text = "Riattiva ""Elementi nascosti"" alla chiusura, se l'ha disattivato il programma"
            Me.restoreShowHiddenCheckBox.UseVisualStyleBackColor = True
            '
            'portableCheckBox
            '
            Me.portableCheckBox.AutoSize = True
            Me.portableCheckBox.Location = New System.Drawing.Point(3, 63)
            Me.portableCheckBox.Name = "portableCheckBox"
            Me.portableCheckBox.Size = New System.Drawing.Size(400, 19)
            Me.portableCheckBox.TabIndex = 2
            Me.portableCheckBox.Text = "Cartella dati nella cartella del programma (Dati)"
            Me.portableCheckBox.UseVisualStyleBackColor = True
            '
            'dataPathLabel
            '
            Me.dataPathLabel.AutoSize = True
            Me.dataPathLabel.ForeColor = System.Drawing.SystemColors.GrayText
            Me.dataPathLabel.Margin = New System.Windows.Forms.Padding(18, 0, 0, 4)
            Me.dataPathLabel.MaximumSize = New System.Drawing.Size(500, 0)
            Me.dataPathLabel.Name = "dataPathLabel"
            Me.dataPathLabel.Size = New System.Drawing.Size(200, 15)
            Me.dataPathLabel.TabIndex = 3
            Me.dataPathLabel.Text = "Cartella dati attuale: …"
            '
            'buttonsPanel
            '
            Me.buttonsPanel.AutoSize = True
            Me.buttonsPanel.Controls.Add(Me.buttonCancel)
            Me.buttonsPanel.Controls.Add(Me.buttonOk)
            Me.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.buttonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.buttonsPanel.Location = New System.Drawing.Point(12, 412)
            Me.buttonsPanel.Name = "buttonsPanel"
            Me.buttonsPanel.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.buttonsPanel.Size = New System.Drawing.Size(560, 39)
            Me.buttonsPanel.TabIndex = 1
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
            'SettingsForm
            '
            Me.AcceptButton = Me.buttonOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.CancelButton = Me.buttonCancel
            Me.ClientSize = New System.Drawing.Size(624, 493)
            Me.Controls.Add(Me.tabs)
            Me.Controls.Add(Me.buttonsPanel)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "SettingsForm"
            Me.Padding = New System.Windows.Forms.Padding(12)
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Fence Alternative VB – Impostazioni"
            Me.TopMost = True
            CType(Me.gridUpDown, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.opacityUpDown, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.folderMaxUpDown, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.autoDelayUpDown, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.autoKeepUpDown, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabs.ResumeLayout(False)
            Me.tabGeneral.ResumeLayout(False)
            Me.tabGeneral.PerformLayout()
            Me.generalPanel.ResumeLayout(False)
            Me.generalPanel.PerformLayout()
            Me.languagePanel.ResumeLayout(False)
            Me.languagePanel.PerformLayout()
            Me.tabFences.ResumeLayout(False)
            Me.tabFences.PerformLayout()
            Me.fencesPanel.ResumeLayout(False)
            Me.fencesPanel.PerformLayout()
            Me.newFilesPanel.ResumeLayout(False)
            Me.newFilesPanel.PerformLayout()
            Me.gridPanel.ResumeLayout(False)
            Me.gridPanel.PerformLayout()
            Me.colorsGrid.ResumeLayout(False)
            Me.colorsGrid.PerformLayout()
            Me.opacityPanel.ResumeLayout(False)
            Me.opacityPanel.PerformLayout()
            Me.fontsGrid.ResumeLayout(False)
            Me.fontsGrid.PerformLayout()
            Me.folderMaxPanel.ResumeLayout(False)
            Me.folderMaxPanel.PerformLayout()
            Me.tabSnapshots.ResumeLayout(False)
            Me.tabSnapshots.PerformLayout()
            Me.snapshotsPanel.ResumeLayout(False)
            Me.snapshotsPanel.PerformLayout()
            Me.autoDelayPanel.ResumeLayout(False)
            Me.autoDelayPanel.PerformLayout()
            Me.autoKeepPanel.ResumeLayout(False)
            Me.autoKeepPanel.PerformLayout()
            Me.tabAdvanced.ResumeLayout(False)
            Me.tabAdvanced.PerformLayout()
            Me.advancedPanel.ResumeLayout(False)
            Me.advancedPanel.PerformLayout()
            Me.showHiddenPanel.ResumeLayout(False)
            Me.showHiddenPanel.PerformLayout()
            Me.buttonsPanel.ResumeLayout(False)
            Me.buttonsPanel.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents tabs As System.Windows.Forms.TabControl
        Friend WithEvents tabGeneral As System.Windows.Forms.TabPage
        Friend WithEvents generalPanel As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents languagePanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents languageLabel As System.Windows.Forms.Label
        Friend WithEvents languageComboBox As System.Windows.Forms.ComboBox
        Friend WithEvents autostartCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents trayVisibleCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents desktopMenuCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents doubleClickCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents drawFenceCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents restoreLooseCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents tabFences As System.Windows.Forms.TabPage
        Friend WithEvents fencesPanel As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents newFilesPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents newFilesLabel As System.Windows.Forms.Label
        Friend WithEvents newFilesComboBox As System.Windows.Forms.ComboBox
        Friend WithEvents gridPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents gridLabel As System.Windows.Forms.Label
        Friend WithEvents gridUpDown As System.Windows.Forms.NumericUpDown
        Friend WithEvents gridSnapSizeCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents newFencesHeader As System.Windows.Forms.Label
        Friend WithEvents colorsGrid As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents defaultColorLabel As System.Windows.Forms.Label
        Friend WithEvents defaultColorButton As System.Windows.Forms.Button
        Friend WithEvents titleColorLabel As System.Windows.Forms.Label
        Friend WithEvents titleColorButton As System.Windows.Forms.Button
        Friend WithEvents labelColorLabel As System.Windows.Forms.Label
        Friend WithEvents labelColorButton As System.Windows.Forms.Button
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
        Friend WithEvents folderMaxPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents catalogButton As System.Windows.Forms.Button
        Friend WithEvents catalogHeader As System.Windows.Forms.Label
        Friend WithEvents catalogSourcePanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents catalogSourceLabel As System.Windows.Forms.Label
        Friend WithEvents catalogSourceTextBox As System.Windows.Forms.TextBox
        Friend WithEvents catalogUpdatePanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents catalogStartupCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents catalogIntervalLabel As System.Windows.Forms.Label
        Friend WithEvents catalogIntervalComboBox As System.Windows.Forms.ComboBox
        Friend WithEvents catalogStatusPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents catalogUpdateButton As System.Windows.Forms.Button
        Friend WithEvents catalogStatusLabel As System.Windows.Forms.Label
        Friend WithEvents catalogHttpLabel As System.Windows.Forms.Label
        Friend WithEvents folderMaxLabel As System.Windows.Forms.Label
        Friend WithEvents folderMaxUpDown As System.Windows.Forms.NumericUpDown
        Friend WithEvents tabSnapshots As System.Windows.Forms.TabPage
        Friend WithEvents snapshotsPanel As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents autoDelayPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents autoDelayLabel As System.Windows.Forms.Label
        Friend WithEvents autoDelayUpDown As System.Windows.Forms.NumericUpDown
        Friend WithEvents autoKeepPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents autoKeepLabel As System.Windows.Forms.Label
        Friend WithEvents autoKeepUpDown As System.Windows.Forms.NumericUpDown
        Friend WithEvents tabAdvanced As System.Windows.Forms.TabPage
        Friend WithEvents advancedPanel As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents showHiddenPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents showHiddenLabel As System.Windows.Forms.Label
        Friend WithEvents showHiddenComboBox As System.Windows.Forms.ComboBox
        Friend WithEvents restoreShowHiddenCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents portableCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents dataPathLabel As System.Windows.Forms.Label
        Friend WithEvents buttonsPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents buttonCancel As System.Windows.Forms.Button
        Friend WithEvents buttonOk As System.Windows.Forms.Button
    End Class

End Namespace
