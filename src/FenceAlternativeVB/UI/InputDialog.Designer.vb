Namespace UI

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class InputDialog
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
            Me.promptLabel = New System.Windows.Forms.Label()
            Me.inputTextBox = New System.Windows.Forms.TextBox()
            Me.buttonsPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.buttonCancel = New System.Windows.Forms.Button()
            Me.buttonOk = New System.Windows.Forms.Button()
            Me.mainPanel.SuspendLayout()
            Me.buttonsPanel.SuspendLayout()
            Me.SuspendLayout()
            '
            'mainPanel
            '
            Me.mainPanel.AutoSize = True
            Me.mainPanel.ColumnCount = 1
            Me.mainPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.mainPanel.Controls.Add(Me.promptLabel, 0, 0)
            Me.mainPanel.Controls.Add(Me.inputTextBox, 0, 1)
            Me.mainPanel.Controls.Add(Me.buttonsPanel, 0, 2)
            Me.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill
            Me.mainPanel.Location = New System.Drawing.Point(12, 12)
            Me.mainPanel.Name = "mainPanel"
            Me.mainPanel.RowCount = 3
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.Size = New System.Drawing.Size(326, 86)
            Me.mainPanel.TabIndex = 0
            '
            'promptLabel
            '
            Me.promptLabel.AutoSize = True
            Me.promptLabel.Location = New System.Drawing.Point(0, 0)
            Me.promptLabel.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            Me.promptLabel.Name = "promptLabel"
            Me.promptLabel.Size = New System.Drawing.Size(56, 15)
            Me.promptLabel.TabIndex = 0
            Me.promptLabel.Text = "Domanda"
            '
            'inputTextBox
            '
            Me.inputTextBox.Dock = System.Windows.Forms.DockStyle.Top
            Me.inputTextBox.Location = New System.Drawing.Point(3, 24)
            Me.inputTextBox.Name = "inputTextBox"
            Me.inputTextBox.Size = New System.Drawing.Size(320, 23)
            Me.inputTextBox.TabIndex = 1
            '
            'buttonsPanel
            '
            Me.buttonsPanel.AutoSize = True
            Me.buttonsPanel.Controls.Add(Me.buttonCancel)
            Me.buttonsPanel.Controls.Add(Me.buttonOk)
            Me.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Fill
            Me.buttonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.buttonsPanel.Location = New System.Drawing.Point(0, 60)
            Me.buttonsPanel.Margin = New System.Windows.Forms.Padding(0, 10, 0, 0)
            Me.buttonsPanel.Name = "buttonsPanel"
            Me.buttonsPanel.Size = New System.Drawing.Size(326, 29)
            Me.buttonsPanel.TabIndex = 2
            '
            'buttonCancel
            '
            Me.buttonCancel.AutoSize = True
            Me.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.buttonCancel.Location = New System.Drawing.Point(248, 3)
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
            Me.buttonOk.Location = New System.Drawing.Point(167, 3)
            Me.buttonOk.Name = "buttonOk"
            Me.buttonOk.Size = New System.Drawing.Size(75, 25)
            Me.buttonOk.TabIndex = 0
            Me.buttonOk.Text = "OK"
            Me.buttonOk.UseVisualStyleBackColor = True
            '
            'InputDialog
            '
            Me.AcceptButton = Me.buttonOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.AutoSize = True
            Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.CancelButton = Me.buttonCancel
            Me.ClientSize = New System.Drawing.Size(350, 110)
            Me.Controls.Add(Me.mainPanel)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "InputDialog"
            Me.Padding = New System.Windows.Forms.Padding(12)
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Titolo"
            Me.TopMost = True
            Me.mainPanel.ResumeLayout(False)
            Me.mainPanel.PerformLayout()
            Me.buttonsPanel.ResumeLayout(False)
            Me.buttonsPanel.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents mainPanel As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents promptLabel As System.Windows.Forms.Label
        Friend WithEvents inputTextBox As System.Windows.Forms.TextBox
        Friend WithEvents buttonsPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents buttonCancel As System.Windows.Forms.Button
        Friend WithEvents buttonOk As System.Windows.Forms.Button
    End Class

End Namespace
