Namespace UI

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class TrayMenus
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
        'Per modificare un menu: selezionalo nella barra dei componenti sotto la finestra.
        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Me.TrayMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
            Me.miNewFence = New System.Windows.Forms.ToolStripMenuItem()
            Me.miNewDesktopFence = New System.Windows.Forms.ToolStripMenuItem()
            Me.miNewLinksFence = New System.Windows.Forms.ToolStripMenuItem()
            Me.miNewFolderFence = New System.Windows.Forms.ToolStripMenuItem()
            Me.miHide = New System.Windows.Forms.ToolStripMenuItem()
            Me.miLock = New System.Windows.Forms.ToolStripMenuItem()
            Me.sepMain1 = New System.Windows.Forms.ToolStripSeparator()
            Me.miSaveSnapshot = New System.Windows.Forms.ToolStripMenuItem()
            Me.miRestore = New System.Windows.Forms.ToolStripMenuItem()
            Me.miManageSnapshots = New System.Windows.Forms.ToolStripMenuItem()
            Me.sepMain2 = New System.Windows.Forms.ToolStripSeparator()
            Me.miSettings = New System.Windows.Forms.ToolStripMenuItem()
            Me.miCatalog = New System.Windows.Forms.ToolStripMenuItem()
            Me.miAutostart = New System.Windows.Forms.ToolStripMenuItem()
            Me.miTrayVisible = New System.Windows.Forms.ToolStripMenuItem()
            Me.miLanguage = New System.Windows.Forms.ToolStripMenuItem()
            Me.miPublic = New System.Windows.Forms.ToolStripMenuItem()
            Me.miOpenData = New System.Windows.Forms.ToolStripMenuItem()
            Me.miAbout = New System.Windows.Forms.ToolStripMenuItem()
            Me.sepMain3 = New System.Windows.Forms.ToolStripSeparator()
            Me.miExit = New System.Windows.Forms.ToolStripMenuItem()
            Me.FenceMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
            Me.DrawMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
            Me.dmDesktop = New System.Windows.Forms.ToolStripMenuItem()
            Me.dmLinks = New System.Windows.Forms.ToolStripMenuItem()
            Me.dmFolder = New System.Windows.Forms.ToolStripMenuItem()
            Me.sepDraw1 = New System.Windows.Forms.ToolStripSeparator()
            Me.dmCancel = New System.Windows.Forms.ToolStripMenuItem()
            Me.fmConfigure = New System.Windows.Forms.ToolStripMenuItem()
            Me.fmSort = New System.Windows.Forms.ToolStripMenuItem()
            Me.sepFence1 = New System.Windows.Forms.ToolStripSeparator()
            Me.fmFrozen = New System.Windows.Forms.ToolStripMenuItem()
            Me.fmLockPosition = New System.Windows.Forms.ToolStripMenuItem()
            Me.fmLockSize = New System.Windows.Forms.ToolStripMenuItem()
            Me.sepFence2 = New System.Windows.Forms.ToolStripSeparator()
            Me.fmProgramSettings = New System.Windows.Forms.ToolStripMenuItem()
            Me.sepFence3 = New System.Windows.Forms.ToolStripSeparator()
            Me.fmNewFence = New System.Windows.Forms.ToolStripMenuItem()
            Me.fmNewLink = New System.Windows.Forms.ToolStripMenuItem()
            Me.fmNewLinkFromCatalog = New System.Windows.Forms.ToolStripMenuItem()
            Me.fmNewDesktopFence = New System.Windows.Forms.ToolStripMenuItem()
            Me.fmNewLinksFence = New System.Windows.Forms.ToolStripMenuItem()
            Me.fmNewFolderFence = New System.Windows.Forms.ToolStripMenuItem()
            Me.fmDelete = New System.Windows.Forms.ToolStripMenuItem()
            Me.fmSortByName = New System.Windows.Forms.ToolStripMenuItem()
            Me.fmSortByDateNewest = New System.Windows.Forms.ToolStripMenuItem()
            Me.fmSortByDateOldest = New System.Windows.Forms.ToolStripMenuItem()
            Me.fmSortByType = New System.Windows.Forms.ToolStripMenuItem()
            Me.fmSortByNameDesc = New System.Windows.Forms.ToolStripMenuItem()
            Me.TrayMenu.SuspendLayout()
            Me.FenceMenu.SuspendLayout()
            Me.DrawMenu.SuspendLayout()
            Me.SuspendLayout()
            '
            'TrayMenu
            '
            Me.TrayMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.miNewFence, Me.miHide, Me.miLock, Me.sepMain1, Me.miSaveSnapshot, Me.miRestore, Me.miManageSnapshots, Me.sepMain2, Me.miSettings, Me.miCatalog, Me.miAutostart, Me.miTrayVisible, Me.miLanguage, Me.miPublic, Me.miOpenData, Me.miAbout, Me.sepMain3, Me.miExit})
            Me.TrayMenu.Name = "TrayMenu"
            Me.TrayMenu.Size = New System.Drawing.Size(300, 330)
            '
            'miNewFence
            '
            Me.miNewFence.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.miNewDesktopFence, Me.miNewLinksFence, Me.miNewFolderFence})
            Me.miNewFence.Name = "miNewFence"
            Me.miNewFence.Size = New System.Drawing.Size(299, 22)
            Me.miNewFence.Text = "Nuovo contenitore"
            '
            'miNewDesktopFence
            '
            Me.miNewDesktopFence.Name = "miNewDesktopFence"
            Me.miNewDesktopFence.Size = New System.Drawing.Size(220, 22)
            Me.miNewDesktopFence.Text = "Icone del desktop"
            '
            'miNewLinksFence
            '
            Me.miNewLinksFence.Name = "miNewLinksFence"
            Me.miNewLinksFence.Size = New System.Drawing.Size(220, 22)
            Me.miNewLinksFence.Text = "Collegamenti"
            '
            'miNewFolderFence
            '
            Me.miNewFolderFence.Name = "miNewFolderFence"
            Me.miNewFolderFence.Size = New System.Drawing.Size(220, 22)
            Me.miNewFolderFence.Text = "Cartella…"
            '
            'miHide
            '
            Me.miHide.Name = "miHide"
            Me.miHide.Size = New System.Drawing.Size(299, 22)
            Me.miHide.Text = "Nascondi icone e contenitori"
            '
            'miLock
            '
            Me.miLock.Name = "miLock"
            Me.miLock.Size = New System.Drawing.Size(299, 22)
            Me.miLock.Text = "Blocca contenitori"
            '
            'sepMain1
            '
            Me.sepMain1.Name = "sepMain1"
            Me.sepMain1.Size = New System.Drawing.Size(296, 6)
            '
            'miSaveSnapshot
            '
            Me.miSaveSnapshot.Name = "miSaveSnapshot"
            Me.miSaveSnapshot.Size = New System.Drawing.Size(299, 22)
            Me.miSaveSnapshot.Text = "Salva istantanea…"
            '
            'miRestore
            '
            Me.miRestore.Name = "miRestore"
            Me.miRestore.Size = New System.Drawing.Size(299, 22)
            Me.miRestore.Text = "Ripristina istantanea"
            '
            'miManageSnapshots
            '
            Me.miManageSnapshots.Name = "miManageSnapshots"
            Me.miManageSnapshots.Size = New System.Drawing.Size(299, 22)
            Me.miManageSnapshots.Text = "Gestisci istantanee…"
            '
            'sepMain2
            '
            Me.sepMain2.Name = "sepMain2"
            Me.sepMain2.Size = New System.Drawing.Size(296, 6)
            '
            'miSettings
            '
            Me.miSettings.Name = "miSettings"
            Me.miSettings.Size = New System.Drawing.Size(299, 22)
            Me.miSettings.Text = "Impostazioni…"
            '
            'miCatalog
            '
            Me.miCatalog.Name = "miCatalog"
            Me.miCatalog.Size = New System.Drawing.Size(299, 22)
            Me.miCatalog.Text = "Elenco collegamenti…"
            '
            'miAutostart
            '
            Me.miAutostart.Name = "miAutostart"
            Me.miAutostart.Size = New System.Drawing.Size(299, 22)
            Me.miAutostart.Text = "Avvia con Windows"
            '
            'miTrayVisible
            '
            Me.miTrayVisible.Name = "miTrayVisible"
            Me.miTrayVisible.Size = New System.Drawing.Size(299, 22)
            Me.miTrayVisible.Text = "Icona sempre visibile accanto all'orologio"
            '
            'miLanguage
            '
            Me.miLanguage.Name = "miLanguage"
            Me.miLanguage.Size = New System.Drawing.Size(299, 22)
            Me.miLanguage.Text = "Lingua"
            '
            'miPublic
            '
            Me.miPublic.Name = "miPublic"
            Me.miPublic.Size = New System.Drawing.Size(299, 22)
            Me.miPublic.Text = "Consenti i contenitori per il desktop comune…"
            '
            'miOpenData
            '
            Me.miOpenData.Name = "miOpenData"
            Me.miOpenData.Size = New System.Drawing.Size(299, 22)
            Me.miOpenData.Text = "Apri la cartella dei dati"
            '
            'miAbout
            '
            Me.miAbout.Name = "miAbout"
            Me.miAbout.Size = New System.Drawing.Size(299, 22)
            Me.miAbout.Text = "Informazioni…"
            '
            'sepMain3
            '
            Me.sepMain3.Name = "sepMain3"
            Me.sepMain3.Size = New System.Drawing.Size(296, 6)
            '
            'miExit
            '
            Me.miExit.Name = "miExit"
            Me.miExit.Size = New System.Drawing.Size(299, 22)
            Me.miExit.Text = "Esci"
            '
            'DrawMenu
            '
            Me.DrawMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.dmDesktop, Me.dmLinks, Me.dmFolder, Me.sepDraw1, Me.dmCancel})
            Me.DrawMenu.Name = "DrawMenu"
            Me.DrawMenu.Size = New System.Drawing.Size(221, 98)
            '
            'dmDesktop
            '
            Me.dmDesktop.Name = "dmDesktop"
            Me.dmDesktop.Size = New System.Drawing.Size(220, 22)
            Me.dmDesktop.Text = "Nuovo contenitore di icone del desktop"
            '
            'dmLinks
            '
            Me.dmLinks.Name = "dmLinks"
            Me.dmLinks.Size = New System.Drawing.Size(220, 22)
            Me.dmLinks.Text = "Nuovo contenitore di collegamenti"
            '
            'dmFolder
            '
            Me.dmFolder.Name = "dmFolder"
            Me.dmFolder.Size = New System.Drawing.Size(220, 22)
            Me.dmFolder.Text = "Nuovo contenitore di una cartella…"
            '
            'sepDraw1
            '
            Me.sepDraw1.Name = "sepDraw1"
            Me.sepDraw1.Size = New System.Drawing.Size(217, 6)
            '
            'dmCancel
            '
            Me.dmCancel.Name = "dmCancel"
            Me.dmCancel.Size = New System.Drawing.Size(220, 22)
            Me.dmCancel.Text = "Annulla"
            '
            'FenceMenu
            '
            Me.FenceMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.fmConfigure, Me.fmNewLink, Me.fmNewLinkFromCatalog, Me.fmSort, Me.sepFence1, Me.fmFrozen, Me.fmLockPosition, Me.fmLockSize, Me.sepFence2, Me.fmProgramSettings, Me.sepFence3, Me.fmNewFence, Me.fmDelete})
            Me.FenceMenu.Name = "FenceMenu"
            Me.FenceMenu.Size = New System.Drawing.Size(300, 214)
            '
            'fmConfigure
            '
            Me.fmConfigure.Name = "fmConfigure"
            Me.fmConfigure.Size = New System.Drawing.Size(299, 22)
            Me.fmConfigure.Text = "Configura contenitore…"
            '
            'fmSort
            '
            Me.fmSort.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.fmSortByName, Me.fmSortByNameDesc, Me.fmSortByDateNewest, Me.fmSortByDateOldest, Me.fmSortByType})
            Me.fmSort.Name = "fmSort"
            Me.fmSort.Size = New System.Drawing.Size(299, 22)
            Me.fmSort.Text = "Ordina"
            '
            'sepFence1
            '
            Me.sepFence1.Name = "sepFence1"
            Me.sepFence1.Size = New System.Drawing.Size(296, 6)
            '
            'fmFrozen
            '
            Me.fmFrozen.Name = "fmFrozen"
            Me.fmFrozen.Size = New System.Drawing.Size(299, 22)
            Me.fmFrozen.Text = "Congela il contenuto"
            '
            'fmLockPosition
            '
            Me.fmLockPosition.Name = "fmLockPosition"
            Me.fmLockPosition.Size = New System.Drawing.Size(299, 22)
            Me.fmLockPosition.Text = "Blocca posizione"
            '
            'fmLockSize
            '
            Me.fmLockSize.Name = "fmLockSize"
            Me.fmLockSize.Size = New System.Drawing.Size(299, 22)
            Me.fmLockSize.Text = "Blocca dimensione"
            '
            'sepFence2
            '
            Me.sepFence2.Name = "sepFence2"
            Me.sepFence2.Size = New System.Drawing.Size(296, 6)
            '
            'fmProgramSettings
            '
            Me.fmProgramSettings.Name = "fmProgramSettings"
            Me.fmProgramSettings.Size = New System.Drawing.Size(299, 22)
            Me.fmProgramSettings.Text = "Impostazioni del programma…"
            '
            'sepFence3
            '
            Me.sepFence3.Name = "sepFence3"
            Me.sepFence3.Size = New System.Drawing.Size(296, 6)
            '
            'fmNewLink
            '
            Me.fmNewLink.Name = "fmNewLink"
            Me.fmNewLink.Size = New System.Drawing.Size(299, 22)
            Me.fmNewLink.Text = "Nuovo collegamento…"
            '
            'fmNewLinkFromCatalog
            '
            Me.fmNewLinkFromCatalog.Name = "fmNewLinkFromCatalog"
            Me.fmNewLinkFromCatalog.Size = New System.Drawing.Size(299, 22)
            Me.fmNewLinkFromCatalog.Text = "Nuovo collegamento da elenco…"
            '
            'fmNewFence
            '
            Me.fmNewFence.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.fmNewDesktopFence, Me.fmNewLinksFence, Me.fmNewFolderFence})
            Me.fmNewFence.Name = "fmNewFence"
            Me.fmNewFence.Size = New System.Drawing.Size(299, 22)
            Me.fmNewFence.Text = "Nuovo contenitore"
            '
            'fmNewDesktopFence
            '
            Me.fmNewDesktopFence.Name = "fmNewDesktopFence"
            Me.fmNewDesktopFence.Size = New System.Drawing.Size(220, 22)
            Me.fmNewDesktopFence.Text = "Icone del desktop"
            '
            'fmNewLinksFence
            '
            Me.fmNewLinksFence.Name = "fmNewLinksFence"
            Me.fmNewLinksFence.Size = New System.Drawing.Size(220, 22)
            Me.fmNewLinksFence.Text = "Collegamenti"
            '
            'fmNewFolderFence
            '
            Me.fmNewFolderFence.Name = "fmNewFolderFence"
            Me.fmNewFolderFence.Size = New System.Drawing.Size(220, 22)
            Me.fmNewFolderFence.Text = "Cartella…"
            '
            'fmDelete
            '
            Me.fmDelete.Name = "fmDelete"
            Me.fmDelete.Size = New System.Drawing.Size(299, 22)
            Me.fmDelete.Text = "Elimina contenitore"
            '
            'fmSortByName
            '
            Me.fmSortByName.Name = "fmSortByName"
            Me.fmSortByName.Size = New System.Drawing.Size(299, 22)
            Me.fmSortByName.Text = "Per nome"
            '
            'fmSortByDateNewest
            '
            Me.fmSortByDateNewest.Name = "fmSortByDateNewest"
            Me.fmSortByDateNewest.Size = New System.Drawing.Size(299, 22)
            Me.fmSortByDateNewest.Text = "Per data di creazione (dal più recente)"
            '
            'fmSortByDateOldest
            '
            Me.fmSortByDateOldest.Name = "fmSortByDateOldest"
            Me.fmSortByDateOldest.Size = New System.Drawing.Size(299, 22)
            Me.fmSortByDateOldest.Text = "Per data di creazione (dal meno recente)"
            '
            'fmSortByType
            '
            Me.fmSortByType.Name = "fmSortByType"
            Me.fmSortByType.Size = New System.Drawing.Size(299, 22)
            Me.fmSortByType.Text = "Per tipo"
            '
            'fmSortByNameDesc
            '
            Me.fmSortByNameDesc.Name = "fmSortByNameDesc"
            Me.fmSortByNameDesc.Size = New System.Drawing.Size(299, 22)
            Me.fmSortByNameDesc.Text = "Per nome (decrescente)"
            '
            'TrayMenus
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.ClientSize = New System.Drawing.Size(400, 200)
            Me.Name = "TrayMenus"
            Me.ShowInTaskbar = False
            Me.Text = "Menu dell'icona vicino all'orologio (finestra mai mostrata)"
            Me.TrayMenu.ResumeLayout(False)
            Me.FenceMenu.ResumeLayout(False)
            Me.DrawMenu.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents TrayMenu As System.Windows.Forms.ContextMenuStrip
        Friend WithEvents FenceMenu As System.Windows.Forms.ContextMenuStrip
        Friend WithEvents DrawMenu As System.Windows.Forms.ContextMenuStrip
        Friend WithEvents dmDesktop As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents dmLinks As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents dmFolder As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents sepDraw1 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents dmCancel As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents miNewFence As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents miNewDesktopFence As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents miNewLinksFence As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents miNewFolderFence As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents miHide As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents miLock As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents sepMain1 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents miSaveSnapshot As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents miRestore As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents miManageSnapshots As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents sepMain2 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents miSettings As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents miCatalog As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents miAutostart As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents miTrayVisible As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents miLanguage As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents miPublic As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents miOpenData As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents miAbout As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents sepMain3 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents miExit As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmConfigure As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmSort As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents sepFence1 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents fmFrozen As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmLockPosition As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmLockSize As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents sepFence2 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents fmProgramSettings As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents sepFence3 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents fmNewFence As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmNewLink As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmNewLinkFromCatalog As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmNewDesktopFence As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmNewLinksFence As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmNewFolderFence As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmDelete As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmSortByName As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmSortByDateNewest As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmSortByDateOldest As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmSortByType As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmSortByNameDesc As System.Windows.Forms.ToolStripMenuItem
    End Class

End Namespace
