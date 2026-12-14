Namespace UI

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class CatalogPickForm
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
            Me.listView = New System.Windows.Forms.ListView()
            Me.topPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.searchLabel = New System.Windows.Forms.Label()
            Me.searchTextBox = New System.Windows.Forms.TextBox()
            Me.availableCheckBox = New System.Windows.Forms.CheckBox()
            Me.availabilityLabel = New System.Windows.Forms.Label()
            Me.bottomPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.buttonCancel = New System.Windows.Forms.Button()
            Me.buttonAdd = New System.Windows.Forms.Button()
            Me.buttonManage = New System.Windows.Forms.Button()
            Me.topPanel.SuspendLayout()
            Me.bottomPanel.SuspendLayout()
            Me.SuspendLayout()
            '
            'listView
            '
            Me.listView.Dock = System.Windows.Forms.DockStyle.Fill
            Me.listView.FullRowSelect = True
            Me.listView.HideSelection = False
            Me.listView.Name = "listView"
            Me.listView.TabIndex = 1
            Me.listView.UseCompatibleStateImageBehavior = False
            Me.listView.View = System.Windows.Forms.View.Details
            '
            'topPanel
            '
            Me.topPanel.AutoSize = True
            Me.topPanel.Controls.Add(Me.searchLabel)
            Me.topPanel.Controls.Add(Me.searchTextBox)
            Me.topPanel.Controls.Add(Me.availableCheckBox)
            Me.topPanel.Controls.Add(Me.availabilityLabel)
            Me.topPanel.Dock = System.Windows.Forms.DockStyle.Top
            Me.topPanel.Name = "topPanel"
            Me.topPanel.Padding = New System.Windows.Forms.Padding(0, 0, 0, 6)
            Me.topPanel.Size = New System.Drawing.Size(616, 35)
            Me.topPanel.TabIndex = 0
            '
            'searchLabel
            '
            Me.searchLabel.AutoSize = True
            Me.searchLabel.Margin = New System.Windows.Forms.Padding(0, 6, 6, 0)
            Me.searchLabel.Name = "searchLabel"
            Me.searchLabel.Size = New System.Drawing.Size(40, 15)
            Me.searchLabel.TabIndex = 0
            Me.searchLabel.Text = "Cerca:"
            '
            'searchTextBox
            '
            Me.searchTextBox.Name = "searchTextBox"
            Me.searchTextBox.Size = New System.Drawing.Size(260, 23)
            Me.searchTextBox.TabIndex = 1
            '
            'availableCheckBox
            '
            Me.availableCheckBox.AutoSize = True
            Me.availableCheckBox.Margin = New System.Windows.Forms.Padding(16, 5, 3, 0)
            Me.availableCheckBox.Name = "availableCheckBox"
            Me.availableCheckBox.Size = New System.Drawing.Size(160, 19)
            Me.availableCheckBox.TabIndex = 2
            Me.availableCheckBox.Text = "Mostra solo disponibili"
            Me.availableCheckBox.UseVisualStyleBackColor = True
            '
            'availabilityLabel
            '
            Me.availabilityLabel.AutoSize = True
            Me.availabilityLabel.ForeColor = System.Drawing.SystemColors.GrayText
            Me.availabilityLabel.Margin = New System.Windows.Forms.Padding(6, 6, 0, 0)
            Me.availabilityLabel.Name = "availabilityLabel"
            Me.availabilityLabel.Size = New System.Drawing.Size(0, 15)
            Me.availabilityLabel.TabIndex = 3
            '
            'bottomPanel
            '
            Me.bottomPanel.AutoSize = True
            Me.bottomPanel.Controls.Add(Me.buttonCancel)
            Me.bottomPanel.Controls.Add(Me.buttonAdd)
            Me.bottomPanel.Controls.Add(Me.buttonManage)
            Me.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.bottomPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.bottomPanel.Name = "bottomPanel"
            Me.bottomPanel.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.bottomPanel.Size = New System.Drawing.Size(616, 42)
            Me.bottomPanel.TabIndex = 3
            '
            'buttonCancel
            '
            Me.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.buttonCancel.Name = "buttonCancel"
            Me.buttonCancel.Size = New System.Drawing.Size(90, 28)
            Me.buttonCancel.TabIndex = 0
            Me.buttonCancel.Text = "Annulla"
            Me.buttonCancel.UseVisualStyleBackColor = True
            '
            'buttonAdd
            '
            Me.buttonAdd.Name = "buttonAdd"
            Me.buttonAdd.Size = New System.Drawing.Size(90, 28)
            Me.buttonAdd.TabIndex = 1
            Me.buttonAdd.Text = "Aggiungi"
            Me.buttonAdd.UseVisualStyleBackColor = True
            '
            'buttonManage
            '
            Me.buttonManage.AutoSize = True
            Me.buttonManage.Margin = New System.Windows.Forms.Padding(3, 3, 24, 3)
            Me.buttonManage.Name = "buttonManage"
            Me.buttonManage.Size = New System.Drawing.Size(120, 28)
            Me.buttonManage.TabIndex = 2
            Me.buttonManage.Text = "Gestisci elenco…"
            Me.buttonManage.UseVisualStyleBackColor = True
            '
            'CatalogPickForm
            '
            Me.AcceptButton = Me.buttonAdd
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.CancelButton = Me.buttonCancel
            Me.ClientSize = New System.Drawing.Size(640, 440)
            Me.Controls.Add(Me.listView)
            Me.Controls.Add(Me.topPanel)
            Me.Controls.Add(Me.bottomPanel)
            Me.MinimizeBox = False
            Me.MinimumSize = New System.Drawing.Size(460, 300)
            Me.Name = "CatalogPickForm"
            Me.Padding = New System.Windows.Forms.Padding(12)
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Nuovo collegamento da elenco"
            Me.TopMost = True
            Me.topPanel.ResumeLayout(False)
            Me.topPanel.PerformLayout()
            Me.bottomPanel.ResumeLayout(False)
            Me.bottomPanel.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents listView As System.Windows.Forms.ListView
        Friend WithEvents topPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents searchLabel As System.Windows.Forms.Label
        Friend WithEvents searchTextBox As System.Windows.Forms.TextBox
        Friend WithEvents availableCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents availabilityLabel As System.Windows.Forms.Label
        Friend WithEvents bottomPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents buttonCancel As System.Windows.Forms.Button
        Friend WithEvents buttonAdd As System.Windows.Forms.Button
        Friend WithEvents buttonManage As System.Windows.Forms.Button
    End Class

End Namespace
