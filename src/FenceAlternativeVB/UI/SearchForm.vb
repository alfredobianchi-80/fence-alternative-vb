Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports FenceAlternative.Localization
Imports FenceAlternative.Util

Namespace UI

    ''' <summary>
    ''' Ricerca in un contenitore Cartella: mentre si scrive, il contenitore mostra solo i nomi che contengono il testo.
    ''' Chiudi (o Invio) lascia la ricerca attiva, Cancella ricerca la toglie, Annulla (o Esc) torna al testo di prima.
    ''' </summary>
    ''' <remarks>Controlli e disposizione in SearchForm.Designer.vb (modificabile con l'editor grafico).</remarks>
    Friend NotInheritable Class SearchForm

        Private ReadOnly _apply As Action(Of String)
        Private ReadOnly _original As String

        ''' <param name="current">Ricerca attiva quando si apre la finestra (ripristinata con Annulla).</param>
        ''' <param name="initial">Testo con cui partire (es. il tasto premuto sul contenitore), o null per partire da quello attuale.</param>
        ''' <param name="apply">Applica il testo al contenitore (chiamata a ogni modifica).</param>
        ''' <param name="near">Rettangolo del contenitore sullo schermo: la finestra si apre sotto il suo titolo.</param>
        Public Sub New(fenceTitle As String, current As String, initial As String, apply As Action(Of String), near As Rectangle)
            InitializeComponent()
            ApplyTexts(fenceTitle)
            Icon = AppIcon.Get(SystemInformation.SmallIconSize)
            _apply = apply
            _original = If(current, "")
            searchTextBox.Text = If(String.IsNullOrEmpty(initial), _original, initial)
            ' sotto il titolo del contenitore, dentro lo schermo
            Dim wa = Screen.FromRectangle(near).WorkingArea
            Dim x = Math.Clamp(near.Left, wa.Left, Math.Max(wa.Left, wa.Right - Width))
            Dim y = Math.Clamp(near.Top + 32, wa.Top, Math.Max(wa.Top, wa.Bottom - Height))
            Location = New Point(x, y)
        End Sub

        ''' <summary>Testi nella lingua scelta (quelli nell'editor grafico sono solo di prova).</summary>
        Private Sub ApplyTexts(fenceTitle As String)
            Text = L.F("search.title", fenceTitle)
            searchLabel.Text = L.T("search.label")
            buttonClose.Text = L.T("search.close")
            buttonClear.Text = L.T("search.clear")
            buttonCancel.Text = L.T("common.cancel")
        End Sub

        Private Sub SearchForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
            Activate()
            searchTextBox.Focus()
            searchTextBox.SelectionStart = searchTextBox.TextLength ' cursore in fondo: si continua a scrivere
            _apply(searchTextBox.Text)
        End Sub

        Private Sub searchTextBox_TextChanged(sender As Object, e As EventArgs) Handles searchTextBox.TextChanged
            _apply(searchTextBox.Text)
        End Sub

        Private Sub buttonClear_Click(sender As Object, e As EventArgs) Handles buttonClear.Click
            searchTextBox.Text = ""
            DialogResult = DialogResult.OK
            Close()
        End Sub

        Private Sub SearchForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
            ' Annulla, Esc o la X: torna alla ricerca di prima
            If DialogResult <> DialogResult.OK Then _apply(_original)
        End Sub

    End Class

End Namespace
