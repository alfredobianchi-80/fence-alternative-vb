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
            components = New System.ComponentModel.Container()
            TrayMenu = New System.Windows.Forms.ContextMenuStrip(components)
            miNewFence = New System.Windows.Forms.ToolStripMenuItem()
            miNewDesktopFence = New System.Windows.Forms.ToolStripMenuItem()
            miNewLinksFence = New System.Windows.Forms.ToolStripMenuItem()
            miNewFolderFence = New System.Windows.Forms.ToolStripMenuItem()
            miHide = New System.Windows.Forms.ToolStripMenuItem()
            miLock = New System.Windows.Forms.ToolStripMenuItem()
            sepMain1 = New System.Windows.Forms.ToolStripSeparator()
            miSaveSnapshot = New System.Windows.Forms.ToolStripMenuItem()
            miRestore = New System.Windows.Forms.ToolStripMenuItem()
            miRestoreBase = New System.Windows.Forms.ToolStripMenuItem()
            miManageSnapshots = New System.Windows.Forms.ToolStripMenuItem()
            sepMain2 = New System.Windows.Forms.ToolStripSeparator()
            miSettings = New System.Windows.Forms.ToolStripMenuItem()
            miCatalog = New System.Windows.Forms.ToolStripMenuItem()
            miAutostart = New System.Windows.Forms.ToolStripMenuItem()
            miTrayVisible = New System.Windows.Forms.ToolStripMenuItem()
            miLanguage = New System.Windows.Forms.ToolStripMenuItem()
            miPublic = New System.Windows.Forms.ToolStripMenuItem()
            miOpenData = New System.Windows.Forms.ToolStripMenuItem()
            miAbout = New System.Windows.Forms.ToolStripMenuItem()
            sepMain3 = New System.Windows.Forms.ToolStripSeparator()
            miExit = New System.Windows.Forms.ToolStripMenuItem()
            FenceMenu = New System.Windows.Forms.ContextMenuStrip(components)
            fmConfigure = New System.Windows.Forms.ToolStripMenuItem()
            fmNewLink = New System.Windows.Forms.ToolStripMenuItem()
            fmNewLinkFromCatalog = New System.Windows.Forms.ToolStripMenuItem()
            fmSort = New System.Windows.Forms.ToolStripMenuItem()
            fmSortByName = New System.Windows.Forms.ToolStripMenuItem()
            fmSortByNameDesc = New System.Windows.Forms.ToolStripMenuItem()
            fmSortByDateNewest = New System.Windows.Forms.ToolStripMenuItem()
            fmSortByDateOldest = New System.Windows.Forms.ToolStripMenuItem()
            fmSortByType = New System.Windows.Forms.ToolStripMenuItem()
            fmSortByModifiedNewest = New System.Windows.Forms.ToolStripMenuItem()
            fmSortByModifiedOldest = New System.Windows.Forms.ToolStripMenuItem()
            fmView = New System.Windows.Forms.ToolStripMenuItem()
            fmViewIcons = New System.Windows.Forms.ToolStripMenuItem()
            fmViewDetails = New System.Windows.Forms.ToolStripMenuItem()
            sepFence1 = New System.Windows.Forms.ToolStripSeparator()
            fmFrozen = New System.Windows.Forms.ToolStripMenuItem()
            fmLockPosition = New System.Windows.Forms.ToolStripMenuItem()
            fmLockSize = New System.Windows.Forms.ToolStripMenuItem()
            sepFence2 = New System.Windows.Forms.ToolStripSeparator()
            fmProgramSettings = New System.Windows.Forms.ToolStripMenuItem()
            fmRestoreBase = New System.Windows.Forms.ToolStripMenuItem()
            sepFence3 = New System.Windows.Forms.ToolStripSeparator()
            fmNewFence = New System.Windows.Forms.ToolStripMenuItem()
            fmNewDesktopFence = New System.Windows.Forms.ToolStripMenuItem()
            fmNewLinksFence = New System.Windows.Forms.ToolStripMenuItem()
            fmNewFolderFence = New System.Windows.Forms.ToolStripMenuItem()
            fmDelete = New System.Windows.Forms.ToolStripMenuItem()
            DrawMenu = New System.Windows.Forms.ContextMenuStrip(components)
            dmDesktop = New System.Windows.Forms.ToolStripMenuItem()
            dmLinks = New System.Windows.Forms.ToolStripMenuItem()
            dmFolder = New System.Windows.Forms.ToolStripMenuItem()
            sepDraw1 = New System.Windows.Forms.ToolStripSeparator()
            dmCancel = New System.Windows.Forms.ToolStripMenuItem()
            sepMain4 = New System.Windows.Forms.ToolStripSeparator()
            sepMain5 = New System.Windows.Forms.ToolStripSeparator()
            sepMain6 = New System.Windows.Forms.ToolStripSeparator()
            TrayMenu.SuspendLayout()
            FenceMenu.SuspendLayout()
            DrawMenu.SuspendLayout()
            SuspendLayout()
            ' 
            ' TrayMenu
            ' 
            TrayMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {miNewFence, miHide, miLock, sepMain1, miSaveSnapshot, miRestore, miRestoreBase, miManageSnapshots, sepMain2, miCatalog, sepMain3, miSettings, sepMain4, miAutostart, miTrayVisible, miLanguage, miPublic, sepMain5, miOpenData, miAbout, sepMain6, miExit})
            TrayMenu.Name = "TrayMenu"
            TrayMenu.Size = New System.Drawing.Size(319, 392)
            ' 
            ' miNewFence
            ' 
            miNewFence.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {miNewDesktopFence, miNewLinksFence, miNewFolderFence})
            miNewFence.Name = "miNewFence"
            miNewFence.Size = New System.Drawing.Size(318, 22)
            miNewFence.Text = "Nuovo contenitore"
            ' 
            ' miNewDesktopFence
            ' 
            miNewDesktopFence.Name = "miNewDesktopFence"
            miNewDesktopFence.Size = New System.Drawing.Size(167, 22)
            miNewDesktopFence.Text = "Icone del desktop"
            ' 
            ' miNewLinksFence
            ' 
            miNewLinksFence.Name = "miNewLinksFence"
            miNewLinksFence.Size = New System.Drawing.Size(167, 22)
            miNewLinksFence.Text = "Collegamenti"
            ' 
            ' miNewFolderFence
            ' 
            miNewFolderFence.Name = "miNewFolderFence"
            miNewFolderFence.Size = New System.Drawing.Size(167, 22)
            miNewFolderFence.Text = "Cartella…"
            ' 
            ' miHide
            ' 
            miHide.Name = "miHide"
            miHide.Size = New System.Drawing.Size(318, 22)
            miHide.Text = "Nascondi icone e contenitori"
            ' 
            ' miLock
            ' 
            miLock.Name = "miLock"
            miLock.Size = New System.Drawing.Size(318, 22)
            miLock.Text = "Blocca contenitori"
            ' 
            ' sepMain1
            ' 
            sepMain1.Name = "sepMain1"
            sepMain1.Size = New System.Drawing.Size(315, 6)
            ' 
            ' miSaveSnapshot
            ' 
            miSaveSnapshot.Name = "miSaveSnapshot"
            miSaveSnapshot.Size = New System.Drawing.Size(318, 22)
            miSaveSnapshot.Text = "Salva istantanea…"
            ' 
            ' miRestore
            ' 
            miRestore.Name = "miRestore"
            miRestore.Size = New System.Drawing.Size(318, 22)
            miRestore.Text = "Ripristina istantanea"
            ' 
            ' miRestoreBase
            ' 
            miRestoreBase.Name = "miRestoreBase"
            miRestoreBase.Size = New System.Drawing.Size(318, 22)
            miRestoreBase.Text = "Ripristina istantanea di base"
            ' 
            ' miManageSnapshots
            ' 
            miManageSnapshots.Name = "miManageSnapshots"
            miManageSnapshots.Size = New System.Drawing.Size(318, 22)
            miManageSnapshots.Text = "Gestisci istantanee…"
            ' 
            ' sepMain2
            ' 
            sepMain2.Name = "sepMain2"
            sepMain2.Size = New System.Drawing.Size(315, 6)
            ' 
            ' miSettings
            ' 
            miSettings.Name = "miSettings"
            miSettings.Size = New System.Drawing.Size(318, 22)
            miSettings.Text = "Impostazioni…"
            ' 
            ' miCatalog
            ' 
            miCatalog.Name = "miCatalog"
            miCatalog.Size = New System.Drawing.Size(318, 22)
            miCatalog.Text = "Elenco collegamenti…"
            ' 
            ' miAutostart
            ' 
            miAutostart.Name = "miAutostart"
            miAutostart.Size = New System.Drawing.Size(318, 22)
            miAutostart.Text = "Avvia con Windows"
            ' 
            ' miTrayVisible
            ' 
            miTrayVisible.Name = "miTrayVisible"
            miTrayVisible.Size = New System.Drawing.Size(318, 22)
            miTrayVisible.Text = "Icona sempre visibile accanto all'orologio"
            ' 
            ' miLanguage
            ' 
            miLanguage.Name = "miLanguage"
            miLanguage.Size = New System.Drawing.Size(318, 22)
            miLanguage.Text = "Lingua"
            ' 
            ' miPublic
            ' 
            miPublic.Name = "miPublic"
            miPublic.Size = New System.Drawing.Size(318, 22)
            miPublic.Text = "Consenti i contenitori per il desktop comune…"
            ' 
            ' miOpenData
            ' 
            miOpenData.Name = "miOpenData"
            miOpenData.Size = New System.Drawing.Size(318, 22)
            miOpenData.Text = "Apri la cartella dei dati"
            ' 
            ' miAbout
            ' 
            miAbout.Name = "miAbout"
            miAbout.Size = New System.Drawing.Size(318, 22)
            miAbout.Text = "Informazioni…"
            ' 
            ' sepMain3
            ' 
            sepMain3.Name = "sepMain3"
            sepMain3.Size = New System.Drawing.Size(315, 6)
            ' 
            ' miExit
            ' 
            miExit.Name = "miExit"
            miExit.Size = New System.Drawing.Size(318, 22)
            miExit.Text = "Esci"
            ' 
            ' FenceMenu
            ' 
            FenceMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {fmConfigure, fmNewLink, fmNewLinkFromCatalog, fmSort, fmView, sepFence1, fmFrozen, fmLockPosition, fmLockSize, sepFence2, fmProgramSettings, fmRestoreBase, sepFence3, fmNewFence, fmDelete})
            FenceMenu.Name = "FenceMenu"
            FenceMenu.Size = New System.Drawing.Size(250, 242)
            ' 
            ' fmConfigure
            ' 
            fmConfigure.Name = "fmConfigure"
            fmConfigure.Size = New System.Drawing.Size(249, 22)
            fmConfigure.Text = "Configura contenitore…"
            ' 
            ' fmNewLink
            ' 
            fmNewLink.Name = "fmNewLink"
            fmNewLink.Size = New System.Drawing.Size(249, 22)
            fmNewLink.Text = "Nuovo collegamento…"
            ' 
            ' fmNewLinkFromCatalog
            ' 
            fmNewLinkFromCatalog.Name = "fmNewLinkFromCatalog"
            fmNewLinkFromCatalog.Size = New System.Drawing.Size(249, 22)
            fmNewLinkFromCatalog.Text = "Nuovo collegamento da elenco…"
            ' 
            ' fmSort
            ' 
            fmSort.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {fmSortByName, fmSortByNameDesc, fmSortByDateNewest, fmSortByDateOldest, fmSortByModifiedNewest, fmSortByModifiedOldest, fmSortByType})
            fmSort.Name = "fmSort"
            fmSort.Size = New System.Drawing.Size(249, 22)
            fmSort.Text = "Ordina"
            ' 
            ' fmSortByName
            ' 
            fmSortByName.Name = "fmSortByName"
            fmSortByName.Size = New System.Drawing.Size(286, 22)
            fmSortByName.Text = "Per nome"
            ' 
            ' fmSortByNameDesc
            ' 
            fmSortByNameDesc.Name = "fmSortByNameDesc"
            fmSortByNameDesc.Size = New System.Drawing.Size(286, 22)
            fmSortByNameDesc.Text = "Per nome (decrescente)"
            ' 
            ' fmSortByDateNewest
            ' 
            fmSortByDateNewest.Name = "fmSortByDateNewest"
            fmSortByDateNewest.Size = New System.Drawing.Size(286, 22)
            fmSortByDateNewest.Text = "Per data di creazione (dal più recente)"
            ' 
            ' fmSortByDateOldest
            ' 
            fmSortByDateOldest.Name = "fmSortByDateOldest"
            fmSortByDateOldest.Size = New System.Drawing.Size(286, 22)
            fmSortByDateOldest.Text = "Per data di creazione (dal meno recente)"
            ' 
            ' fmSortByType
            ' 
            fmSortByType.Name = "fmSortByType"
            fmSortByType.Size = New System.Drawing.Size(286, 22)
            fmSortByType.Text = "Per tipo"
            ' 
            ' fmSortByModifiedNewest
            ' 
            fmSortByModifiedNewest.Name = "fmSortByModifiedNewest"
            fmSortByModifiedNewest.Size = New System.Drawing.Size(286, 22)
            fmSortByModifiedNewest.Text = "Per data di modifica (dal più recente)"
            ' 
            ' fmSortByModifiedOldest
            ' 
            fmSortByModifiedOldest.Name = "fmSortByModifiedOldest"
            fmSortByModifiedOldest.Size = New System.Drawing.Size(286, 22)
            fmSortByModifiedOldest.Text = "Per data di modifica (dal meno recente)"
            ' 
            ' fmView
            ' 
            fmView.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {fmViewIcons, fmViewDetails})
            fmView.Name = "fmView"
            fmView.Size = New System.Drawing.Size(249, 22)
            fmView.Text = "Visualizza"
            ' 
            ' fmViewIcons
            ' 
            fmViewIcons.Name = "fmViewIcons"
            fmViewIcons.Size = New System.Drawing.Size(180, 22)
            fmViewIcons.Text = "Icone"
            ' 
            ' fmViewDetails
            ' 
            fmViewDetails.Name = "fmViewDetails"
            fmViewDetails.Size = New System.Drawing.Size(180, 22)
            fmViewDetails.Text = "Dettagli"
            ' 
            ' sepFence1
            ' 
            sepFence1.Name = "sepFence1"
            sepFence1.Size = New System.Drawing.Size(246, 6)
            ' 
            ' fmFrozen
            ' 
            fmFrozen.Name = "fmFrozen"
            fmFrozen.Size = New System.Drawing.Size(249, 22)
            fmFrozen.Text = "Congela il contenuto"
            ' 
            ' fmLockPosition
            ' 
            fmLockPosition.Name = "fmLockPosition"
            fmLockPosition.Size = New System.Drawing.Size(249, 22)
            fmLockPosition.Text = "Blocca posizione"
            ' 
            ' fmLockSize
            ' 
            fmLockSize.Name = "fmLockSize"
            fmLockSize.Size = New System.Drawing.Size(249, 22)
            fmLockSize.Text = "Blocca dimensione"
            ' 
            ' sepFence2
            ' 
            sepFence2.Name = "sepFence2"
            sepFence2.Size = New System.Drawing.Size(246, 6)
            ' 
            ' fmProgramSettings
            ' 
            fmProgramSettings.Name = "fmProgramSettings"
            fmProgramSettings.Size = New System.Drawing.Size(249, 22)
            fmProgramSettings.Text = "Impostazioni del programma…"
            ' 
            ' fmRestoreBase
            ' 
            fmRestoreBase.Name = "fmRestoreBase"
            fmRestoreBase.Size = New System.Drawing.Size(249, 22)
            fmRestoreBase.Text = "Ripristina istantanea di base"
            ' 
            ' sepFence3
            ' 
            sepFence3.Name = "sepFence3"
            sepFence3.Size = New System.Drawing.Size(246, 6)
            ' 
            ' fmNewFence
            ' 
            fmNewFence.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {fmNewDesktopFence, fmNewLinksFence, fmNewFolderFence})
            fmNewFence.Name = "fmNewFence"
            fmNewFence.Size = New System.Drawing.Size(249, 22)
            fmNewFence.Text = "Nuovo contenitore"
            ' 
            ' fmNewDesktopFence
            ' 
            fmNewDesktopFence.Name = "fmNewDesktopFence"
            fmNewDesktopFence.Size = New System.Drawing.Size(167, 22)
            fmNewDesktopFence.Text = "Icone del desktop"
            ' 
            ' fmNewLinksFence
            ' 
            fmNewLinksFence.Name = "fmNewLinksFence"
            fmNewLinksFence.Size = New System.Drawing.Size(167, 22)
            fmNewLinksFence.Text = "Collegamenti"
            ' 
            ' fmNewFolderFence
            ' 
            fmNewFolderFence.Name = "fmNewFolderFence"
            fmNewFolderFence.Size = New System.Drawing.Size(167, 22)
            fmNewFolderFence.Text = "Cartella…"
            ' 
            ' fmDelete
            ' 
            fmDelete.Name = "fmDelete"
            fmDelete.Size = New System.Drawing.Size(249, 22)
            fmDelete.Text = "Elimina contenitore"
            ' 
            ' DrawMenu
            ' 
            DrawMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {dmDesktop, dmLinks, dmFolder, sepDraw1, dmCancel})
            DrawMenu.Name = "DrawMenu"
            DrawMenu.Size = New System.Drawing.Size(284, 98)
            ' 
            ' dmDesktop
            ' 
            dmDesktop.Name = "dmDesktop"
            dmDesktop.Size = New System.Drawing.Size(283, 22)
            dmDesktop.Text = "Nuovo contenitore di icone del desktop"
            ' 
            ' dmLinks
            ' 
            dmLinks.Name = "dmLinks"
            dmLinks.Size = New System.Drawing.Size(283, 22)
            dmLinks.Text = "Nuovo contenitore di collegamenti"
            ' 
            ' dmFolder
            ' 
            dmFolder.Name = "dmFolder"
            dmFolder.Size = New System.Drawing.Size(283, 22)
            dmFolder.Text = "Nuovo contenitore di una cartella…"
            ' 
            ' sepDraw1
            ' 
            sepDraw1.Name = "sepDraw1"
            sepDraw1.Size = New System.Drawing.Size(280, 6)
            ' 
            ' dmCancel
            ' 
            dmCancel.Name = "dmCancel"
            dmCancel.Size = New System.Drawing.Size(283, 22)
            dmCancel.Text = "Annulla"
            ' 
            ' sepMain4
            ' 
            sepMain4.Name = "sepMain4"
            sepMain4.Size = New System.Drawing.Size(315, 6)
            ' 
            ' sepMain5
            ' 
            sepMain5.Name = "sepMain5"
            sepMain5.Size = New System.Drawing.Size(315, 6)
            ' 
            ' sepMain6
            ' 
            sepMain6.Name = "sepMain6"
            sepMain6.Size = New System.Drawing.Size(315, 6)
            ' 
            ' TrayMenus
            ' 
            AutoScaleDimensions = New System.Drawing.SizeF(96F, 96F)
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            ClientSize = New System.Drawing.Size(400, 200)
            Name = "TrayMenus"
            ShowInTaskbar = False
            Text = "Menu dell'icona vicino all'orologio (finestra mai mostrata)"
            TrayMenu.ResumeLayout(False)
            FenceMenu.ResumeLayout(False)
            DrawMenu.ResumeLayout(False)
            ResumeLayout(False)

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
        Friend WithEvents miRestoreBase As System.Windows.Forms.ToolStripMenuItem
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
        Friend WithEvents fmRestoreBase As System.Windows.Forms.ToolStripMenuItem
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
        Friend WithEvents fmSortByModifiedNewest As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmSortByModifiedOldest As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmView As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmViewIcons As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmViewDetails As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents fmSortByNameDesc As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents sepMain4 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents sepMain5 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents sepMain6 As System.Windows.Forms.ToolStripSeparator
    End Class

End Namespace
