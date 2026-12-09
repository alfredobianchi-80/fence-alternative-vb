Imports System
Imports System.Windows.Forms
Imports FenceAlternative.Localization

Namespace UI

    ''' <summary>Piccola finestra per chiedere un testo (nome di contenitore o istantanea).</summary>
    ''' <remarks>Controlli e disposizione in InputDialog.Designer.vb (modificabile con l'editor grafico).</remarks>
    Friend NotInheritable Class InputDialog

        Private Sub New(title As String, prompt As String, initial As String)
            InitializeComponent()
            ApplyTexts()
            Text = title
            promptLabel.Text = prompt
            inputTextBox.Text = initial
        End Sub

        ''' <summary>Testi nella lingua scelta (quelli nell'editor grafico sono solo di prova).</summary>
        Private Sub ApplyTexts()
            buttonOk.Text = L.T("common.ok")
            buttonCancel.Text = L.T("common.cancel")
        End Sub

        Private Sub InputDialog_Shown(sender As Object, e As EventArgs) Handles Me.Shown
            Activate()
            inputTextBox.SelectAll()
            inputTextBox.Focus()
        End Sub

        ''' <param name="allowEmpty">Se vero, un testo vuoto viene restituito come "" (non come annullamento).</param>
        Public Shared Function Ask(title As String, prompt As String, Optional initial As String = "", Optional allowEmpty As Boolean = False) As String
            Using d As New InputDialog(title, prompt, initial)
                If d.ShowDialog() <> DialogResult.OK Then Return Nothing
                Dim v = d.inputTextBox.Text.Trim()
                Return If(v.Length = 0 AndAlso Not allowEmpty, Nothing, v)
            End Using
        End Function

    End Class

End Namespace
