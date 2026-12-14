Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports FenceAlternative.Fences
Imports FenceAlternative.Localization
Imports FenceAlternative.Model
Imports FenceAlternative.Util

Namespace UI

    ''' <summary>Impostazioni generali.</summary>
    ''' <remarks>Controlli e disposizione in SettingsForm.Designer.vb (modificabile con l'editor grafico).</remarks>
    Friend NotInheritable Class SettingsForm

        Private ReadOnly _languageCodes As New List(Of String)()
        Private ReadOnly _newFilesFences As New List(Of Fence)()
        Private _chosen As Color
        Private _chosenTitle As Color
        Private _chosenLabel As Color

        Public Sub New(s As AppSettings, fences As IReadOnlyList(Of Fence), newFilesFence As Fence)
            InitializeComponent()
            ApplyTexts()
            Icon = AppIcon.Get(SystemInformation.SmallIconSize)

            doubleClickCheckBox.Checked = s.DoubleClickToHide
            drawFenceCheckBox.Checked = s.DrawToCreateFence
            restoreLooseCheckBox.Checked = s.RestoreLooseIconsAtStartup
            _chosen = Color.FromArgb(s.DefaultColorArgb)
            defaultColorButton.BackColor = _chosen
            defaultColorButton.ForeColor = If(_chosen.GetBrightness() < 0.5F, Color.White, Color.Black)
            opacityUpDown.Value = CDec(Math.Clamp(Math.Round(s.DefaultOpacity * 100), 5.0, 100.0))

            ' i pulsanti dei colori del testo mostrano il testo nel colore scelto, sul colore di sfondo predefinito
            _chosenTitle = Color.FromArgb(s.DefaultTitleColorArgb)
            _chosenLabel = Color.FromArgb(s.DefaultLabelColorArgb)
            titleColorButton.BackColor = _chosen
            titleColorButton.ForeColor = _chosenTitle
            labelColorButton.BackColor = _chosen
            labelColorButton.ForeColor = _chosenLabel

            ' lingua: automatica (Windows) oppure una di quelle disponibili
            languageComboBox.Items.Add(L.T("menu.languageAuto"))
            _languageCodes.Add(L.Auto)
            For Each lang In L.Available()
                languageComboBox.Items.Add(lang.Name)
                _languageCodes.Add(lang.Code)
            Next
            Dim li As Integer = _languageCodes.FindIndex(Function(c) String.Equals(c, If(s.Language, ""), StringComparison.OrdinalIgnoreCase))
            languageComboBox.SelectedIndex = If(li < 0, 0, li)

            ' avvio con Windows e cartella dati
            autostartCheckBox.Checked = Autostart.IsEnabled
            trayVisibleCheckBox.Checked = s.TrayIconAlwaysVisible
            desktopMenuCheckBox.Checked = s.DesktopMenuEnabled
            portableCheckBox.Checked = AppPaths.IsPortable
            dataPathLabel.Text = L.F("settings.dataPathNow", AppPaths.DataDir)

            ' elenco collegamenti di base
            catalogSourceTextBox.Text = If(s.CatalogSourcePath, "")
            catalogStartupCheckBox.Checked = s.CatalogUpdateAtStartup
            Dim ci = Array.IndexOf(CatalogIntervals, s.CatalogUpdateHours)
            catalogIntervalComboBox.SelectedIndex = If(ci < 0, Array.IndexOf(CatalogIntervals, 24), ci)
            ShowCatalogStatus(s.CatalogLastResult)
            UpdateCatalogControls()

            ' contenitore che riceve i nuovi file del desktop
            newFilesComboBox.Items.Add(L.T("settings.newFilesNone"))
            _newFilesFences.Add(Nothing)
            For Each f In fences.Where(Function(x) x.IsDesktop) ' i contenitori di collegamenti non ricevono i nuovi file
                newFilesComboBox.Items.Add(f.Title)
                _newFilesFences.Add(f)
            Next
            Dim nf As Integer = If(newFilesFence Is Nothing, 0, _newFilesFences.IndexOf(newFilesFence))
            newFilesComboBox.SelectedIndex = If(nf < 0, 0, nf)

            _titleFont = New FontSpec(s.DefaultTitleFontFamily, Fence.ClampTitleFontSize(s.DefaultTitleFontSize), s.DefaultTitleFontStyle)
            _labelFont = New FontSpec(s.DefaultLabelFontFamily, Fence.ClampFontSize(s.DefaultLabelFontSize), s.DefaultLabelFontStyle)
            FontChooser.ShowOn(titleFontButton, _titleFont)
            FontChooser.ShowOn(labelFontButton, _labelFont)
            folderMaxUpDown.Value = FolderItems.ClampMaxItems(s.DefaultFolderMaxItems)
            fitWidthCheckBox.Checked = s.DefaultFitWidth
            fitHeightCheckBox.Checked = s.DefaultFitHeight
            gridUpDown.Value = Math.Clamp(s.GridSize, 0, 200)
            gridSnapSizeCheckBox.Checked = s.GridSnapSize
            autoDelayUpDown.Value = Math.Clamp(s.AutoSnapshotDelaySeconds, 5, 3600)
            autoKeepUpDown.Value = Math.Clamp(s.AutoSnapshotKeep, 1, 200)

            showHiddenComboBox.Items.AddRange(New Object() {L.T("settings.showHiddenAsk"), L.T("settings.showHiddenDisable"), L.T("settings.showHiddenKeep")})
            showHiddenComboBox.SelectedIndex = Math.Clamp(s.ShowHiddenAtStartup, 0, 2)
            restoreShowHiddenCheckBox.Checked = s.RestoreShowHiddenOnExit
        End Sub

        ''' <summary>Testi nella lingua scelta (quelli nell'editor grafico sono solo di prova).</summary>
        Private Sub ApplyTexts()
            Text = L.T("settings.title")
            tabGeneral.Text = L.T("settings.tabGeneral")
            tabFences.Text = L.T("settings.tabFences")
            tabSnapshots.Text = L.T("settings.tabSnapshots")
            tabAdvanced.Text = L.T("settings.tabAdvanced")
            newFencesHeader.Text = L.T("settings.newFencesHeader")
            titleFontLabel.Text = L.T("font.title")
            labelFontLabel.Text = L.T("font.labels")
            folderMaxLabel.Text = L.T("settings.defaultFolderMaxItems")
            catalogButton.Text = L.T("menu.catalog")
            catalogHeader.Text = L.T("settings.catalogHeader")
            catalogSourceLabel.Text = L.T("settings.catalogSource")
            catalogHttpLabel.Text = L.T("settings.catalogHttpWarning")
            catalogStartupCheckBox.Text = L.T("settings.catalogAtStartup")
            catalogIntervalLabel.Text = L.T("settings.catalogInterval")
            catalogUpdateButton.Text = L.T("catalog.updateNow")
            catalogIntervalComboBox.Items.Clear()
            For Each h In CatalogIntervals
                catalogIntervalComboBox.Items.Add(If(h = 0, L.T("settings.catalogIntervalNever"),
                                                     If(h < 24, L.F("settings.catalogIntervalHours", h), L.F("settings.catalogIntervalDays", h \ 24))))
            Next
            fitWidthCheckBox.Text = L.T("fenceSettings.fitWidth")
            fitHeightCheckBox.Text = L.T("fenceSettings.fitHeight")
            languageLabel.Text = L.T("settings.language")
            autostartCheckBox.Text = L.T("settings.autostart")
            trayVisibleCheckBox.Text = L.T("settings.trayAlwaysVisible")
            desktopMenuCheckBox.Text = L.T("settings.desktopMenu")
            portableCheckBox.Text = L.T("settings.portableData")
            newFilesLabel.Text = L.T("settings.newFilesFence")
            doubleClickCheckBox.Text = L.T("settings.doubleClick")
            drawFenceCheckBox.Text = L.T("settings.drawFence")
            restoreLooseCheckBox.Text = L.T("settings.restoreLoose")
            defaultColorLabel.Text = L.T("fenceSettings.colorBackground")
            titleColorLabel.Text = L.T("fenceSettings.colorTitle")
            labelColorLabel.Text = L.T("fenceSettings.colorLabels")
            defaultColorButton.Text = L.T("fenceSettings.change")
            titleColorButton.Text = L.T("fenceSettings.sample")
            labelColorButton.Text = L.T("fenceSettings.sample")
            opacityLabel.Text = L.T("fenceSettings.opacity")
            gridLabel.Text = L.T("settings.gridSize")
            gridSnapSizeCheckBox.Text = L.T("settings.gridSnapSize")
            autoDelayLabel.Text = L.T("settings.autoDelay")
            autoKeepLabel.Text = L.T("settings.autoKeep")
            showHiddenLabel.Text = L.T("settings.showHiddenStartup")
            restoreShowHiddenCheckBox.Text = L.T("settings.restoreShowHidden")
            buttonOk.Text = L.T("common.ok")
            buttonCancel.Text = L.T("common.cancel")
        End Sub

        Private Sub defaultColorButton_Click(sender As Object, e As EventArgs) Handles defaultColorButton.Click
            Using cd As New ColorDialog With {.Color = _chosen, .FullOpen = True}
                If cd.ShowDialog(Me) = DialogResult.OK Then
                    _chosen = cd.Color
                    labelColorButton.BackColor = _chosen
                    titleColorButton.BackColor = _chosen
                    defaultColorButton.BackColor = _chosen
                    defaultColorButton.ForeColor = If(_chosen.GetBrightness() < 0.5F, Color.White, Color.Black)
                End If
            End Using
        End Sub

        Private Sub titleColorButton_Click(sender As Object, e As EventArgs) Handles titleColorButton.Click
            Using cd As New ColorDialog With {.Color = _chosenTitle, .FullOpen = True}
                If cd.ShowDialog(Me) = DialogResult.OK Then
                    _chosenTitle = cd.Color
                    titleColorButton.ForeColor = cd.Color
                End If
            End Using
        End Sub

        Private Sub labelColorButton_Click(sender As Object, e As EventArgs) Handles labelColorButton.Click
            Using cd As New ColorDialog With {.Color = _chosenLabel, .FullOpen = True}
                If cd.ShowDialog(Me) = DialogResult.OK Then
                    _chosenLabel = cd.Color
                    labelColorButton.ForeColor = cd.Color
                End If
            End Using
        End Sub

        Private Sub opacityQuick_Click(sender As Object, e As EventArgs) Handles opacity15Button.Click, opacity25Button.Click, opacity35Button.Click,
                opacity50Button.Click, opacity65Button.Click, opacity80Button.Click, opacity100Button.Click
            Dim pct As Integer
            If Integer.TryParse(DirectCast(sender, Button).Text, pct) Then opacityUpDown.Value = Math.Clamp(pct, 5, 100)
        End Sub

        Public ReadOnly Property DrawToCreateFence As Boolean
            Get
                Return drawFenceCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property DoubleClickToHide As Boolean
            Get
                Return doubleClickCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property RestoreLoose As Boolean
            Get
                Return restoreLooseCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property DefaultColor As Color
            Get
                Return _chosen
            End Get
        End Property

        Public ReadOnly Property Language As String
            Get
                Return If(languageComboBox.SelectedIndex >= 0, _languageCodes(languageComboBox.SelectedIndex), L.Auto)
            End Get
        End Property

        Public ReadOnly Property ShowHiddenAtStartup As Integer
            Get
                Return showHiddenComboBox.SelectedIndex
            End Get
        End Property

        Public ReadOnly Property RestoreShowHiddenOnExit As Boolean
            Get
                Return restoreShowHiddenCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property DefaultTitleColor As Color
            Get
                Return _chosenTitle
            End Get
        End Property

        Public ReadOnly Property DefaultLabelColor As Color
            Get
                Return _chosenLabel
            End Get
        End Property

        Public ReadOnly Property DefaultOpacity As Double
            Get
                Return CDbl(opacityUpDown.Value) / 100.0
            End Get
        End Property

        ''' <summary>Numero massimo di elementi per i nuovi contenitori Cartella.</summary>
        Public ReadOnly Property DefaultFolderMaxItems As Integer
            Get
                Return CInt(folderMaxUpDown.Value)
            End Get
        End Property

        ''' <summary>Caratteri predefiniti dei nuovi contenitori (titolo e nomi delle icone).</summary>
        Public ReadOnly Property DefaultTitleFont As FontSpec
            Get
                Return _titleFont.Clone()
            End Get
        End Property

        Public ReadOnly Property DefaultLabelFont As FontSpec
            Get
                Return _labelFont.Clone()
            End Get
        End Property

        Private _titleFont As New FontSpec(FontSpec.DefaultFamily, FontSpec.DefaultTitleSize, FontSpec.DefaultTitleStyle)
        Private _labelFont As New FontSpec(FontSpec.DefaultFamily, 9.0, 0)

        Private Sub titleFontButton_Click(sender As Object, e As EventArgs) Handles titleFontButton.Click
            Dim spec = FontChooser.Pick(Me, _titleFont, 7, 20)
            If spec Is Nothing Then Return
            _titleFont = spec
            FontChooser.ShowOn(titleFontButton, _titleFont)
        End Sub

        Private Sub labelFontButton_Click(sender As Object, e As EventArgs) Handles labelFontButton.Click
            Dim spec = FontChooser.Pick(Me, _labelFont, 7, 16)
            If spec Is Nothing Then Return
            _labelFont = spec
            FontChooser.ShowOn(labelFontButton, _labelFont)
        End Sub

        Public ReadOnly Property DefaultFitWidth As Boolean
            Get
                Return fitWidthCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property DefaultFitHeight As Boolean
            Get
                Return fitHeightCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property GridSize As Integer
            Get
                Return CInt(Math.Truncate(gridUpDown.Value))
            End Get
        End Property

        Public ReadOnly Property GridSnapSize As Boolean
            Get
                Return gridSnapSizeCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property AutoSnapshotDelaySeconds As Integer
            Get
                Return CInt(Math.Truncate(autoDelayUpDown.Value))
            End Get
        End Property

        Public ReadOnly Property AutoSnapshotKeep As Integer
            Get
                Return CInt(Math.Truncate(autoKeepUpDown.Value))
            End Get
        End Property

        Public ReadOnly Property StartWithWindows As Boolean
            Get
                Return autostartCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property TrayIconAlwaysVisible As Boolean
            Get
                Return trayVisibleCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property DesktopMenuEnabled As Boolean
            Get
                Return desktopMenuCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property PortableData As Boolean
            Get
                Return portableCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property NewFilesFence As Fence
            Get
                Return If(newFilesComboBox.SelectedIndex >= 0, _newFilesFences(newFilesComboBox.SelectedIndex), Nothing)
            End Get
        End Property

        ''' <summary>Apre la finestra "Elenco collegamenti" (pulsante nella scheda Contenitori); impostata da chi apre la finestra.</summary>
        Public Property OpenCatalog As Action

        Private Sub catalogButton_Click(sender As Object, e As EventArgs) Handles catalogButton.Click
            OpenCatalog?.Invoke()
        End Sub

        ' ---------------------------------------------------------------- Elenco collegamenti di base

        ''' <summary>Intervalli di aggiornamento proposti, in ore (0 = solo all'avvio o a mano).</summary>
        Private Shared ReadOnly CatalogIntervals As Integer() = {0, 1, 4, 8, 24, 168}

        ''' <summary>"Aggiorna ora": scarica l'elenco dal percorso scritto qui e restituisce il testo dell'esito.</summary>
        Public Property UpdateCatalogNow As Func(Of IWin32Window, String, Task(Of String))

        Public ReadOnly Property CatalogSource As String
            Get
                Return catalogSourceTextBox.Text.Trim()
            End Get
        End Property

        Public ReadOnly Property CatalogUpdateAtStartup As Boolean
            Get
                Return catalogStartupCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property CatalogUpdateHours As Integer
            Get
                Return CatalogIntervals(Math.Max(0, catalogIntervalComboBox.SelectedIndex))
            End Get
        End Property

        Private Sub ShowCatalogStatus(status As String)
            catalogStatusLabel.Text = If(String.IsNullOrEmpty(status), L.T("settings.catalogNeverUpdated"), status)
        End Sub

        Private Sub UpdateCatalogControls()
            Dim hasSource = CatalogSource.Length > 0
            catalogUpdateButton.Enabled = hasSource AndAlso UpdateCatalogNow IsNot Nothing
            catalogStartupCheckBox.Enabled = hasSource
            catalogIntervalComboBox.Enabled = hasSource
            catalogHttpLabel.Visible = RemoteFile.IsPlainHttp(CatalogSource)
        End Sub

        Private Sub catalogSourceTextBox_TextChanged(sender As Object, e As EventArgs) Handles catalogSourceTextBox.TextChanged
            UpdateCatalogControls()
        End Sub

        Private Sub SettingsForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
            UpdateCatalogControls() ' UpdateCatalogNow viene impostato dopo il costruttore
        End Sub

        Private Async Sub catalogUpdateButton_Click(sender As Object, e As EventArgs) Handles catalogUpdateButton.Click
            If UpdateCatalogNow Is Nothing OrElse CatalogSource.Length = 0 Then Return
            catalogUpdateButton.Enabled = False
            catalogStatusLabel.Text = L.T("settings.catalogUpdating")
            Try
                Dim status = Await UpdateCatalogNow(Me, CatalogSource)
                If Not IsDisposed Then ShowCatalogStatus(status)
            Finally
                If Not IsDisposed Then UpdateCatalogControls()
            End Try
        End Sub

    End Class

End Namespace
