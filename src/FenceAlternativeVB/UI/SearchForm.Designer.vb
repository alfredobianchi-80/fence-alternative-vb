Namespace UI

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SearchForm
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
            Me.mainPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.searchLabel = New System.Windows.Forms.Label()
            Me.searchTextBox = New System.Windows.Forms.TextBox()
            Me.buttonsPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.buttonClose = New System.Windows.Forms.Button()
            Me.buttonClear = New System.Windows.Forms.Button()
            Me.buttonCancel = New System.Windows.Forms.Button()
            Me.mainPanel.SuspendLayout()
            Me.buttonsPanel.SuspendLayout()
            Me.SuspendLayout()
            '
            'mainPanel
            '
            Me.mainPanel.AutoSize = True
            Me.mainPanel.Controls.Add(Me.searchLabel)
            Me.mainPanel.Controls.Add(Me.searchTextBox)
            Me.mainPanel.Dock = System.Windows.Forms.DockStyle.Top
            Me.mainPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            Me.mainPanel.Location = New System.Drawing.Point(12, 12)
            Me.mainPanel.Name = "mainPanel"
            Me.mainPanel.Size = New System.Drawing.Size(336, 50)
            Me.mainPanel.TabIndex = 0
            Me.mainPanel.WrapContents = False
            '
            'searchLabel
            '
            Me.searchLabel.AutoSize = True
            Me.searchLabel.Margin = New System.Windows.Forms.Padding(0, 0, 0, 4)
            Me.searchLabel.Name = "searchLabel"
            Me.searchLabel.Size = New System.Drawing.Size(150, 15)
            Me.searchLabel.TabIndex = 0
            Me.searchLabel.Text = "Cerca nella cartella:"
            '
            'searchTextBox
            '
            Me.searchTextBox.Margin = New System.Windows.Forms.Padding(0)
            Me.searchTextBox.Name = "searchTextBox"
            Me.searchTextBox.Size = New System.Drawing.Size(336, 23)
            Me.searchTextBox.TabIndex = 1
            '
            'buttonsPanel
            '
            Me.buttonsPanel.AutoSize = True
            Me.buttonsPanel.Controls.Add(Me.buttonClose)
            Me.buttonsPanel.Controls.Add(Me.buttonClear)
            Me.buttonsPanel.Controls.Add(Me.buttonCancel)
            Me.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.buttonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.buttonsPanel.Name = "buttonsPanel"
            Me.buttonsPanel.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.buttonsPanel.Size = New System.Drawing.Size(336, 41)
            Me.buttonsPanel.TabIndex = 1
            '
            'buttonClose
            '
            Me.buttonClose.AutoSize = True
            Me.buttonClose.DialogResult = System.Windows.Forms.DialogResult.OK
            Me.buttonClose.Name = "buttonClose"
            Me.buttonClose.Size = New System.Drawing.Size(90, 28)
            Me.buttonClose.TabIndex = 0
            Me.buttonClose.Text = "Chiudi"
            Me.buttonClose.UseVisualStyleBackColor = True
            '
            'buttonClear
            '
            Me.buttonClear.AutoSize = True
            Me.buttonClear.Name = "buttonClear"
            Me.buttonClear.Size = New System.Drawing.Size(90, 28)
            Me.buttonClear.TabIndex = 1
            Me.buttonClear.Text = "Cancella ricerca"
            Me.buttonClear.UseVisualStyleBackColor = True
            '
            'buttonCancel
            '
            Me.buttonCancel.AutoSize = True
            Me.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.buttonCancel.Name = "buttonCancel"
            Me.buttonCancel.Size = New System.Drawing.Size(90, 28)
            Me.buttonCancel.TabIndex = 2
            Me.buttonCancel.Text = "Annulla"
            Me.buttonCancel.UseVisualStyleBackColor = True
            '
            'SearchForm
            '
            Me.AcceptButton = Me.buttonClose
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.CancelButton = Me.buttonCancel
            Me.ClientSize = New System.Drawing.Size(360, 115)
            Me.Controls.Add(Me.mainPanel)
            Me.Controls.Add(Me.buttonsPanel)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "SearchForm"
            Me.Padding = New System.Windows.Forms.Padding(12)
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Cerca"
            Me.TopMost = True
            Me.mainPanel.ResumeLayout(False)
            Me.mainPanel.PerformLayout()
            Me.buttonsPanel.ResumeLayout(False)
            Me.buttonsPanel.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents mainPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents searchLabel As System.Windows.Forms.Label
        Friend WithEvents searchTextBox As System.Windows.Forms.TextBox
        Friend WithEvents buttonsPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents buttonClose As System.Windows.Forms.Button
        Friend WithEvents buttonClear As System.Windows.Forms.Button
        Friend WithEvents buttonCancel As System.Windows.Forms.Button
    End Class

End Namespace
