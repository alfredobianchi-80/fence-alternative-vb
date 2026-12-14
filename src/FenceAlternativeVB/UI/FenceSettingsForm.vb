Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports FenceAlternative.Fences
Imports FenceAlternative.Localization
Imports FenceAlternative.Model
Imports FenceAlternative.Util

Namespace UI

    ''' <summary>
    ''' "Configura contenitore": titolo, colori, opacità, testo delle icone, larghezza adattata, visibilità,
    ''' nuovi file e blocchi di un singolo contenitore. La finestra raccoglie solo le scelte: le applica
    ''' TrayApp (con OK oppure con Applica, che lascia la finestra aperta).
    ''' </summary>
    ''' <remarks>Controlli e disposizione in FenceSettingsForm.Designer.vb (modificabile con l'editor grafico).</remarks>
    Friend NotInheritable Class FenceSettingsForm

        ''' <summary>L'utente ha premuto "Applica": le scelte vanno applicate subito, la finestra resta aperta.</summary>
        Public Event ApplyRequested As Action

        Private ReadOnly _defaults As AppSettings
        Private _background As Color
        Private _titleColor As Color
        Private _labelColor As Color

        ' blocchi da ripristinare togliendo il congelamento (come fa il programma con "Congela il contenuto")
        Private _lockPositionUnfrozen As Boolean
        Private _lockSizeUnfrozen As Boolean
        Private _loading As Boolean

        Public Sub New(f As Fence, defaults As AppSettings)
            InitializeComponent()
            ApplyTexts()
            Icon = AppIcon.Get(SystemInformation.SmallIconSize)
            _defaults = defaults

            ' tipo nel titolo della finestra (fisso dalla creazione); solo i contenitori del desktop ricevono i nuovi file
            Text = L.T("fenceSettings.title") & " – " & L.T(If(f.IsDesktop, "fenceKind.desktop", If(f.IsLinks, "fenceKind.links", "fenceKind.folder")))
            receivesNewFilesCheckBox.Visible = f.IsDesktop
            ' cartella: scelta della cartella, ordinamento e filtro; niente congelamento (è già in sola visualizzazione)
            _isFolder = f.IsFolder
            folderHeader.Visible = f.IsFolder
            folderPanel.Visible = f.IsFolder
            folderOptionsPanel.Visible = f.IsFolder
            frozenCheckBox.Visible = Not f.IsFolder
            folderTextBox.Text = f.FolderPath
            folderSortComboBox.SelectedIndex = Math.Max(0, Array.IndexOf(SortOrder, Math.Clamp(f.FolderSort, 0, FolderItems.MaxSort)))
            folderViewComboBox.SelectedIndex = Math.Clamp(f.FolderView, 0, 1)
            folderFilterTextBox.Text = f.FolderFilter
            folderLimitPanel.Visible = f.IsFolder
            folderMaxUpDown.Value = FolderItems.ClampMaxItems(f.FolderMaxItems)

            _loading = True
            titleTextBox.Text = f.Title
            _background = f.Color
            _titleColor = f.TitleColor
            _labelColor = f.LabelColor
            UpdateColorButtons()
            opacityUpDown.Value = CDec(Math.Clamp(Math.Round(f.Opacity * 100), 5.0, 100.0))
            _titleFont = f.TitleFont.Clone()
            _labelFont = f.LabelFont.Clone()
            UpdateFontButtons()
            fitWidthCheckBox.Checked = f.FitWidth
            fitHeightCheckBox.Checked = f.FitHeight
            alwaysVisibleCheckBox.Checked = f.AlwaysVisible
            receivesNewFilesCheckBox.Checked = f.ReceivesNewFiles
            frozenCheckBox.Checked = f.Frozen
            lockPositionCheckBox.Checked = f.LockPosition
            lockSizeCheckBox.Checked = f.LockSize
            _lockPositionUnfrozen = If(f.Frozen, f.LockPositionBeforeFreeze.GetValueOrDefault(f.LockPosition), f.LockPosition)
            _lockSizeUnfrozen = If(f.Frozen, f.LockSizeBeforeFreeze.GetValueOrDefault(f.LockSize), f.LockSize)
            _loading = False
        End Sub

        ''' <summary>Testi nella lingua scelta (quelli nell'editor grafico sono solo di prova).</summary>
        Private Sub ApplyTexts()
            Text = L.T("fenceSettings.title")
            titleLabel.Text = L.T("fenceSettings.name")
            appearanceHeader.Text = L.T("fenceSettings.appearance")
            backgroundColorLabel.Text = L.T("fenceSettings.colorBackground")
            titleColorLabel.Text = L.T("fenceSettings.colorTitle")
            labelColorLabel.Text = L.T("fenceSettings.colorLabels")
            backgroundColorButton.Text = L.T("fenceSettings.change")
            titleColorButton.Text = L.T("fenceSettings.sample")
            labelColorButton.Text = L.T("fenceSettings.sample")
            resetColorsButton.Text = L.T("fence.colorsReset")
            resetAppearanceButton.Text = L.T("fenceSettings.resetAll")
            opacityLabel.Text = L.T("fenceSettings.opacity")
            titleFontLabel.Text = L.T("font.title")
            labelFontLabel.Text = L.T("font.labels")
            fitWidthCheckBox.Text = L.T("fenceSettings.fitWidth")
            fitHeightCheckBox.Text = L.T("fenceSettings.fitHeight")
            behaviorHeader.Text = L.T("fenceSettings.behavior")
            folderHeader.Text = L.T("folder.header")
            folderLabel.Text = L.T("folder.path")
            folderBrowseButton.Text = L.T("linkItem.browse")
            folderSortLabel.Text = L.T("folder.sort")
            folderSortComboBox.Items.Clear()
            folderSortComboBox.Items.AddRange(New Object() {L.T("fence.sortName"), L.T("fence.sortNameDesc"), L.T("fence.sortDateNewest"), L.T("fence.sortDateOldest"),
                                                            L.T("fence.sortModifiedNewest"), L.T("fence.sortModifiedOldest"), L.T("fence.sortType")})
            folderViewLabel.Text = L.T("folder.view")
            folderViewComboBox.Items.Clear()
            folderViewComboBox.Items.AddRange(New Object() {L.T("fence.viewIcons"), L.T("fence.viewDetails")})
            folderFilterLabel.Text = L.T("folder.filter")
            folderMaxLabel.Text = L.T("folder.maxItems")
            alwaysVisibleCheckBox.Text = L.T("fence.alwaysVisible")
            receivesNewFilesCheckBox.Text = L.T("fence.receivesNewFiles")
            locksHeader.Text = L.T("fenceSettings.locks")
            frozenCheckBox.Text = L.T("fence.frozen")
            lockPositionCheckBox.Text = L.T("fence.lockPosition")
            lockSizeCheckBox.Text = L.T("fence.lockSize")
            buttonOk.Text = L.T("common.ok")
            buttonCancel.Text = L.T("common.cancel")
            buttonApply.Text = L.T("fenceSettings.apply")
        End Sub

        ''' <summary>I pulsanti mostrano i colori scelti: sfondo del contenitore e testo nel suo colore.</summary>
        Private Sub UpdateColorButtons()
            backgroundColorButton.BackColor = _background
            backgroundColorButton.ForeColor = If(_background.GetBrightness() < 0.5F, Color.White, Color.Black)
            titleColorButton.BackColor = _background
            titleColorButton.ForeColor = _titleColor
            labelColorButton.BackColor = _background
            labelColorButton.ForeColor = _labelColor
        End Sub

        Private Shared Function PickColor(owner As IWin32Window, current As Color, ByRef chosen As Color) As Boolean
            Using cd As New ColorDialog With {.Color = current, .FullOpen = True}
                If cd.ShowDialog(owner) <> DialogResult.OK Then Return False
                chosen = cd.Color
                Return True
            End Using
        End Function

        Private Sub backgroundColorButton_Click(sender As Object, e As EventArgs) Handles backgroundColorButton.Click
            If PickColor(Me, _background, _background) Then UpdateColorButtons()
        End Sub

        Private Sub titleColorButton_Click(sender As Object, e As EventArgs) Handles titleColorButton.Click
            If PickColor(Me, _titleColor, _titleColor) Then UpdateColorButtons()
        End Sub

        Private Sub labelColorButton_Click(sender As Object, e As EventArgs) Handles labelColorButton.Click
            If PickColor(Me, _labelColor, _labelColor) Then UpdateColorButtons()
        End Sub

        Private Sub resetColorsButton_Click(sender As Object, e As EventArgs) Handles resetColorsButton.Click
            _background = Color.FromArgb(_defaults.DefaultColorArgb)
            _titleColor = Color.FromArgb(_defaults.DefaultTitleColorArgb)
            _labelColor = Color.FromArgb(_defaults.DefaultLabelColorArgb)
            UpdateColorButtons()
        End Sub

        ''' <summary>Riporta ai valori predefiniti delle Impostazioni colori, opacità, dimensione del testo e larghezza adattata.</summary>
        Private Sub resetAppearanceButton_Click(sender As Object, e As EventArgs) Handles resetAppearanceButton.Click
            resetColorsButton_Click(sender, e)
            opacityUpDown.Value = CDec(Math.Clamp(Math.Round(_defaults.DefaultOpacity * 100), 5.0, 100.0))
            _titleFont = New FontSpec(_defaults.DefaultTitleFontFamily, Fence.ClampTitleFontSize(_defaults.DefaultTitleFontSize), _defaults.DefaultTitleFontStyle)
            _labelFont = New FontSpec(_defaults.DefaultLabelFontFamily, Fence.ClampFontSize(_defaults.DefaultLabelFontSize), _defaults.DefaultLabelFontStyle)
            UpdateFontButtons()
            fitWidthCheckBox.Checked = _defaults.DefaultFitWidth
            fitHeightCheckBox.Checked = _defaults.DefaultFitHeight
        End Sub

        ''' <summary>Pulsanti delle percentuali: un clic imposta l'opacità (il valore è il testo del pulsante).</summary>
        Private Sub opacityQuick_Click(sender As Object, e As EventArgs) Handles opacity15Button.Click, opacity25Button.Click, opacity35Button.Click,
                opacity50Button.Click, opacity65Button.Click, opacity80Button.Click, opacity100Button.Click
            Dim pct As Integer
            If Integer.TryParse(DirectCast(sender, Button).Text, pct) Then opacityUpDown.Value = Math.Clamp(pct, 5, 100)
        End Sub

        ''' <summary>Congelando si bloccano anche posizione e dimensione; scongelando tornano come prima.</summary>
        Private Sub frozenCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles frozenCheckBox.CheckedChanged
            If _loading Then Return
            If frozenCheckBox.Checked Then
                _lockPositionUnfrozen = lockPositionCheckBox.Checked
                _lockSizeUnfrozen = lockSizeCheckBox.Checked
                lockPositionCheckBox.Checked = True
                lockSizeCheckBox.Checked = True
            Else
                lockPositionCheckBox.Checked = _lockPositionUnfrozen
                lockSizeCheckBox.Checked = _lockSizeUnfrozen
            End If
        End Sub

        Private Sub buttonApply_Click(sender As Object, e As EventArgs) Handles buttonApply.Click
            If Not FolderIsValid() Then Return
            RaiseEvent ApplyRequested()
        End Sub

        ' ---------------------------------------------------------------- Scelte

        ''' <summary>Titolo scritto (null se vuoto: il titolo resta quello di prima).</summary>
        Private _isFolder As Boolean

        Private Sub FenceSettingsForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
            If DialogResult = DialogResult.OK AndAlso Not FolderIsValid() Then e.Cancel = True
        End Sub

        ''' <summary>Contenitori Cartella: la cartella va indicata e non può essere il desktop.</summary>
        Private Function FolderIsValid() As Boolean
            If Not _isFolder Then Return True
            Dim message As String = Nothing
            If FolderPath.Length = 0 Then
                message = L.T("folder.pathRequired")
            ElseIf FolderItems.IsDesktopFolder(FolderPath) Then
                message = L.T("folder.desktopNotAllowed")
            End If
            If message Is Nothing Then Return True
            MessageBox.Show(Me, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            folderTextBox.Focus()
            Return False
        End Function

        Private Sub folderBrowseButton_Click(sender As Object, e As EventArgs) Handles folderBrowseButton.Click
            Using dlg As New FolderBrowserDialog With {.Description = L.T("folder.pick")}
                Dim current = Environment.ExpandEnvironmentVariables(FolderPath)
                If current.Length > 0 AndAlso Not LinkItems.IsNetworkPath(current) AndAlso IO.Directory.Exists(current) Then dlg.SelectedPath = current
                If dlg.ShowDialog(Me) = DialogResult.OK Then folderTextBox.Text = dlg.SelectedPath
            End Using
        End Sub

        ''' <summary>
        ''' Valori di ordinamento nell'ordine dell'elenco (nome, nome decrescente, creazione recente, creazione meno recente,
        ''' modifica recente, modifica meno recente, tipo).
        ''' </summary>
        Private Shared ReadOnly SortOrder As Integer() = {0, 4, 1, 2, 5, 6, 3}

        ''' <summary>Contenitori Cartella: visualizzazione scelta (0 = icone, 1 = dettagli).</summary>
        Public ReadOnly Property FolderView As Integer
            Get
                Return Math.Max(0, folderViewComboBox.SelectedIndex)
            End Get
        End Property

        ''' <summary>Contenitori Cartella: cartella, ordinamento (0–6) e filtro scelti.</summary>
        Public ReadOnly Property FolderPath As String
            Get
                Return folderTextBox.Text.Trim().Trim(""""c)
            End Get
        End Property

        Public ReadOnly Property FolderSort As Integer
            Get
                Return SortOrder(Math.Max(0, folderSortComboBox.SelectedIndex))
            End Get
        End Property

        Public ReadOnly Property FolderMaxItems As Integer
            Get
                Return CInt(folderMaxUpDown.Value)
            End Get
        End Property

        Public ReadOnly Property FolderFilter As String
            Get
                Return folderFilterTextBox.Text.Trim()
            End Get
        End Property

        Public ReadOnly Property FenceTitle As String
            Get
                Dim t = titleTextBox.Text.Trim()
                Return If(t.Length = 0, Nothing, t)
            End Get
        End Property

        Public ReadOnly Property BackgroundColor As Color
            Get
                Return _background
            End Get
        End Property

        Public ReadOnly Property TitleColor As Color
            Get
                Return _titleColor
            End Get
        End Property

        Public ReadOnly Property LabelColor As Color
            Get
                Return _labelColor
            End Get
        End Property

        Public ReadOnly Property Opacity As Double
            Get
                Return CDbl(opacityUpDown.Value) / 100.0
            End Get
        End Property

        ''' <summary>Caratteri scelti per titolo e nomi delle icone.</summary>
        Public ReadOnly Property TitleFontSpec As FontSpec
            Get
                Return _titleFont.Clone()
            End Get
        End Property

        Public ReadOnly Property LabelFontSpec As FontSpec
            Get
                Return _labelFont.Clone()
            End Get
        End Property

        Private _titleFont As New FontSpec(FontSpec.DefaultFamily, FontSpec.DefaultTitleSize, FontSpec.DefaultTitleStyle)
        Private _labelFont As New FontSpec(FontSpec.DefaultFamily, 9.0, 0)

        Private Sub UpdateFontButtons()
            FontChooser.ShowOn(titleFontButton, _titleFont)
            FontChooser.ShowOn(labelFontButton, _labelFont)
        End Sub

        Private Sub titleFontButton_Click(sender As Object, e As EventArgs) Handles titleFontButton.Click
            Dim spec = FontChooser.Pick(Me, _titleFont, 7, 20)
            If spec Is Nothing Then Return
            _titleFont = spec
            UpdateFontButtons()
        End Sub

        Private Sub labelFontButton_Click(sender As Object, e As EventArgs) Handles labelFontButton.Click
            Dim spec = FontChooser.Pick(Me, _labelFont, 7, 16)
            If spec Is Nothing Then Return
            _labelFont = spec
            UpdateFontButtons()
        End Sub

        Public ReadOnly Property FitWidth As Boolean
            Get
                Return fitWidthCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property FitHeight As Boolean
            Get
                Return fitHeightCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property AlwaysVisible As Boolean
            Get
                Return alwaysVisibleCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property ReceivesNewFiles As Boolean
            Get
                Return receivesNewFilesCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property Frozen As Boolean
            Get
                Return frozenCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property LockPosition As Boolean
            Get
                Return lockPositionCheckBox.Checked
            End Get
        End Property

        Public ReadOnly Property LockSize As Boolean
            Get
                Return lockSizeCheckBox.Checked
            End Get
        End Property

    End Class

End Namespace
