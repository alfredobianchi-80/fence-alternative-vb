Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms
Imports FenceAlternative.Fences
Imports FenceAlternative.Localization
Imports FenceAlternative.Model
Imports FenceAlternative.Shell
Imports FenceAlternative.Util

Namespace UI

    ''' <summary>
    ''' Finestra "Nuovo collegamento" / "Modifica collegamento" dei contenitori di collegamenti:
    ''' un programma (eseguibile con parametri, salvato nello stato) oppure un file (riferimento al percorso).
    ''' </summary>
    ''' <remarks>Controlli e disposizione in LinkItemForm.Designer.vb (modificabile con l'editor grafico).</remarks>
    Friend NotInheritable Class LinkItemForm

        ''' <summary>Cosa fare dell'icona personalizzata dell'elemento.</summary>
        Public Enum IconChange
            Keep
            SetImage
            Reset
        End Enum

        Private _iconChange As IconChange = IconChange.Keep
        Private _iconImage As Bitmap
        Private ReadOnly _currentIcon As Bitmap
        Private _settingName As Boolean
        ' collegamento di Windows salvato intero (app dello Store e simili): si cambiano solo nome e icona
        Private ReadOnly _stored As ProgramLink
        ' finestra usata per un elemento dell'elenco dei collegamenti (con categoria e descrizione)
        Private _catalogMode As Boolean
        Private _nameEdited As Boolean

        ''' <param name="existing">Programma da modificare, o null per un nuovo collegamento.</param>
        ''' <param name="displayName">Nome mostrato attuale (solo in modifica).</param>
        ''' <param name="customIcon">Icona personalizzata attuale (solo in modifica), o null.</param>
        Public Sub New(existing As ProgramLink, displayName As String, customIcon As Bitmap)
            InitializeComponent()
            ApplyTexts()
            Icon = AppIcon.Get(SystemInformation.SmallIconSize)
            windowComboBox.SelectedIndex = 0
            programRadioButton.Checked = True
            If existing IsNot Nothing Then
                Text = L.T("linkItem.editTitle")
                ' il tipo non si cambia: si modifica solo un programma
                programRadioButton.Enabled = False
                fileRadioButton.Enabled = False
                If Not String.IsNullOrEmpty(existing.ShortcutData) Then
                    _stored = existing.Clone()
                    pathTextBox.Text = L.T("linkItem.storedShortcut")
                    pathTextBox.ReadOnly = True
                    browseButton.Enabled = False
                End If
                If _stored Is Nothing Then pathTextBox.Text = existing.Path
                argumentsTextBox.Text = existing.Arguments
                workingDirTextBox.Text = existing.WorkingDirectory
                windowComboBox.SelectedIndex = Math.Clamp(existing.WindowStyle, 0, 2)
                SetName(displayName)
                _nameEdited = True
                _currentIcon = customIcon
            End If
            UpdateKind()
            UpdatePreview()
        End Sub

        ''' <summary>Testi nella lingua scelta (quelli nell'editor grafico sono solo di prova).</summary>
        Private Sub ApplyTexts()
            Text = L.T("linkItem.newTitle")
            kindLabel.Text = L.T("linkItem.kind")
            programRadioButton.Text = L.T("linkItem.kindProgram")
            fileRadioButton.Text = L.T("linkItem.kindFile")
            pathLabel.Text = L.T("linkItem.path")
            browseButton.Text = L.T("linkItem.browse")
            argumentsLabel.Text = L.T("linkItem.arguments")
            workingDirLabel.Text = L.T("linkItem.workingDir")
            workingDirButton.Text = L.T("linkItem.browse")
            windowLabel.Text = L.T("linkItem.window")
            windowComboBox.Items.Clear()
            windowComboBox.Items.AddRange(New Object() {L.T("linkItem.windowNormal"), L.T("linkItem.windowMinimized"), L.T("linkItem.windowMaximized")})
            nameLabel.Text = L.T("linkItem.name")
            categoryLabel.Text = L.T("linkItem.category")
            descriptionLabel.Text = L.T("linkItem.description")
            iconLabel.Text = L.T("linkItem.icon")
            iconFileButton.Text = L.T("linkItem.iconFromFile")
            iconImageButton.Text = L.T("linkItem.iconFromImage")
            iconResetButton.Text = L.T("linkItem.iconDefault")
            buttonOk.Text = L.T("common.ok")
            buttonCancel.Text = L.T("common.cancel")
        End Sub

        ''' <summary>
        ''' Usa la finestra per un elemento dell'elenco dei collegamenti: mostra categoria (con quelle già usate) e
        ''' descrizione. Da chiamare prima di ShowDialog.
        ''' </summary>
        Public Sub SetCatalogMode(isNew As Boolean, categories As IEnumerable(Of String), category As String, description As String)
            _catalogMode = True
            Text = L.T(If(isNew, "linkItem.catalogNewTitle", "linkItem.catalogEditTitle"))
            categoryComboBox.Items.Clear()
            For Each c In categories
                categoryComboBox.Items.Add(c)
            Next
            categoryComboBox.Text = If(category, "")
            descriptionTextBox.Text = If(description, "")
            categoryLabel.Visible = True
            categoryComboBox.Visible = True
            descriptionLabel.Visible = True
            descriptionTextBox.Visible = True
        End Sub

        Private Sub LinkItemForm_Load(sender As Object, e As EventArgs) Handles Me.Load
            If Not _catalogMode Then Return
            ' due righe in più: la finestra si allunga quanto serve
            ClientSize = New Size(ClientSize.Width, Padding.Vertical + mainPanel.GetPreferredSize(New Size(mainPanel.Width, 0)).Height + buttonsPanel.Height)
        End Sub

        Public ReadOnly Property Category As String
            Get
                Return categoryComboBox.Text.Trim()
            End Get
        End Property

        Public ReadOnly Property Description As String
            Get
                Return descriptionTextBox.Text.Trim()
            End Get
        End Property

        ''' <summary>Dati scelti come voce, sia per un programma sia per un file (solo il percorso e il nome).</summary>
        Public ReadOnly Property Link As ProgramLink
            Get
                If IsProgram OrElse _stored IsNot Nothing Then Return Program
                Return New ProgramLink With {.Path = FilePath, .Name = ChosenName}
            End Get
        End Property

        ' ---------------------------------------------------------------- Risultato

        Public ReadOnly Property IsProgram As Boolean
            Get
                Return programRadioButton.Checked
            End Get
        End Property

        ''' <summary>Programma scelto (solo se IsProgram).</summary>
        Public ReadOnly Property Program As ProgramLink
            Get
                If _stored IsNot Nothing Then
                    Dim copy = _stored.Clone()
                    copy.Name = nameTextBox.Text.Trim()
                    Return copy
                End If
                Return New ProgramLink With {
                    .Path = pathTextBox.Text.Trim().Trim(""""c),
                    .Arguments = argumentsTextBox.Text.Trim(),
                    .WorkingDirectory = workingDirTextBox.Text.Trim().Trim(""""c),
                    .WindowStyle = Math.Max(0, windowComboBox.SelectedIndex),
                    .Name = nameTextBox.Text.Trim()
                }
            End Get
        End Property

        ''' <summary>Percorso del file (solo se non IsProgram).</summary>
        Public ReadOnly Property FilePath As String
            Get
                If _stored IsNot Nothing Then Return ""
                Return pathTextBox.Text.Trim().Trim(""""c)
            End Get
        End Property

        ''' <summary>Nome mostrato scelto (vuoto = nome del file).</summary>
        Public ReadOnly Property ChosenName As String
            Get
                Return nameTextBox.Text.Trim()
            End Get
        End Property

        Public ReadOnly Property IconChangeResult As IconChange
            Get
                Return _iconChange
            End Get
        End Property

        ''' <summary>Immagine scelta per l'icona (con IconChange.SetImage); la libera chi apre la finestra.</summary>
        Public ReadOnly Property IconImage As Bitmap
            Get
                Return _iconImage
            End Get
        End Property

        ' ---------------------------------------------------------------- Eventi

        Private Sub kind_CheckedChanged(sender As Object, e As EventArgs) Handles programRadioButton.CheckedChanged, fileRadioButton.CheckedChanged
            UpdateKind()
            UpdatePreview()
        End Sub

        Private Sub pathTextBox_Leave(sender As Object, e As EventArgs) Handles pathTextBox.Leave
            SuggestName()
            UpdatePreview()
        End Sub

        Private Sub nameTextBox_TextChanged(sender As Object, e As EventArgs) Handles nameTextBox.TextChanged
            If Not _settingName Then _nameEdited = nameTextBox.Text.Trim().Length > 0
        End Sub

        Private Sub browseButton_Click(sender As Object, e As EventArgs) Handles browseButton.Click
            Using dlg As New OpenFileDialog With {
                .Title = L.T(If(IsProgram, "linkItem.pickProgram", "linkItem.pickFile")),
                .Filter = L.T(If(IsProgram, "linkItem.programFilter", "linkItem.fileFilter")),
                .CheckFileExists = True,
                .DereferenceLinks = False
            }
                Dim current = Expanded(FilePath)
                Try
                    If current.Length > 0 AndAlso Not LinkItems.IsNetworkPath(current) AndAlso File.Exists(current) Then
                        dlg.InitialDirectory = Path.GetDirectoryName(current)
                        dlg.FileName = Path.GetFileName(current)
                    End If
                Catch
                    ' percorso non valido: si parte dalla cartella predefinita
                End Try
                If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
                pathTextBox.Text = dlg.FileName
            End Using
            SuggestName()
            UpdatePreview()
        End Sub

        Private Sub workingDirButton_Click(sender As Object, e As EventArgs) Handles workingDirButton.Click
            Using dlg As New FolderBrowserDialog With {.Description = L.T("linkItem.pickWorkingDir")}
                Dim current = Expanded(workingDirTextBox.Text.Trim())
                If current.Length > 0 AndAlso Not LinkItems.IsNetworkPath(current) AndAlso Directory.Exists(current) Then dlg.SelectedPath = current
                If dlg.ShowDialog(Me) = DialogResult.OK Then workingDirTextBox.Text = dlg.SelectedPath
            End Using
        End Sub

        Private Sub iconFileButton_Click(sender As Object, e As EventArgs) Handles iconFileButton.Click
            Dim current = Expanded(FilePath)
            Dim start = If(current.Length > 0 AndAlso Not LinkItems.IsNetworkPath(current), current, Nothing)
            SetImage(IconPicker.PickFromIconFile(Handle, start))
        End Sub

        Private Sub iconImageButton_Click(sender As Object, e As EventArgs) Handles iconImageButton.Click
            SetImage(IconPicker.PickImage(Me))
        End Sub

        Private Sub iconResetButton_Click(sender As Object, e As EventArgs) Handles iconResetButton.Click
            _iconImage?.Dispose()
            _iconImage = Nothing
            _iconChange = IconChange.Reset
            UpdatePreview()
        End Sub

        Private Sub buttonOk_Click(sender As Object, e As EventArgs) Handles buttonOk.Click
            If _stored IsNot Nothing Then
                DialogResult = DialogResult.OK
                Close()
                Return
            End If
            Dim p = Expanded(FilePath)
            If p.Length = 0 Then
                MessageBox.Show(Me, L.T("linkItem.pathRequired"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                pathTextBox.Focus()
                Return
            End If
            ' percorso non trovato (sulla rete non si controlla: potrebbe bloccare): si può salvare comunque
            ' indirizzi Internet (https://…, mailto:…): nessun controllo
            If Not LinkItems.IsUrl(p) AndAlso Not LinkItems.IsNetworkPath(p) AndAlso Not ShellItems.Exists(p) AndAlso
                MessageBox.Show(Me, L.F("linkItem.pathMissing", p), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                pathTextBox.Focus()
                Return
            End If
            DialogResult = DialogResult.OK
            Close()
        End Sub

        Private Sub LinkItemForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
            iconPictureBox.Image = Nothing ' le immagini le liberano altri (la cache delle icone o chi apre la finestra)
        End Sub

        ' ---------------------------------------------------------------- Aiuti

        Private Shared Function Expanded(path As String) As String
            Return Environment.ExpandEnvironmentVariables(If(path, "").Trim().Trim(""""c))
        End Function

        ''' <summary>Parametri, cartella di lavoro e finestra valgono solo per i programmi.</summary>
        Private Sub UpdateKind()
            Dim program As Boolean = IsProgram AndAlso _stored Is Nothing
            argumentsTextBox.Enabled = program
            workingDirTextBox.Enabled = program
            workingDirButton.Enabled = program
            windowComboBox.Enabled = program
        End Sub

        ''' <summary>Propone come nome quello del file, finché l'utente non ne scrive uno suo.</summary>
        Private Sub SuggestName()
            If _nameEdited Then Return
            Dim p = Expanded(FilePath)
            SetName(If(p.Length = 0, "", LinkItems.FallbackName(p)))
        End Sub

        Private Sub SetName(value As String)
            _settingName = True
            nameTextBox.Text = If(value, "")
            _settingName = False
        End Sub

        Private Sub SetImage(image As Bitmap)
            If image Is Nothing Then Return ' annullata (se non leggibile l'ha già detto IconPicker)
            _iconImage?.Dispose()
            _iconImage = image
            _iconChange = IconChange.SetImage
            UpdatePreview()
        End Sub

        ''' <summary>Anteprima: immagine scelta, icona personalizzata attuale, oppure icona di Windows del file.</summary>
        Private Sub UpdatePreview()
            Dim size As Integer = iconPictureBox.ClientSize.Height - 4
            Dim img As Image = Nothing
            If _iconChange = IconChange.SetImage Then
                img = _iconImage
            ElseIf _iconChange = IconChange.Keep AndAlso _currentIcon IsNot Nothing Then
                img = _currentIcon
            Else
                Dim p = Expanded(FilePath)
                If _stored IsNot Nothing Then
                    img = ShellItems.GetIcon("collegamento.lnk", size, generic:=True)
                ElseIf LinkItems.IsUrl(p) Then
                    img = ShellItems.GetIcon("collegamento.url", size, generic:=True)
                ElseIf p.Length > 0 Then
                    ' sulla rete l'icona generica del tipo di file: leggere quella vera potrebbe bloccare
                    Dim generic As Boolean = LinkItems.IsNetworkPath(p) OrElse Not ShellItems.Exists(p)
                    img = ShellItems.GetIcon(p, size, generic)
                End If
            End If
            If img IsNot Nothing AndAlso (img.Width > size OrElse img.Height > size) Then
                iconPictureBox.SizeMode = PictureBoxSizeMode.Zoom
            Else
                iconPictureBox.SizeMode = PictureBoxSizeMode.CenterImage
            End If
            iconPictureBox.Image = img
        End Sub

    End Class

End Namespace
