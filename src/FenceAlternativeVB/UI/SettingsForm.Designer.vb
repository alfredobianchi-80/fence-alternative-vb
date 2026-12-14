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
            tabs = New System.Windows.Forms.TabControl()
            tabGeneral = New System.Windows.Forms.TabPage()
            generalPanel = New System.Windows.Forms.TableLayoutPanel()
            languagePanel = New System.Windows.Forms.FlowLayoutPanel()
            languageLabel = New System.Windows.Forms.Label()
            languageComboBox = New System.Windows.Forms.ComboBox()
            autostartCheckBox = New System.Windows.Forms.CheckBox()
            trayVisibleCheckBox = New System.Windows.Forms.CheckBox()
            desktopMenuCheckBox = New System.Windows.Forms.CheckBox()
            doubleClickCheckBox = New System.Windows.Forms.CheckBox()
            drawFenceCheckBox = New System.Windows.Forms.CheckBox()
            restoreLooseCheckBox = New System.Windows.Forms.CheckBox()
            tabFences = New System.Windows.Forms.TabPage()
            fencesPanel = New System.Windows.Forms.TableLayoutPanel()
            newFilesPanel = New System.Windows.Forms.FlowLayoutPanel()
            newFilesLabel = New System.Windows.Forms.Label()
            newFilesComboBox = New System.Windows.Forms.ComboBox()
            gridPanel = New System.Windows.Forms.FlowLayoutPanel()
            gridLabel = New System.Windows.Forms.Label()
            gridUpDown = New System.Windows.Forms.NumericUpDown()
            gridSnapSizeCheckBox = New System.Windows.Forms.CheckBox()
            newFencesHeader = New System.Windows.Forms.Label()
            colorsGrid = New System.Windows.Forms.TableLayoutPanel()
            defaultColorLabel = New System.Windows.Forms.Label()
            defaultColorButton = New System.Windows.Forms.Button()
            titleColorLabel = New System.Windows.Forms.Label()
            titleColorButton = New System.Windows.Forms.Button()
            labelColorLabel = New System.Windows.Forms.Label()
            labelColorButton = New System.Windows.Forms.Button()
            opacityPanel = New System.Windows.Forms.FlowLayoutPanel()
            opacityLabel = New System.Windows.Forms.Label()
            opacityUpDown = New System.Windows.Forms.NumericUpDown()
            opacity15Button = New System.Windows.Forms.Button()
            opacity25Button = New System.Windows.Forms.Button()
            opacity35Button = New System.Windows.Forms.Button()
            opacity50Button = New System.Windows.Forms.Button()
            opacity65Button = New System.Windows.Forms.Button()
            opacity80Button = New System.Windows.Forms.Button()
            opacity100Button = New System.Windows.Forms.Button()
            fontsGrid = New System.Windows.Forms.TableLayoutPanel()
            titleFontLabel = New System.Windows.Forms.Label()
            titleFontButton = New System.Windows.Forms.Button()
            labelFontLabel = New System.Windows.Forms.Label()
            labelFontButton = New System.Windows.Forms.Button()
            fitWidthCheckBox = New System.Windows.Forms.CheckBox()
            fitHeightCheckBox = New System.Windows.Forms.CheckBox()
            folderMaxPanel = New System.Windows.Forms.FlowLayoutPanel()
            folderMaxLabel = New System.Windows.Forms.Label()
            folderMaxUpDown = New System.Windows.Forms.NumericUpDown()
            catalogHeader = New System.Windows.Forms.Label()
            catalogButton = New System.Windows.Forms.Button()
            catalogSourcePanel = New System.Windows.Forms.FlowLayoutPanel()
            catalogSourceLabel = New System.Windows.Forms.Label()
            catalogSourceTextBox = New System.Windows.Forms.TextBox()
            catalogHttpLabel = New System.Windows.Forms.Label()
            catalogUpdatePanel = New System.Windows.Forms.FlowLayoutPanel()
            catalogStartupCheckBox = New System.Windows.Forms.CheckBox()
            catalogIntervalLabel = New System.Windows.Forms.Label()
            catalogIntervalComboBox = New System.Windows.Forms.ComboBox()
            catalogStatusPanel = New System.Windows.Forms.FlowLayoutPanel()
            catalogUpdateButton = New System.Windows.Forms.Button()
            catalogStatusLabel = New System.Windows.Forms.Label()
            tabSnapshots = New System.Windows.Forms.TabPage()
            snapshotsPanel = New System.Windows.Forms.TableLayoutPanel()
            autoDelayPanel = New System.Windows.Forms.FlowLayoutPanel()
            autoDelayLabel = New System.Windows.Forms.Label()
            autoDelayUpDown = New System.Windows.Forms.NumericUpDown()
            autoKeepPanel = New System.Windows.Forms.FlowLayoutPanel()
            autoKeepLabel = New System.Windows.Forms.Label()
            autoKeepUpDown = New System.Windows.Forms.NumericUpDown()
            tabAdvanced = New System.Windows.Forms.TabPage()
            advancedPanel = New System.Windows.Forms.TableLayoutPanel()
            showHiddenPanel = New System.Windows.Forms.FlowLayoutPanel()
            showHiddenLabel = New System.Windows.Forms.Label()
            showHiddenComboBox = New System.Windows.Forms.ComboBox()
            restoreShowHiddenCheckBox = New System.Windows.Forms.CheckBox()
            portableCheckBox = New System.Windows.Forms.CheckBox()
            dataPathLabel = New System.Windows.Forms.Label()
            buttonsPanel = New System.Windows.Forms.FlowLayoutPanel()
            buttonCancel = New System.Windows.Forms.Button()
            buttonOk = New System.Windows.Forms.Button()
            tabs.SuspendLayout()
            tabGeneral.SuspendLayout()
            generalPanel.SuspendLayout()
            languagePanel.SuspendLayout()
            tabFences.SuspendLayout()
            fencesPanel.SuspendLayout()
            newFilesPanel.SuspendLayout()
            gridPanel.SuspendLayout()
            CType(gridUpDown, System.ComponentModel.ISupportInitialize).BeginInit()
            colorsGrid.SuspendLayout()
            opacityPanel.SuspendLayout()
            CType(opacityUpDown, System.ComponentModel.ISupportInitialize).BeginInit()
            fontsGrid.SuspendLayout()
            folderMaxPanel.SuspendLayout()
            CType(folderMaxUpDown, System.ComponentModel.ISupportInitialize).BeginInit()
            catalogSourcePanel.SuspendLayout()
            catalogUpdatePanel.SuspendLayout()
            catalogStatusPanel.SuspendLayout()
            tabSnapshots.SuspendLayout()
            snapshotsPanel.SuspendLayout()
            autoDelayPanel.SuspendLayout()
            CType(autoDelayUpDown, System.ComponentModel.ISupportInitialize).BeginInit()
            autoKeepPanel.SuspendLayout()
            CType(autoKeepUpDown, System.ComponentModel.ISupportInitialize).BeginInit()
            tabAdvanced.SuspendLayout()
            advancedPanel.SuspendLayout()
            showHiddenPanel.SuspendLayout()
            buttonsPanel.SuspendLayout()
            SuspendLayout()
            ' 
            ' tabs
            ' 
            tabs.Controls.Add(tabGeneral)
            tabs.Controls.Add(tabFences)
            tabs.Controls.Add(tabSnapshots)
            tabs.Controls.Add(tabAdvanced)
            tabs.Dock = System.Windows.Forms.DockStyle.Fill
            tabs.Location = New System.Drawing.Point(12, 12)
            tabs.Name = "tabs"
            tabs.SelectedIndex = 0
            tabs.Size = New System.Drawing.Size(600, 570)
            tabs.TabIndex = 0
            ' 
            ' tabGeneral
            ' 
            tabGeneral.AutoScroll = True
            tabGeneral.Controls.Add(generalPanel)
            tabGeneral.Location = New System.Drawing.Point(4, 24)
            tabGeneral.Name = "tabGeneral"
            tabGeneral.Padding = New System.Windows.Forms.Padding(10)
            tabGeneral.Size = New System.Drawing.Size(592, 517)
            tabGeneral.TabIndex = 0
            tabGeneral.Text = "Generale"
            tabGeneral.UseVisualStyleBackColor = True
            ' 
            ' generalPanel
            ' 
            generalPanel.AutoSize = True
            generalPanel.ColumnCount = 1
            generalPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            generalPanel.Controls.Add(languagePanel, 0, 0)
            generalPanel.Controls.Add(autostartCheckBox, 0, 1)
            generalPanel.Controls.Add(trayVisibleCheckBox, 0, 2)
            generalPanel.Controls.Add(desktopMenuCheckBox, 0, 3)
            generalPanel.Controls.Add(doubleClickCheckBox, 0, 4)
            generalPanel.Controls.Add(drawFenceCheckBox, 0, 5)
            generalPanel.Controls.Add(restoreLooseCheckBox, 0, 6)
            generalPanel.Dock = System.Windows.Forms.DockStyle.Top
            generalPanel.Location = New System.Drawing.Point(10, 10)
            generalPanel.Name = "generalPanel"
            generalPanel.RowCount = 7
            generalPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            generalPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            generalPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            generalPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            generalPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            generalPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            generalPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            generalPanel.Size = New System.Drawing.Size(572, 187)
            generalPanel.TabIndex = 0
            ' 
            ' languagePanel
            ' 
            languagePanel.AutoSize = True
            languagePanel.Controls.Add(languageLabel)
            languagePanel.Controls.Add(languageComboBox)
            languagePanel.Location = New System.Drawing.Point(0, 0)
            languagePanel.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
            languagePanel.Name = "languagePanel"
            languagePanel.Size = New System.Drawing.Size(318, 29)
            languagePanel.TabIndex = 0
            ' 
            ' languageLabel
            ' 
            languageLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            languageLabel.AutoSize = True
            languageLabel.Location = New System.Drawing.Point(0, 10)
            languageLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            languageLabel.Name = "languageLabel"
            languageLabel.Size = New System.Drawing.Size(46, 15)
            languageLabel.TabIndex = 0
            languageLabel.Text = "Lingua:"
            ' 
            ' languageComboBox
            ' 
            languageComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            languageComboBox.FormattingEnabled = True
            languageComboBox.Location = New System.Drawing.Point(55, 3)
            languageComboBox.Name = "languageComboBox"
            languageComboBox.Size = New System.Drawing.Size(260, 23)
            languageComboBox.TabIndex = 1
            ' 
            ' autostartCheckBox
            ' 
            autostartCheckBox.AutoSize = True
            autostartCheckBox.Location = New System.Drawing.Point(3, 40)
            autostartCheckBox.Name = "autostartCheckBox"
            autostartCheckBox.Size = New System.Drawing.Size(130, 19)
            autostartCheckBox.TabIndex = 1
            autostartCheckBox.Text = "Avvia con Windows"
            autostartCheckBox.UseVisualStyleBackColor = True
            ' 
            ' trayVisibleCheckBox
            ' 
            trayVisibleCheckBox.AutoSize = True
            trayVisibleCheckBox.Location = New System.Drawing.Point(3, 65)
            trayVisibleCheckBox.Name = "trayVisibleCheckBox"
            trayVisibleCheckBox.Size = New System.Drawing.Size(244, 19)
            trayVisibleCheckBox.TabIndex = 2
            trayVisibleCheckBox.Text = "Icona sempre visibile accanto all'orologio"
            trayVisibleCheckBox.UseVisualStyleBackColor = True
            ' 
            ' desktopMenuCheckBox
            ' 
            desktopMenuCheckBox.AutoSize = True
            desktopMenuCheckBox.Location = New System.Drawing.Point(3, 90)
            desktopMenuCheckBox.Name = "desktopMenuCheckBox"
            desktopMenuCheckBox.Size = New System.Drawing.Size(364, 19)
            desktopMenuCheckBox.TabIndex = 3
            desktopMenuCheckBox.Text = "Voce ""Fence Alternative VB"" nel menu del clic destro sul desktop"
            desktopMenuCheckBox.UseVisualStyleBackColor = True
            ' 
            ' doubleClickCheckBox
            ' 
            doubleClickCheckBox.AutoSize = True
            doubleClickCheckBox.Location = New System.Drawing.Point(3, 115)
            doubleClickCheckBox.Name = "doubleClickCheckBox"
            doubleClickCheckBox.Size = New System.Drawing.Size(449, 19)
            doubleClickCheckBox.TabIndex = 4
            doubleClickCheckBox.Text = "Doppio clic su un punto vuoto del desktop: nascondi/mostra icone e contenitori"
            doubleClickCheckBox.UseVisualStyleBackColor = True
            ' 
            ' drawFenceCheckBox
            ' 
            drawFenceCheckBox.AutoSize = True
            drawFenceCheckBox.Location = New System.Drawing.Point(3, 140)
            drawFenceCheckBox.Name = "drawFenceCheckBox"
            drawFenceCheckBox.Size = New System.Drawing.Size(418, 19)
            drawFenceCheckBox.TabIndex = 5
            drawFenceCheckBox.Text = "Crea un contenitore disegnando un rettangolo col tasto destro sul desktop"
            drawFenceCheckBox.UseVisualStyleBackColor = True
            ' 
            ' restoreLooseCheckBox
            ' 
            restoreLooseCheckBox.AutoSize = True
            restoreLooseCheckBox.Location = New System.Drawing.Point(3, 165)
            restoreLooseCheckBox.Name = "restoreLooseCheckBox"
            restoreLooseCheckBox.Size = New System.Drawing.Size(365, 19)
            restoreLooseCheckBox.TabIndex = 6
            restoreLooseCheckBox.Text = "All'avvio rimetti al loro posto anche le icone fuori dai contenitori"
            restoreLooseCheckBox.UseVisualStyleBackColor = True
            ' 
            ' tabFences
            ' 
            tabFences.AutoScroll = True
            tabFences.Controls.Add(fencesPanel)
            tabFences.Location = New System.Drawing.Point(4, 24)
            tabFences.Name = "tabFences"
            tabFences.Padding = New System.Windows.Forms.Padding(10)
            tabFences.Size = New System.Drawing.Size(592, 517)
            tabFences.TabIndex = 1
            tabFences.Text = "Contenitori"
            tabFences.UseVisualStyleBackColor = True
            ' 
            ' fencesPanel
            ' 
            fencesPanel.AutoSize = True
            fencesPanel.ColumnCount = 1
            fencesPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            fencesPanel.Controls.Add(newFilesPanel, 0, 0)
            fencesPanel.Controls.Add(gridPanel, 0, 1)
            fencesPanel.Controls.Add(gridSnapSizeCheckBox, 0, 2)
            fencesPanel.Controls.Add(newFencesHeader, 0, 3)
            fencesPanel.Controls.Add(colorsGrid, 0, 4)
            fencesPanel.Controls.Add(opacityPanel, 0, 5)
            fencesPanel.Controls.Add(fontsGrid, 0, 6)
            fencesPanel.Controls.Add(fitWidthCheckBox, 0, 7)
            fencesPanel.Controls.Add(fitHeightCheckBox, 0, 8)
            fencesPanel.Controls.Add(folderMaxPanel, 0, 9)
            fencesPanel.Controls.Add(catalogHeader, 0, 10)
            fencesPanel.Controls.Add(catalogButton, 0, 11)
            fencesPanel.Controls.Add(catalogSourcePanel, 0, 12)
            fencesPanel.Controls.Add(catalogHttpLabel, 0, 13)
            fencesPanel.Controls.Add(catalogUpdatePanel, 0, 14)
            fencesPanel.Controls.Add(catalogStatusPanel, 0, 15)
            fencesPanel.Dock = System.Windows.Forms.DockStyle.Top
            fencesPanel.Location = New System.Drawing.Point(10, 10)
            fencesPanel.Name = "fencesPanel"
            fencesPanel.RowCount = 16
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fencesPanel.Size = New System.Drawing.Size(555, 595)
            fencesPanel.TabIndex = 0
            ' 
            ' newFilesPanel
            ' 
            newFilesPanel.AutoSize = True
            newFilesPanel.Controls.Add(newFilesLabel)
            newFilesPanel.Controls.Add(newFilesComboBox)
            newFilesPanel.Location = New System.Drawing.Point(0, 0)
            newFilesPanel.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
            newFilesPanel.Name = "newFilesPanel"
            newFilesPanel.Size = New System.Drawing.Size(480, 29)
            newFilesPanel.TabIndex = 0
            ' 
            ' newFilesLabel
            ' 
            newFilesLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            newFilesLabel.AutoSize = True
            newFilesLabel.Location = New System.Drawing.Point(0, 10)
            newFilesLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            newFilesLabel.Name = "newFilesLabel"
            newFilesLabel.Size = New System.Drawing.Size(208, 15)
            newFilesLabel.TabIndex = 0
            newFilesLabel.Text = "Nuovi file del desktop nel contenitore:"
            ' 
            ' newFilesComboBox
            ' 
            newFilesComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            newFilesComboBox.FormattingEnabled = True
            newFilesComboBox.Location = New System.Drawing.Point(217, 3)
            newFilesComboBox.Name = "newFilesComboBox"
            newFilesComboBox.Size = New System.Drawing.Size(260, 23)
            newFilesComboBox.TabIndex = 1
            ' 
            ' gridPanel
            ' 
            gridPanel.AutoSize = True
            gridPanel.Controls.Add(gridLabel)
            gridPanel.Controls.Add(gridUpDown)
            gridPanel.Location = New System.Drawing.Point(3, 40)
            gridPanel.Name = "gridPanel"
            gridPanel.Size = New System.Drawing.Size(322, 29)
            gridPanel.TabIndex = 1
            ' 
            ' gridLabel
            ' 
            gridLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            gridLabel.AutoSize = True
            gridLabel.Location = New System.Drawing.Point(0, 10)
            gridLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            gridLabel.Name = "gridLabel"
            gridLabel.Size = New System.Drawing.Size(240, 15)
            gridLabel.TabIndex = 0
            gridLabel.Text = "Griglia dei contenitori (pixel, 0 = disattivata):"
            ' 
            ' gridUpDown
            ' 
            gridUpDown.Increment = New Decimal(New Integer() {5, 0, 0, 0})
            gridUpDown.Location = New System.Drawing.Point(249, 3)
            gridUpDown.Maximum = New Decimal(New Integer() {200, 0, 0, 0})
            gridUpDown.Name = "gridUpDown"
            gridUpDown.Size = New System.Drawing.Size(70, 23)
            gridUpDown.TabIndex = 1
            ' 
            ' gridSnapSizeCheckBox
            ' 
            gridSnapSizeCheckBox.AutoSize = True
            gridSnapSizeCheckBox.Location = New System.Drawing.Point(3, 75)
            gridSnapSizeCheckBox.Name = "gridSnapSizeCheckBox"
            gridSnapSizeCheckBox.Size = New System.Drawing.Size(334, 19)
            gridSnapSizeCheckBox.TabIndex = 2
            gridSnapSizeCheckBox.Text = "Anche la dimensione dei contenitori a multipli della griglia"
            gridSnapSizeCheckBox.UseVisualStyleBackColor = True
            ' 
            ' newFencesHeader
            ' 
            newFencesHeader.AutoSize = True
            newFencesHeader.Font = New System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold)
            newFencesHeader.Location = New System.Drawing.Point(0, 109)
            newFencesHeader.Margin = New System.Windows.Forms.Padding(0, 12, 0, 4)
            newFencesHeader.Name = "newFencesHeader"
            newFencesHeader.Size = New System.Drawing.Size(219, 15)
            newFencesHeader.TabIndex = 3
            newFencesHeader.Text = "Valori predefiniti dei nuovi contenitori"
            ' 
            ' colorsGrid
            ' 
            colorsGrid.AutoSize = True
            colorsGrid.ColumnCount = 2
            colorsGrid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            colorsGrid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            colorsGrid.Controls.Add(defaultColorLabel, 0, 0)
            colorsGrid.Controls.Add(defaultColorButton, 1, 0)
            colorsGrid.Controls.Add(titleColorLabel, 0, 1)
            colorsGrid.Controls.Add(titleColorButton, 1, 1)
            colorsGrid.Controls.Add(labelColorLabel, 0, 2)
            colorsGrid.Controls.Add(labelColorButton, 1, 2)
            colorsGrid.Location = New System.Drawing.Point(3, 131)
            colorsGrid.Name = "colorsGrid"
            colorsGrid.RowCount = 3
            colorsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            colorsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            colorsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            colorsGrid.Size = New System.Drawing.Size(309, 99)
            colorsGrid.TabIndex = 4
            ' 
            ' defaultColorLabel
            ' 
            defaultColorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            defaultColorLabel.AutoSize = True
            defaultColorLabel.Location = New System.Drawing.Point(0, 12)
            defaultColorLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            defaultColorLabel.Name = "defaultColorLabel"
            defaultColorLabel.Size = New System.Drawing.Size(48, 15)
            defaultColorLabel.TabIndex = 0
            defaultColorLabel.Text = "Sfondo:"
            ' 
            ' defaultColorButton
            ' 
            defaultColorButton.Location = New System.Drawing.Point(106, 3)
            defaultColorButton.Name = "defaultColorButton"
            defaultColorButton.Size = New System.Drawing.Size(200, 27)
            defaultColorButton.TabIndex = 1
            defaultColorButton.Text = "Cambia…"
            defaultColorButton.UseVisualStyleBackColor = False
            ' 
            ' titleColorLabel
            ' 
            titleColorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            titleColorLabel.AutoSize = True
            titleColorLabel.Location = New System.Drawing.Point(0, 45)
            titleColorLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            titleColorLabel.Name = "titleColorLabel"
            titleColorLabel.Size = New System.Drawing.Size(87, 15)
            titleColorLabel.TabIndex = 2
            titleColorLabel.Text = "Testo del titolo:"
            ' 
            ' titleColorButton
            ' 
            titleColorButton.Location = New System.Drawing.Point(106, 36)
            titleColorButton.Name = "titleColorButton"
            titleColorButton.Size = New System.Drawing.Size(200, 27)
            titleColorButton.TabIndex = 3
            titleColorButton.Text = "Testo di esempio"
            titleColorButton.UseVisualStyleBackColor = False
            ' 
            ' labelColorLabel
            ' 
            labelColorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            labelColorLabel.AutoSize = True
            labelColorLabel.Location = New System.Drawing.Point(0, 78)
            labelColorLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            labelColorLabel.Name = "labelColorLabel"
            labelColorLabel.Size = New System.Drawing.Size(97, 15)
            labelColorLabel.TabIndex = 4
            labelColorLabel.Text = "Testo delle icone:"
            ' 
            ' labelColorButton
            ' 
            labelColorButton.Location = New System.Drawing.Point(106, 69)
            labelColorButton.Name = "labelColorButton"
            labelColorButton.Size = New System.Drawing.Size(200, 27)
            labelColorButton.TabIndex = 5
            labelColorButton.Text = "Testo di esempio"
            labelColorButton.UseVisualStyleBackColor = False
            ' 
            ' opacityPanel
            ' 
            opacityPanel.AutoSize = True
            opacityPanel.Controls.Add(opacityLabel)
            opacityPanel.Controls.Add(opacityUpDown)
            opacityPanel.Controls.Add(opacity15Button)
            opacityPanel.Controls.Add(opacity25Button)
            opacityPanel.Controls.Add(opacity35Button)
            opacityPanel.Controls.Add(opacity50Button)
            opacityPanel.Controls.Add(opacity65Button)
            opacityPanel.Controls.Add(opacity80Button)
            opacityPanel.Controls.Add(opacity100Button)
            opacityPanel.Location = New System.Drawing.Point(3, 236)
            opacityPanel.Name = "opacityPanel"
            opacityPanel.Size = New System.Drawing.Size(489, 31)
            opacityPanel.TabIndex = 5
            ' 
            ' opacityLabel
            ' 
            opacityLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            opacityLabel.AutoSize = True
            opacityLabel.Location = New System.Drawing.Point(0, 11)
            opacityLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            opacityLabel.Name = "opacityLabel"
            opacityLabel.Size = New System.Drawing.Size(141, 15)
            opacityLabel.TabIndex = 0
            opacityLabel.Text = "Opacità dello sfondo (%):"
            ' 
            ' opacityUpDown
            ' 
            opacityUpDown.Increment = New Decimal(New Integer() {5, 0, 0, 0})
            opacityUpDown.Location = New System.Drawing.Point(150, 3)
            opacityUpDown.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
            opacityUpDown.Name = "opacityUpDown"
            opacityUpDown.Size = New System.Drawing.Size(70, 23)
            opacityUpDown.TabIndex = 1
            opacityUpDown.Value = New Decimal(New Integer() {5, 0, 0, 0})
            ' 
            ' opacity15Button
            ' 
            opacity15Button.Location = New System.Drawing.Point(224, 3)
            opacity15Button.Margin = New System.Windows.Forms.Padding(1, 3, 1, 3)
            opacity15Button.Name = "opacity15Button"
            opacity15Button.Size = New System.Drawing.Size(36, 25)
            opacity15Button.TabIndex = 2
            opacity15Button.Text = "15"
            opacity15Button.UseVisualStyleBackColor = True
            ' 
            ' opacity25Button
            ' 
            opacity25Button.Location = New System.Drawing.Point(262, 3)
            opacity25Button.Margin = New System.Windows.Forms.Padding(1, 3, 1, 3)
            opacity25Button.Name = "opacity25Button"
            opacity25Button.Size = New System.Drawing.Size(36, 25)
            opacity25Button.TabIndex = 3
            opacity25Button.Text = "25"
            opacity25Button.UseVisualStyleBackColor = True
            ' 
            ' opacity35Button
            ' 
            opacity35Button.Location = New System.Drawing.Point(300, 3)
            opacity35Button.Margin = New System.Windows.Forms.Padding(1, 3, 1, 3)
            opacity35Button.Name = "opacity35Button"
            opacity35Button.Size = New System.Drawing.Size(36, 25)
            opacity35Button.TabIndex = 4
            opacity35Button.Text = "35"
            opacity35Button.UseVisualStyleBackColor = True
            ' 
            ' opacity50Button
            ' 
            opacity50Button.Location = New System.Drawing.Point(338, 3)
            opacity50Button.Margin = New System.Windows.Forms.Padding(1, 3, 1, 3)
            opacity50Button.Name = "opacity50Button"
            opacity50Button.Size = New System.Drawing.Size(36, 25)
            opacity50Button.TabIndex = 5
            opacity50Button.Text = "50"
            opacity50Button.UseVisualStyleBackColor = True
            ' 
            ' opacity65Button
            ' 
            opacity65Button.Location = New System.Drawing.Point(376, 3)
            opacity65Button.Margin = New System.Windows.Forms.Padding(1, 3, 1, 3)
            opacity65Button.Name = "opacity65Button"
            opacity65Button.Size = New System.Drawing.Size(36, 25)
            opacity65Button.TabIndex = 6
            opacity65Button.Text = "65"
            opacity65Button.UseVisualStyleBackColor = True
            ' 
            ' opacity80Button
            ' 
            opacity80Button.Location = New System.Drawing.Point(414, 3)
            opacity80Button.Margin = New System.Windows.Forms.Padding(1, 3, 1, 3)
            opacity80Button.Name = "opacity80Button"
            opacity80Button.Size = New System.Drawing.Size(36, 25)
            opacity80Button.TabIndex = 7
            opacity80Button.Text = "80"
            opacity80Button.UseVisualStyleBackColor = True
            ' 
            ' opacity100Button
            ' 
            opacity100Button.Location = New System.Drawing.Point(452, 3)
            opacity100Button.Margin = New System.Windows.Forms.Padding(1, 3, 1, 3)
            opacity100Button.Name = "opacity100Button"
            opacity100Button.Size = New System.Drawing.Size(36, 25)
            opacity100Button.TabIndex = 8
            opacity100Button.Text = "100"
            opacity100Button.UseVisualStyleBackColor = True
            ' 
            ' fontsGrid
            ' 
            fontsGrid.AutoSize = True
            fontsGrid.ColumnCount = 2
            fontsGrid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            fontsGrid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            fontsGrid.Controls.Add(titleFontLabel, 0, 0)
            fontsGrid.Controls.Add(titleFontButton, 1, 0)
            fontsGrid.Controls.Add(labelFontLabel, 0, 1)
            fontsGrid.Controls.Add(labelFontButton, 1, 1)
            fontsGrid.Location = New System.Drawing.Point(3, 273)
            fontsGrid.Name = "fontsGrid"
            fontsGrid.RowCount = 2
            fontsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fontsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle())
            fontsGrid.Size = New System.Drawing.Size(460, 66)
            fontsGrid.TabIndex = 6
            ' 
            ' titleFontLabel
            ' 
            titleFontLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            titleFontLabel.AutoSize = True
            titleFontLabel.Location = New System.Drawing.Point(0, 12)
            titleFontLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            titleFontLabel.Name = "titleFontLabel"
            titleFontLabel.Size = New System.Drawing.Size(108, 15)
            titleFontLabel.TabIndex = 0
            titleFontLabel.Text = "Carattere del titolo:"
            ' 
            ' titleFontButton
            ' 
            titleFontButton.Location = New System.Drawing.Point(177, 3)
            titleFontButton.Name = "titleFontButton"
            titleFontButton.Size = New System.Drawing.Size(280, 27)
            titleFontButton.TabIndex = 1
            titleFontButton.Text = "Segoe UI, 9,5 pt, grassetto"
            titleFontButton.UseVisualStyleBackColor = True
            ' 
            ' labelFontLabel
            ' 
            labelFontLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            labelFontLabel.AutoSize = True
            labelFontLabel.Location = New System.Drawing.Point(0, 45)
            labelFontLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            labelFontLabel.Name = "labelFontLabel"
            labelFontLabel.Size = New System.Drawing.Size(168, 15)
            labelFontLabel.TabIndex = 2
            labelFontLabel.Text = "Carattere dei nomi delle icone:"
            ' 
            ' labelFontButton
            ' 
            labelFontButton.Location = New System.Drawing.Point(177, 36)
            labelFontButton.Name = "labelFontButton"
            labelFontButton.Size = New System.Drawing.Size(280, 27)
            labelFontButton.TabIndex = 3
            labelFontButton.Text = "Segoe UI, 9 pt"
            labelFontButton.UseVisualStyleBackColor = True
            ' 
            ' fitWidthCheckBox
            ' 
            fitWidthCheckBox.AutoSize = True
            fitWidthCheckBox.Location = New System.Drawing.Point(3, 345)
            fitWidthCheckBox.Name = "fitWidthCheckBox"
            fitWidthCheckBox.Size = New System.Drawing.Size(403, 19)
            fitWidthCheckBox.TabIndex = 7
            fitWidthCheckBox.Text = "Larghezza adattata alle icone (nessuno spazio a destra dell'ultima icona)"
            fitWidthCheckBox.UseVisualStyleBackColor = True
            ' 
            ' fitHeightCheckBox
            ' 
            fitHeightCheckBox.AutoSize = True
            fitHeightCheckBox.Name = "fitHeightCheckBox"
            fitHeightCheckBox.Size = New System.Drawing.Size(403, 19)
            fitHeightCheckBox.TabIndex = 8
            fitHeightCheckBox.Text = "Altezza adattata alle icone (nessuno spazio sotto l'ultima riga)"
            fitHeightCheckBox.UseVisualStyleBackColor = True
            ' 
            ' folderMaxPanel
            ' 
            folderMaxPanel.AutoSize = True
            folderMaxPanel.Controls.Add(folderMaxLabel)
            folderMaxPanel.Controls.Add(folderMaxUpDown)
            folderMaxPanel.Location = New System.Drawing.Point(3, 370)
            folderMaxPanel.Name = "folderMaxPanel"
            folderMaxPanel.Size = New System.Drawing.Size(318, 29)
            folderMaxPanel.TabIndex = 8
            ' 
            ' folderMaxLabel
            ' 
            folderMaxLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            folderMaxLabel.AutoSize = True
            folderMaxLabel.Location = New System.Drawing.Point(0, 10)
            folderMaxLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            folderMaxLabel.Name = "folderMaxLabel"
            folderMaxLabel.Size = New System.Drawing.Size(226, 15)
            folderMaxLabel.TabIndex = 0
            folderMaxLabel.Text = "Elementi mostrati nei contenitori Cartella:"
            ' 
            ' folderMaxUpDown
            ' 
            folderMaxUpDown.Increment = New Decimal(New Integer() {10, 0, 0, 0})
            folderMaxUpDown.Location = New System.Drawing.Point(235, 3)
            folderMaxUpDown.Maximum = New Decimal(New Integer() {2000, 0, 0, 0})
            folderMaxUpDown.Minimum = New Decimal(New Integer() {10, 0, 0, 0})
            folderMaxUpDown.Name = "folderMaxUpDown"
            folderMaxUpDown.Size = New System.Drawing.Size(80, 23)
            folderMaxUpDown.TabIndex = 1
            folderMaxUpDown.Value = New Decimal(New Integer() {10, 0, 0, 0})
            ' 
            ' catalogHeader
            ' 
            catalogHeader.AutoSize = True
            catalogHeader.Font = New System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold)
            catalogHeader.Location = New System.Drawing.Point(0, 414)
            catalogHeader.Margin = New System.Windows.Forms.Padding(0, 12, 0, 4)
            catalogHeader.Name = "catalogHeader"
            catalogHeader.Size = New System.Drawing.Size(118, 15)
            catalogHeader.TabIndex = 10
            catalogHeader.Text = "Elenco collegamenti"
            ' 
            ' catalogButton
            ' 
            catalogButton.AutoSize = True
            catalogButton.Location = New System.Drawing.Point(3, 436)
            catalogButton.Name = "catalogButton"
            catalogButton.Size = New System.Drawing.Size(160, 28)
            catalogButton.TabIndex = 9
            catalogButton.Text = "Elenco collegamenti…"
            catalogButton.UseVisualStyleBackColor = True
            ' 
            ' catalogSourcePanel
            ' 
            catalogSourcePanel.AutoSize = True
            catalogSourcePanel.Controls.Add(catalogSourceLabel)
            catalogSourcePanel.Controls.Add(catalogSourceTextBox)
            catalogSourcePanel.Location = New System.Drawing.Point(3, 470)
            catalogSourcePanel.Name = "catalogSourcePanel"
            catalogSourcePanel.Size = New System.Drawing.Size(453, 29)
            catalogSourcePanel.TabIndex = 11
            ' 
            ' catalogSourceLabel
            ' 
            catalogSourceLabel.AutoSize = True
            catalogSourceLabel.Location = New System.Drawing.Point(0, 6)
            catalogSourceLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            catalogSourceLabel.Name = "catalogSourceLabel"
            catalogSourceLabel.Size = New System.Drawing.Size(101, 15)
            catalogSourceLabel.TabIndex = 0
            catalogSourceLabel.Text = "Elenco di base da:"
            ' 
            ' catalogSourceTextBox
            ' 
            catalogSourceTextBox.Location = New System.Drawing.Point(110, 3)
            catalogSourceTextBox.Name = "catalogSourceTextBox"
            catalogSourceTextBox.Size = New System.Drawing.Size(340, 23)
            catalogSourceTextBox.TabIndex = 1
            ' 
            ' catalogHttpLabel
            ' 
            catalogHttpLabel.AutoSize = True
            catalogHttpLabel.ForeColor = System.Drawing.Color.DarkOrange
            catalogHttpLabel.Location = New System.Drawing.Point(3, 502)
            catalogHttpLabel.Margin = New System.Windows.Forms.Padding(3, 0, 3, 3)
            catalogHttpLabel.Name = "catalogHttpLabel"
            catalogHttpLabel.Size = New System.Drawing.Size(219, 15)
            catalogHttpLabel.TabIndex = 12
            catalogHttpLabel.Text = "http:// non è cifrato: si consiglia https://"
            catalogHttpLabel.Visible = False
            ' 
            ' catalogUpdatePanel
            ' 
            catalogUpdatePanel.AutoSize = True
            catalogUpdatePanel.Controls.Add(catalogStartupCheckBox)
            catalogUpdatePanel.Controls.Add(catalogIntervalLabel)
            catalogUpdatePanel.Controls.Add(catalogIntervalComboBox)
            catalogUpdatePanel.Location = New System.Drawing.Point(3, 523)
            catalogUpdatePanel.Name = "catalogUpdatePanel"
            catalogUpdatePanel.Size = New System.Drawing.Size(414, 29)
            catalogUpdatePanel.TabIndex = 13
            ' 
            ' catalogStartupCheckBox
            ' 
            catalogStartupCheckBox.AutoSize = True
            catalogStartupCheckBox.Location = New System.Drawing.Point(3, 5)
            catalogStartupCheckBox.Margin = New System.Windows.Forms.Padding(3, 5, 12, 3)
            catalogStartupCheckBox.Name = "catalogStartupCheckBox"
            catalogStartupCheckBox.Size = New System.Drawing.Size(121, 19)
            catalogStartupCheckBox.TabIndex = 0
            catalogStartupCheckBox.Text = "Aggiorna all'avvio"
            catalogStartupCheckBox.UseVisualStyleBackColor = True
            ' 
            ' catalogIntervalLabel
            ' 
            catalogIntervalLabel.AutoSize = True
            catalogIntervalLabel.Location = New System.Drawing.Point(136, 6)
            catalogIntervalLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            catalogIntervalLabel.Name = "catalogIntervalLabel"
            catalogIntervalLabel.Size = New System.Drawing.Size(86, 15)
            catalogIntervalLabel.TabIndex = 1
            catalogIntervalLabel.Text = "Aggiorna ogni:"
            ' 
            ' catalogIntervalComboBox
            ' 
            catalogIntervalComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            catalogIntervalComboBox.FormattingEnabled = True
            catalogIntervalComboBox.Location = New System.Drawing.Point(231, 3)
            catalogIntervalComboBox.Name = "catalogIntervalComboBox"
            catalogIntervalComboBox.Size = New System.Drawing.Size(180, 23)
            catalogIntervalComboBox.TabIndex = 2
            ' 
            ' catalogStatusPanel
            ' 
            catalogStatusPanel.AutoSize = True
            catalogStatusPanel.Controls.Add(catalogUpdateButton)
            catalogStatusPanel.Controls.Add(catalogStatusLabel)
            catalogStatusPanel.Location = New System.Drawing.Point(3, 558)
            catalogStatusPanel.Name = "catalogStatusPanel"
            catalogStatusPanel.Size = New System.Drawing.Size(265, 34)
            catalogStatusPanel.TabIndex = 14
            ' 
            ' catalogUpdateButton
            ' 
            catalogUpdateButton.AutoSize = True
            catalogUpdateButton.Location = New System.Drawing.Point(3, 3)
            catalogUpdateButton.Name = "catalogUpdateButton"
            catalogUpdateButton.Size = New System.Drawing.Size(110, 28)
            catalogUpdateButton.TabIndex = 0
            catalogUpdateButton.Text = "Aggiorna ora"
            catalogUpdateButton.UseVisualStyleBackColor = True
            ' 
            ' catalogStatusLabel
            ' 
            catalogStatusLabel.AutoSize = True
            catalogStatusLabel.ForeColor = System.Drawing.SystemColors.GrayText
            catalogStatusLabel.Location = New System.Drawing.Point(122, 9)
            catalogStatusLabel.Margin = New System.Windows.Forms.Padding(6, 9, 3, 0)
            catalogStatusLabel.MaximumSize = New System.Drawing.Size(380, 0)
            catalogStatusLabel.Name = "catalogStatusLabel"
            catalogStatusLabel.Size = New System.Drawing.Size(140, 15)
            catalogStatusLabel.TabIndex = 1
            catalogStatusLabel.Text = "Ultimo aggiornamento: –"
            ' 
            ' tabSnapshots
            ' 
            tabSnapshots.AutoScroll = True
            tabSnapshots.Controls.Add(snapshotsPanel)
            tabSnapshots.Location = New System.Drawing.Point(4, 24)
            tabSnapshots.Name = "tabSnapshots"
            tabSnapshots.Padding = New System.Windows.Forms.Padding(10)
            tabSnapshots.Size = New System.Drawing.Size(592, 517)
            tabSnapshots.TabIndex = 2
            tabSnapshots.Text = "Istantanee"
            tabSnapshots.UseVisualStyleBackColor = True
            ' 
            ' snapshotsPanel
            ' 
            snapshotsPanel.AutoSize = True
            snapshotsPanel.ColumnCount = 1
            snapshotsPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            snapshotsPanel.Controls.Add(autoDelayPanel, 0, 0)
            snapshotsPanel.Controls.Add(autoKeepPanel, 0, 1)
            snapshotsPanel.Dock = System.Windows.Forms.DockStyle.Top
            snapshotsPanel.Location = New System.Drawing.Point(10, 10)
            snapshotsPanel.Name = "snapshotsPanel"
            snapshotsPanel.RowCount = 2
            snapshotsPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            snapshotsPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            snapshotsPanel.Size = New System.Drawing.Size(572, 70)
            snapshotsPanel.TabIndex = 0
            ' 
            ' autoDelayPanel
            ' 
            autoDelayPanel.AutoSize = True
            autoDelayPanel.Controls.Add(autoDelayLabel)
            autoDelayPanel.Controls.Add(autoDelayUpDown)
            autoDelayPanel.Location = New System.Drawing.Point(3, 3)
            autoDelayPanel.Name = "autoDelayPanel"
            autoDelayPanel.Size = New System.Drawing.Size(399, 29)
            autoDelayPanel.TabIndex = 0
            ' 
            ' autoDelayLabel
            ' 
            autoDelayLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            autoDelayLabel.AutoSize = True
            autoDelayLabel.Location = New System.Drawing.Point(0, 10)
            autoDelayLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            autoDelayLabel.Name = "autoDelayLabel"
            autoDelayLabel.Size = New System.Drawing.Size(307, 15)
            autoDelayLabel.TabIndex = 0
            autoDelayLabel.Text = "Salvataggio automatico dopo (secondi senza modifiche):"
            ' 
            ' autoDelayUpDown
            ' 
            autoDelayUpDown.Increment = New Decimal(New Integer() {5, 0, 0, 0})
            autoDelayUpDown.Location = New System.Drawing.Point(316, 3)
            autoDelayUpDown.Maximum = New Decimal(New Integer() {3600, 0, 0, 0})
            autoDelayUpDown.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
            autoDelayUpDown.Name = "autoDelayUpDown"
            autoDelayUpDown.Size = New System.Drawing.Size(80, 23)
            autoDelayUpDown.TabIndex = 1
            autoDelayUpDown.Value = New Decimal(New Integer() {5, 0, 0, 0})
            ' 
            ' autoKeepPanel
            ' 
            autoKeepPanel.AutoSize = True
            autoKeepPanel.Controls.Add(autoKeepLabel)
            autoKeepPanel.Controls.Add(autoKeepUpDown)
            autoKeepPanel.Location = New System.Drawing.Point(3, 38)
            autoKeepPanel.Name = "autoKeepPanel"
            autoKeepPanel.Size = New System.Drawing.Size(292, 29)
            autoKeepPanel.TabIndex = 1
            ' 
            ' autoKeepLabel
            ' 
            autoKeepLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            autoKeepLabel.AutoSize = True
            autoKeepLabel.Location = New System.Drawing.Point(0, 10)
            autoKeepLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            autoKeepLabel.Name = "autoKeepLabel"
            autoKeepLabel.Size = New System.Drawing.Size(200, 15)
            autoKeepLabel.TabIndex = 0
            autoKeepLabel.Text = "Salvataggi automatici da conservare:"
            ' 
            ' autoKeepUpDown
            ' 
            autoKeepUpDown.Location = New System.Drawing.Point(209, 3)
            autoKeepUpDown.Maximum = New Decimal(New Integer() {200, 0, 0, 0})
            autoKeepUpDown.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            autoKeepUpDown.Name = "autoKeepUpDown"
            autoKeepUpDown.Size = New System.Drawing.Size(80, 23)
            autoKeepUpDown.TabIndex = 1
            autoKeepUpDown.Value = New Decimal(New Integer() {1, 0, 0, 0})
            ' 
            ' tabAdvanced
            ' 
            tabAdvanced.AutoScroll = True
            tabAdvanced.Controls.Add(advancedPanel)
            tabAdvanced.Location = New System.Drawing.Point(4, 24)
            tabAdvanced.Name = "tabAdvanced"
            tabAdvanced.Padding = New System.Windows.Forms.Padding(10)
            tabAdvanced.Size = New System.Drawing.Size(592, 517)
            tabAdvanced.TabIndex = 3
            tabAdvanced.Text = "Avanzate"
            tabAdvanced.UseVisualStyleBackColor = True
            ' 
            ' advancedPanel
            ' 
            advancedPanel.AutoSize = True
            advancedPanel.ColumnCount = 1
            advancedPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            advancedPanel.Controls.Add(showHiddenPanel, 0, 0)
            advancedPanel.Controls.Add(restoreShowHiddenCheckBox, 0, 1)
            advancedPanel.Controls.Add(portableCheckBox, 0, 2)
            advancedPanel.Controls.Add(dataPathLabel, 0, 3)
            advancedPanel.Dock = System.Windows.Forms.DockStyle.Top
            advancedPanel.Location = New System.Drawing.Point(10, 10)
            advancedPanel.Name = "advancedPanel"
            advancedPanel.RowCount = 4
            advancedPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            advancedPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            advancedPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            advancedPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            advancedPanel.Size = New System.Drawing.Size(572, 104)
            advancedPanel.TabIndex = 0
            ' 
            ' showHiddenPanel
            ' 
            showHiddenPanel.AutoSize = True
            showHiddenPanel.Controls.Add(showHiddenLabel)
            showHiddenPanel.Controls.Add(showHiddenComboBox)
            showHiddenPanel.Location = New System.Drawing.Point(3, 3)
            showHiddenPanel.Name = "showHiddenPanel"
            showHiddenPanel.Size = New System.Drawing.Size(463, 29)
            showHiddenPanel.TabIndex = 0
            ' 
            ' showHiddenLabel
            ' 
            showHiddenLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
            showHiddenLabel.AutoSize = True
            showHiddenLabel.Location = New System.Drawing.Point(0, 10)
            showHiddenLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            showHiddenLabel.Name = "showHiddenLabel"
            showHiddenLabel.Size = New System.Drawing.Size(191, 15)
            showHiddenLabel.TabIndex = 0
            showHiddenLabel.Text = """Elementi nascosti"" attivo all'avvio:"
            ' 
            ' showHiddenComboBox
            ' 
            showHiddenComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            showHiddenComboBox.FormattingEnabled = True
            showHiddenComboBox.Location = New System.Drawing.Point(200, 3)
            showHiddenComboBox.Name = "showHiddenComboBox"
            showHiddenComboBox.Size = New System.Drawing.Size(260, 23)
            showHiddenComboBox.TabIndex = 1
            ' 
            ' restoreShowHiddenCheckBox
            ' 
            restoreShowHiddenCheckBox.AutoSize = True
            restoreShowHiddenCheckBox.Location = New System.Drawing.Point(3, 38)
            restoreShowHiddenCheckBox.Name = "restoreShowHiddenCheckBox"
            restoreShowHiddenCheckBox.Size = New System.Drawing.Size(411, 19)
            restoreShowHiddenCheckBox.TabIndex = 1
            restoreShowHiddenCheckBox.Text = "Riattiva ""Elementi nascosti"" alla chiusura, se l'ha disattivato il programma"
            restoreShowHiddenCheckBox.UseVisualStyleBackColor = True
            ' 
            ' portableCheckBox
            ' 
            portableCheckBox.AutoSize = True
            portableCheckBox.Location = New System.Drawing.Point(3, 63)
            portableCheckBox.Name = "portableCheckBox"
            portableCheckBox.Size = New System.Drawing.Size(275, 19)
            portableCheckBox.TabIndex = 2
            portableCheckBox.Text = "Cartella dati nella cartella del programma (Dati)"
            portableCheckBox.UseVisualStyleBackColor = True
            ' 
            ' dataPathLabel
            ' 
            dataPathLabel.AutoSize = True
            dataPathLabel.ForeColor = System.Drawing.SystemColors.GrayText
            dataPathLabel.Location = New System.Drawing.Point(18, 85)
            dataPathLabel.Margin = New System.Windows.Forms.Padding(18, 0, 0, 4)
            dataPathLabel.MaximumSize = New System.Drawing.Size(500, 0)
            dataPathLabel.Name = "dataPathLabel"
            dataPathLabel.Size = New System.Drawing.Size(124, 15)
            dataPathLabel.TabIndex = 3
            dataPathLabel.Text = "Cartella dati attuale: …"
            ' 
            ' buttonsPanel
            ' 
            buttonsPanel.AutoSize = True
            buttonsPanel.Controls.Add(buttonCancel)
            buttonsPanel.Controls.Add(buttonOk)
            buttonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom
            buttonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            buttonsPanel.Location = New System.Drawing.Point(12, 582)
            buttonsPanel.Name = "buttonsPanel"
            buttonsPanel.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            buttonsPanel.Size = New System.Drawing.Size(600, 39)
            buttonsPanel.TabIndex = 1
            ' 
            ' buttonCancel
            ' 
            buttonCancel.AutoSize = True
            buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            buttonCancel.Location = New System.Drawing.Point(522, 11)
            buttonCancel.Name = "buttonCancel"
            buttonCancel.Size = New System.Drawing.Size(75, 25)
            buttonCancel.TabIndex = 1
            buttonCancel.Text = "Annulla"
            buttonCancel.UseVisualStyleBackColor = True
            ' 
            ' buttonOk
            ' 
            buttonOk.AutoSize = True
            buttonOk.DialogResult = System.Windows.Forms.DialogResult.OK
            buttonOk.Location = New System.Drawing.Point(441, 11)
            buttonOk.Name = "buttonOk"
            buttonOk.Size = New System.Drawing.Size(75, 25)
            buttonOk.TabIndex = 0
            buttonOk.Text = "OK"
            buttonOk.UseVisualStyleBackColor = True
            ' 
            ' SettingsForm
            ' 
            AcceptButton = buttonOk
            AutoScaleDimensions = New System.Drawing.SizeF(96F, 96F)
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            CancelButton = buttonCancel
            ClientSize = New System.Drawing.Size(624, 633)
            Controls.Add(tabs)
            Controls.Add(buttonsPanel)
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            Name = "SettingsForm"
            Padding = New System.Windows.Forms.Padding(12)
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Text = "Fence Alternative VB – Impostazioni"
            TopMost = True
            tabs.ResumeLayout(False)
            tabGeneral.ResumeLayout(False)
            tabGeneral.PerformLayout()
            generalPanel.ResumeLayout(False)
            generalPanel.PerformLayout()
            languagePanel.ResumeLayout(False)
            languagePanel.PerformLayout()
            tabFences.ResumeLayout(False)
            tabFences.PerformLayout()
            fencesPanel.ResumeLayout(False)
            fencesPanel.PerformLayout()
            newFilesPanel.ResumeLayout(False)
            newFilesPanel.PerformLayout()
            gridPanel.ResumeLayout(False)
            gridPanel.PerformLayout()
            CType(gridUpDown, System.ComponentModel.ISupportInitialize).EndInit()
            colorsGrid.ResumeLayout(False)
            colorsGrid.PerformLayout()
            opacityPanel.ResumeLayout(False)
            opacityPanel.PerformLayout()
            CType(opacityUpDown, System.ComponentModel.ISupportInitialize).EndInit()
            fontsGrid.ResumeLayout(False)
            fontsGrid.PerformLayout()
            folderMaxPanel.ResumeLayout(False)
            folderMaxPanel.PerformLayout()
            CType(folderMaxUpDown, System.ComponentModel.ISupportInitialize).EndInit()
            catalogSourcePanel.ResumeLayout(False)
            catalogSourcePanel.PerformLayout()
            catalogUpdatePanel.ResumeLayout(False)
            catalogUpdatePanel.PerformLayout()
            catalogStatusPanel.ResumeLayout(False)
            catalogStatusPanel.PerformLayout()
            tabSnapshots.ResumeLayout(False)
            tabSnapshots.PerformLayout()
            snapshotsPanel.ResumeLayout(False)
            snapshotsPanel.PerformLayout()
            autoDelayPanel.ResumeLayout(False)
            autoDelayPanel.PerformLayout()
            CType(autoDelayUpDown, System.ComponentModel.ISupportInitialize).EndInit()
            autoKeepPanel.ResumeLayout(False)
            autoKeepPanel.PerformLayout()
            CType(autoKeepUpDown, System.ComponentModel.ISupportInitialize).EndInit()
            tabAdvanced.ResumeLayout(False)
            tabAdvanced.PerformLayout()
            advancedPanel.ResumeLayout(False)
            advancedPanel.PerformLayout()
            showHiddenPanel.ResumeLayout(False)
            showHiddenPanel.PerformLayout()
            buttonsPanel.ResumeLayout(False)
            buttonsPanel.PerformLayout()
            ResumeLayout(False)
            PerformLayout()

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
        Friend WithEvents fitHeightCheckBox As System.Windows.Forms.CheckBox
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
