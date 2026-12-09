Imports System
Imports System.Windows.Forms
Imports FenceAlternative.Localization
Imports FenceAlternative.Model

Namespace UI

    ''' <summary>
    ''' Domanda all'avvio quando in Esplora file è attivo "Elementi nascosti":
    ''' disattivarlo, riattivarlo alla chiusura, ricordare la scelta.
    ''' </summary>
    ''' <remarks>Controlli e disposizione in ShowHiddenDialog.Designer.vb (modificabile con l'editor grafico).</remarks>
    Friend NotInheritable Class ShowHiddenDialog

        Private _choice As ShowHiddenChoice

        Public Property Choice As ShowHiddenChoice
            Get
                Return _choice
            End Get
            Private Set(value As ShowHiddenChoice)
                _choice = value
            End Set
        End Property

        Public Sub New()
            InitializeComponent()
            ApplyTexts()
        End Sub

        ''' <summary>Testi nella lingua scelta (quelli nell'editor grafico sono solo di prova).</summary>
        Private Sub ApplyTexts()
            Text = Program.DisplayName
            messageLabel.Text = L.T("showHidden.text")
            restoreCheckBox.Text = L.T("showHidden.restore")
            rememberCheckBox.Text = L.T("showHidden.remember")
            buttonKeep.Text = L.T("showHidden.keep")
            buttonDisable.Text = L.T("showHidden.disable")
        End Sub

        Private Sub ShowHiddenDialog_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
            If DialogResult = DialogResult.Yes Then
                Choice = New ShowHiddenChoice(True, restoreCheckBox.Checked, rememberCheckBox.Checked)
            ElseIf DialogResult = DialogResult.No Then
                Choice = New ShowHiddenChoice(False, False, rememberCheckBox.Checked)
            End If
        End Sub

        Private Sub ShowHiddenDialog_Shown(sender As Object, e As EventArgs) Handles Me.Shown
            Activate()
        End Sub

    End Class

End Namespace
