Namespace UI

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class CatalogForm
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
            Me.sidePanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.newButton = New System.Windows.Forms.Button()
            Me.editButton = New System.Windows.Forms.Button()
            Me.duplicateButton = New System.Windows.Forms.Button()
            Me.deleteButton = New System.Windows.Forms.Button()
            Me.upButton = New System.Windows.Forms.Button()
            Me.downButton = New System.Windows.Forms.Button()
            Me.sortButton = New System.Windows.Forms.Button()
            Me.exportButton = New System.Windows.Forms.Button()
            Me.updateButton = New System.Windows.Forms.Button()
            Me.bottomPanel = New System.Windows.Forms.FlowLayoutPanel()
            Me.closeButton = New System.Windows.Forms.Button()
            Me.hintLabel = New System.Windows.Forms.Label()
            Me.topPanel.SuspendLayout()
            Me.sidePanel.SuspendLayout()
            Me.bottomPanel.SuspendLayout()
            Me.SuspendLayout()
            '
            'listView
            '
            Me.listView.AllowDrop = True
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
            Me.topPanel.Size = New System.Drawing.Size(736, 35)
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
            'sidePanel
            '
            Me.sidePanel.AutoSize = True
            Me.sidePanel.Controls.Add(Me.newButton)
            Me.sidePanel.Controls.Add(Me.editButton)
            Me.sidePanel.Controls.Add(Me.duplicateButton)
            Me.sidePanel.Controls.Add(Me.deleteButton)
            Me.sidePanel.Controls.Add(Me.upButton)
            Me.sidePanel.Controls.Add(Me.downButton)
            Me.sidePanel.Controls.Add(Me.sortButton)
            Me.sidePanel.Controls.Add(Me.exportButton)
            Me.sidePanel.Controls.Add(Me.updateButton)
            Me.sidePanel.Dock = System.Windows.Forms.DockStyle.Right
            Me.sidePanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            Me.sidePanel.Name = "sidePanel"
            Me.sidePanel.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
            Me.sidePanel.Size = New System.Drawing.Size(124, 394)
            Me.sidePanel.TabIndex = 2
            Me.sidePanel.WrapContents = False
            '
            'newButton
            '
            Me.newButton.Name = "newButton"
            Me.newButton.Size = New System.Drawing.Size(110, 28)
            Me.newButton.TabIndex = 0
            Me.newButton.Text = "Nuovo…"
            Me.newButton.UseVisualStyleBackColor = True
            '
            'editButton
            '
            Me.editButton.Name = "editButton"
            Me.editButton.Size = New System.Drawing.Size(110, 28)
            Me.editButton.TabIndex = 1
            Me.editButton.Text = "Modifica…"
            Me.editButton.UseVisualStyleBackColor = True
            '
            'duplicateButton
            '
            Me.duplicateButton.Name = "duplicateButton"
            Me.duplicateButton.Size = New System.Drawing.Size(110, 28)
            Me.duplicateButton.TabIndex = 2
            Me.duplicateButton.Text = "Duplica"
            Me.duplicateButton.UseVisualStyleBackColor = True
            '
            'deleteButton
            '
            Me.deleteButton.Name = "deleteButton"
            Me.deleteButton.Size = New System.Drawing.Size(110, 28)
            Me.deleteButton.TabIndex = 3
            Me.deleteButton.Text = "Elimina"
            Me.deleteButton.UseVisualStyleBackColor = True
            '
            'upButton
            '
            Me.upButton.Margin = New System.Windows.Forms.Padding(3, 15, 3, 3)
            Me.upButton.Name = "upButton"
            Me.upButton.Size = New System.Drawing.Size(110, 28)
            Me.upButton.TabIndex = 4
            Me.upButton.Text = "Su"
            Me.upButton.UseVisualStyleBackColor = True
            '
            'downButton
            '
            Me.downButton.Name = "downButton"
            Me.downButton.Size = New System.Drawing.Size(110, 28)
            Me.downButton.TabIndex = 5
            Me.downButton.Text = "Giù"
            Me.downButton.UseVisualStyleBackColor = True
            '
            'sortButton
            '
            Me.sortButton.Name = "sortButton"
            Me.sortButton.Size = New System.Drawing.Size(110, 28)
            Me.sortButton.TabIndex = 8
            Me.sortButton.Text = "Ordina A→Z"
            Me.sortButton.UseVisualStyleBackColor = True
            '
            'exportButton
            '
            Me.exportButton.Margin = New System.Windows.Forms.Padding(3, 15, 3, 3)
            Me.exportButton.Name = "exportButton"
            Me.exportButton.Size = New System.Drawing.Size(110, 28)
            Me.exportButton.TabIndex = 6
            Me.exportButton.Text = "Esporta…"
            Me.exportButton.UseVisualStyleBackColor = True
            '
            'updateButton
            '
            Me.updateButton.Name = "updateButton"
            Me.updateButton.Size = New System.Drawing.Size(110, 28)
            Me.updateButton.TabIndex = 7
            Me.updateButton.Text = "Aggiorna ora"
            Me.updateButton.UseVisualStyleBackColor = True
            '
            'bottomPanel
            '
            Me.bottomPanel.AutoSize = True
            Me.bottomPanel.Controls.Add(Me.closeButton)
            Me.bottomPanel.Controls.Add(Me.hintLabel)
            Me.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.bottomPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.bottomPanel.Name = "bottomPanel"
            Me.bottomPanel.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.bottomPanel.Size = New System.Drawing.Size(736, 42)
            Me.bottomPanel.TabIndex = 3
            '
            'closeButton
            '
            Me.closeButton.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.closeButton.Name = "closeButton"
            Me.closeButton.Size = New System.Drawing.Size(90, 28)
            Me.closeButton.TabIndex = 0
            Me.closeButton.Text = "Chiudi"
            Me.closeButton.UseVisualStyleBackColor = True
            '
            'hintLabel
            '
            Me.hintLabel.AutoSize = True
            Me.hintLabel.ForeColor = System.Drawing.SystemColors.GrayText
            Me.hintLabel.Margin = New System.Windows.Forms.Padding(3, 9, 12, 0)
            Me.hintLabel.Name = "hintLabel"
            Me.hintLabel.Size = New System.Drawing.Size(300, 15)
            Me.hintLabel.TabIndex = 1
            Me.hintLabel.Text = "Trascina qui collegamenti, programmi o file per aggiungerli."
            '
            'CatalogForm
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.CancelButton = Me.closeButton
            Me.ClientSize = New System.Drawing.Size(820, 480)
            Me.Controls.Add(Me.listView)
            Me.Controls.Add(Me.sidePanel)
            Me.Controls.Add(Me.topPanel)
            Me.Controls.Add(Me.bottomPanel)
            Me.MinimizeBox = False
            Me.MinimumSize = New System.Drawing.Size(560, 450)
            Me.Name = "CatalogForm"
            Me.Padding = New System.Windows.Forms.Padding(12)
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Elenco collegamenti"
            Me.TopMost = True
            Me.topPanel.ResumeLayout(False)
            Me.topPanel.PerformLayout()
            Me.sidePanel.ResumeLayout(False)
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
        Friend WithEvents sidePanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents newButton As System.Windows.Forms.Button
        Friend WithEvents editButton As System.Windows.Forms.Button
        Friend WithEvents duplicateButton As System.Windows.Forms.Button
        Friend WithEvents deleteButton As System.Windows.Forms.Button
        Friend WithEvents upButton As System.Windows.Forms.Button
        Friend WithEvents downButton As System.Windows.Forms.Button
        Friend WithEvents sortButton As System.Windows.Forms.Button
        Friend WithEvents exportButton As System.Windows.Forms.Button
        Friend WithEvents updateButton As System.Windows.Forms.Button
        Friend WithEvents bottomPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents closeButton As System.Windows.Forms.Button
        Friend WithEvents hintLabel As System.Windows.Forms.Label
    End Class

End Namespace
