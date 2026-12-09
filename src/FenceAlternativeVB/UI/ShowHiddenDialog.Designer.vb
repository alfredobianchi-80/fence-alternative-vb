Namespace UI

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class ShowHiddenDialog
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
            Me.messageLabel = New System.Windows.Forms.Label()
            Me.restoreCheckBox = New System.Windows.Forms.CheckBox()
            Me.rememberCheckBox = New System.Windows.Forms.CheckBox()
            Me.buttonsPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.buttonKeep = New System.Windows.Forms.Button()
            Me.buttonDisable = New System.Windows.Forms.Button()
            Me.mainPanel.SuspendLayout()
            Me.buttonsPanel.SuspendLayout()
            Me.SuspendLayout()
            '
            'mainPanel
            '
            Me.mainPanel.AutoSize = True
            Me.mainPanel.ColumnCount = 1
            Me.mainPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.mainPanel.Controls.Add(Me.messageLabel, 0, 0)
            Me.mainPanel.Controls.Add(Me.restoreCheckBox, 0, 1)
            Me.mainPanel.Controls.Add(Me.rememberCheckBox, 0, 2)
            Me.mainPanel.Controls.Add(Me.buttonsPanel, 0, 3)
            Me.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill
            Me.mainPanel.Location = New System.Drawing.Point(14, 14)
            Me.mainPanel.Name = "mainPanel"
            Me.mainPanel.RowCount = 4
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.mainPanel.Size = New System.Drawing.Size(460, 130)
            Me.mainPanel.TabIndex = 0
            '
            'messageLabel
            '
            Me.messageLabel.AutoSize = True
            Me.messageLabel.Location = New System.Drawing.Point(0, 0)
            Me.messageLabel.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.messageLabel.MaximumSize = New System.Drawing.Size(460, 0)
            Me.messageLabel.Name = "messageLabel"
            Me.messageLabel.Size = New System.Drawing.Size(300, 15)
            Me.messageLabel.TabIndex = 0
            Me.messageLabel.Text = "In Esplora file è attiva l'opzione ""Elementi nascosti"" (Visualizza → Elementi nascosti)…"
            '
            'restoreCheckBox
            '
            Me.restoreCheckBox.AutoSize = True
            Me.restoreCheckBox.Checked = True
            Me.restoreCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
            Me.restoreCheckBox.Location = New System.Drawing.Point(3, 28)
            Me.restoreCheckBox.Name = "restoreCheckBox"
            Me.restoreCheckBox.Size = New System.Drawing.Size(200, 19)
            Me.restoreCheckBox.TabIndex = 1
            Me.restoreCheckBox.Text = "Riattivalo alla chiusura del programma"
            Me.restoreCheckBox.UseVisualStyleBackColor = True
            '
            'rememberCheckBox
            '
            Me.rememberCheckBox.AutoSize = True
            Me.rememberCheckBox.Location = New System.Drawing.Point(3, 53)
            Me.rememberCheckBox.Name = "rememberCheckBox"
            Me.rememberCheckBox.Size = New System.Drawing.Size(150, 19)
            Me.rememberCheckBox.TabIndex = 2
            Me.rememberCheckBox.Text = "Ricorda la scelta e non chiedere più (si può cambiare nelle Impostazioni)"
            Me.rememberCheckBox.UseVisualStyleBackColor = True
            '
            'buttonsPanel
            '
            Me.buttonsPanel.AutoSize = True
            Me.buttonsPanel.Controls.Add(Me.buttonKeep)
            Me.buttonsPanel.Controls.Add(Me.buttonDisable)
            Me.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Fill
            Me.buttonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.buttonsPanel.Location = New System.Drawing.Point(0, 87)
            Me.buttonsPanel.Margin = New System.Windows.Forms.Padding(0, 12, 0, 0)
            Me.buttonsPanel.Name = "buttonsPanel"
            Me.buttonsPanel.Size = New System.Drawing.Size(460, 31)
            Me.buttonsPanel.TabIndex = 3
            '
            'buttonKeep
            '
            Me.buttonKeep.AutoSize = True
            Me.buttonKeep.DialogResult = System.Windows.Forms.DialogResult.No
            Me.buttonKeep.Location = New System.Drawing.Point(357, 3)
            Me.buttonKeep.Name = "buttonKeep"
            Me.buttonKeep.Size = New System.Drawing.Size(100, 25)
            Me.buttonKeep.TabIndex = 1
            Me.buttonKeep.Text = "Lascia attiva"
            Me.buttonKeep.UseVisualStyleBackColor = True
            '
            'buttonDisable
            '
            Me.buttonDisable.AutoSize = True
            Me.buttonDisable.DialogResult = System.Windows.Forms.DialogResult.Yes
            Me.buttonDisable.Location = New System.Drawing.Point(251, 3)
            Me.buttonDisable.Name = "buttonDisable"
            Me.buttonDisable.Size = New System.Drawing.Size(100, 25)
            Me.buttonDisable.TabIndex = 0
            Me.buttonDisable.Text = "Disattiva"
            Me.buttonDisable.UseVisualStyleBackColor = True
            '
            'ShowHiddenDialog
            '
            Me.AcceptButton = Me.buttonDisable
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.AutoSize = True
            Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.ClientSize = New System.Drawing.Size(488, 158)
            Me.Controls.Add(Me.mainPanel)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "ShowHiddenDialog"
            Me.Padding = New System.Windows.Forms.Padding(14)
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Fence Alternative VB"
            Me.TopMost = True
            Me.mainPanel.ResumeLayout(False)
            Me.mainPanel.PerformLayout()
            Me.buttonsPanel.ResumeLayout(False)
            Me.buttonsPanel.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents mainPanel As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents messageLabel As System.Windows.Forms.Label
        Friend WithEvents restoreCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents rememberCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents buttonsPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents buttonKeep As System.Windows.Forms.Button
        Friend WithEvents buttonDisable As System.Windows.Forms.Button
    End Class

End Namespace
