Imports System
Imports System.Windows.Forms
Imports FenceAlternative.Localization

Namespace UI

    ''' <summary>
    ''' I due menu dell'icona vicino all'orologio: quello principale (<see cref="TrayMenu"/>) e quello di un
    ''' contenitore (<see cref="FenceMenu"/>). Stanno in una finestra solo per poterli modificare con l'editor
    ''' grafico di Visual Studio: la finestra non viene mai mostrata (né creata in Windows), si usano solo i menu.
    ''' Cosa fanno le voci lo decide <see cref="TrayApp"/>; qui ci sono solo voci e testi.
    ''' </summary>
    ''' <remarks>Voci e ordine in TrayMenus.Designer.vb (modificabile con l'editor grafico).</remarks>
    Friend NotInheritable Class TrayMenus

        Public Sub New()
            InitializeComponent()
            ApplyTexts()
        End Sub

        ''' <summary>Testi nella lingua scelta (quelli nell'editor grafico sono solo di prova). Richiamato al cambio di lingua.</summary>
        Public Sub ApplyTexts()
            ' menu principale
            miNewFence.Text = L.T("menu.newFence")
            miNewDesktopFence.Text = L.T("menu.newDesktopFence")
            miNewLinksFence.Text = L.T("menu.newLinksFence")
            miNewFolderFence.Text = L.T("menu.newFolderFence")
            miHide.Text = L.T("menu.hideAll")
            miLock.Text = L.T("menu.lock")
            miSaveSnapshot.Text = L.T("menu.saveSnapshot")
            miRestore.Text = L.T("menu.restoreSnapshot")
            miRestoreBase.Text = L.T("menu.restoreBase")
            miManageSnapshots.Text = L.T("menu.manageSnapshots")
            miSettings.Text = L.T("menu.settings")
            miCatalog.Text = L.T("menu.catalog")
            miAutostart.Text = L.T("menu.autostart")
            miTrayVisible.Text = L.T("menu.trayAlwaysVisible")
            miLanguage.Text = L.T("menu.language")
            miPublic.Text = L.T("menu.publicDesktop")
            miOpenData.Text = L.T("menu.openData")
            miAbout.Text = L.T("menu.about")
            miExit.Text = L.T("menu.exit")

            ' menu del contenitore (le altre opzioni sono nella finestra "Configura contenitore")
            fmConfigure.Text = L.T("fence.configure")
            fmNewLink.Text = L.T("links.newLink")
            fmNewLinkFromCatalog.Text = L.T("links.newFromCatalog")
            fmSort.Text = L.T("fence.sort")
            fmSortByName.Text = L.T("fence.sortName")
            fmSortByDateNewest.Text = L.T("fence.sortDateNewest")
            fmSortByDateOldest.Text = L.T("fence.sortDateOldest")
            fmSortByType.Text = L.T("fence.sortType")
            fmSortByNameDesc.Text = L.T("fence.sortNameDesc")
            fmSortByModifiedNewest.Text = L.T("fence.sortModifiedNewest")
            fmSortByModifiedOldest.Text = L.T("fence.sortModifiedOldest")
            fmView.Text = L.T("fence.view")
            fmViewIcons.Text = L.T("fence.viewIcons")
            fmViewDetails.Text = L.T("fence.viewDetails")
            fmFrozen.Text = L.T("fence.frozen")
            fmLockPosition.Text = L.T("fence.lockPosition")
            fmLockSize.Text = L.T("fence.lockSize")
            fmProgramSettings.Text = L.T("fence.programSettings")
            fmRestoreBase.Text = L.T("menu.restoreBase")
            fmNewFence.Text = L.T("menu.newFence")
            fmNewDesktopFence.Text = L.T("menu.newDesktopFence")
            fmNewLinksFence.Text = L.T("menu.newLinksFence")
            fmNewFolderFence.Text = L.T("menu.newFolderFence")
            fmDelete.Text = L.T("fence.delete")

            ' menu del rettangolo disegnato col tasto destro
            dmDesktop.Text = L.T("draw.desktop")
            dmLinks.Text = L.T("draw.links")
            dmFolder.Text = L.T("draw.folder")
            dmCancel.Text = L.T("common.cancel")
        End Sub

    End Class

End Namespace
