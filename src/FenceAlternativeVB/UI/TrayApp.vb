Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports FenceAlternative.Desktop
Imports FenceAlternative.Fences
Imports FenceAlternative.Localization
Imports FenceAlternative.Model
Imports FenceAlternative.Shell
Imports FenceAlternative.Util
Imports FenceAlternative.Native.Win32

Namespace UI

    ''' <summary>Icona nell'area di notifica, menu e collegamento fra interfaccia e gestore dei contenitori.</summary>
    Friend NotInheritable Class TrayApp
        Inherits ApplicationContext

        Private ReadOnly _manager As New FenceManager()
        Private ReadOnly _tray As NotifyIcon
        ''' <summary>Menu dell'icona (principale e del contenitore), modificabili con l'editor grafico in TrayMenus.</summary>
        Private ReadOnly _menus As New TrayMenus()
        Private ReadOnly _messages As MessageWindow
        Private ReadOnly _icon As Icon
        Private _menuFence As Fence

        Private ReadOnly _trayPromoteTimer As New System.Windows.Forms.Timer() With {.Interval = 5000}
        Private _trayPromoteAttempts As Integer

        ''' <param name="startupCommand">Comando dal menu del desktop con cui il programma è stato avviato, o null.</param>
        Public Sub New(Optional startupCommand As String = Nothing)
            _icon = AppIcon.Get(SystemInformation.SmallIconSize)
            WireMainMenu()
            WireFenceMenu()
            FillLanguageMenu()
            FillRestoreMenu()
            AddHandler _menus.TrayMenu.Opening, Sub(s, e)
                                          RefreshMenuState()
                                          FillRestoreMenu()
                                          FillLanguageMenu()
                                      End Sub
            AddHandler L.Changed, AddressOf OnLanguageChanged
            _tray = New NotifyIcon With {.Icon = _icon, .Text = Program.DisplayName, .ContextMenuStrip = _menus.TrayMenu, .Visible = True}
            AddHandler _tray.DoubleClick, Sub(s, e) _manager.ToggleHidden()

            _messages = New MessageWindow()
            AddHandler _messages.ExplorerRestarted, AddressOf _manager.OnExplorerRestarted
            AddHandler _messages.DisplayChanged, AddressOf _manager.OnDisplayChanged
            AddHandler _messages.SessionEnding, Sub() _manager.ShutdownForSessionEnd()
            ' comandi dal menu del desktop: eseguiti dopo aver risposto al messaggio (il mittente non resta in attesa)
            AddHandler _messages.CommandReceived, Sub(cmd) System.Threading.SynchronizationContext.Current?.Post(Sub(state) ExecuteCommand(cmd), Nothing)

            ' Le richieste arrivano dentro i messaggi della cornice: le eseguo subito dopo, fuori dal WndProc.
            Dim ui = System.Threading.SynchronizationContext.Current
            AddHandler _manager.FenceMenuRequested, Sub(f, p) ui.Post(Sub(state) ShowFenceMenu(f, p), Nothing)
            AddHandler _manager.FenceRenameRequested, Sub(f) ui.Post(Sub(state) RenameFence(f), Nothing)
            AddHandler _manager.FreePositioningChanged, AddressOf OnFreePositioningChanged
            AddHandler _manager.ItemRenameRequested, AddressOf RenameItem
            AddHandler _manager.ProgramEditRequested, Sub(f, id) ShowLinkItemForm(f, id)
            AddHandler _manager.SearchRequested, AddressOf ShowSearch
            AddHandler _manager.FenceDrawing, AddressOf OnFenceDrawing
            AddHandler _manager.FenceDrawn, AddressOf OnFenceDrawn
            AddHandler _manager.CustomIconRequested, AddressOf ChangeCustomIcon
            AddHandler _manager.PublicAccessRequested, Sub(f, items, index)
                                                           If GrantPublicAccess(askFirst:=True) Then _manager.AddItems(f, items, index)
                                                       End Sub
            AddHandler _manager.Notice, Sub(text) _tray.ShowBalloonTip(10000, Program.DisplayName, text, ToolTipIcon.Info)
            AddHandler _manager.StateChanged, AddressOf RefreshMenuState

            _manager.Start(AddressOf AskShowHidden)
            If Not _manager.IsConnected Then
                _tray.ShowBalloonTip(5000, Program.DisplayName, L.T("tray.notResponding"), ToolTipIcon.Warning)
            End If
            RefreshMenuState()

            ' icona sempre visibile: Windows registra l'icona solo dopo che è comparsa, quindi si riprova
            ' qualche volta nei primi secondi (senza aprire finestre all'avvio)
            AddHandler _trayPromoteTimer.Tick, Sub(s, e)
                                                   If Not _manager.Settings.TrayIconAlwaysVisible OrElse TrayIconPromotion.TrySet(True) Then
                                                       _trayPromoteTimer.Stop()
                                                       Return
                                                   End If
                                                   _trayPromoteAttempts += 1
                                                   If _trayPromoteAttempts >= 6 Then _trayPromoteTimer.Stop()
                                               End Sub
            If _manager.Settings.TrayIconAlwaysVisible Then _trayPromoteTimer.Start()

            ' voce nel menu del clic destro sul desktop (riscritta a ogni avvio: percorso dell'exe e lingua)
            DesktopContextMenu.Apply(_manager.Settings.DesktopMenuEnabled)

            If startupCommand IsNot Nothing Then
                System.Threading.SynchronizationContext.Current?.Post(Sub(state) ExecuteCommand(startupCommand), Nothing)
            End If
        End Sub

        ''' <summary>Esegue un comando arrivato dal menu del clic destro sul desktop.</summary>
        Private Sub ExecuteCommand(command As String)
            Log.Info($"Comando dal menu del desktop: {command}")
            Select Case command
                Case CommandRelay.NewFence, CommandRelay.NewLinksFence, CommandRelay.NewFolderFence
                    ' dove si è aperto il menu del desktop (ultimo clic destro), altrimenti dove si trova il mouse
                    Dim at As Point = If(_manager.RecentRightClick, Cursor.Position)
                    Dim kind = If(command = CommandRelay.NewLinksFence, FenceKind.Links, If(command = CommandRelay.NewFolderFence, FenceKind.Folder, FenceKind.Desktop))
                    Dim folder As String = Nothing
                    If kind = FenceKind.Folder Then
                        folder = AskFolder()
                        If folder Is Nothing Then Return
                    End If
                    If _manager.CreateFence(at, kind, folder) Is Nothing Then
                        MessageBox.Show(L.T("desktop.notResponding"), Program.DisplayName, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                Case CommandRelay.Settings : ShowSettings()
                Case CommandRelay.About : ShowAbout()
                Case CommandRelay.ManageSnapshots : ShowSnapshots()
                Case CommandRelay.SaveSnapshot : SaveSnapshot()
                Case CommandRelay.RestoreBaseSnapshot : RestoreBaseSnapshot()
            End Select
        End Sub

        Private Sub ShowAbout()
            Using form As New AboutForm()
                form.ShowDialog()
            End Using
        End Sub

        ''' <summary>
        ''' Icona accanto all'orologio sempre visibile o no. Se Windows non permette di farlo da qui
        ''' (Windows 10, o icona non ancora registrata) e la scelta viene dall'utente, apre le impostazioni della barra.
        ''' </summary>
        Private Sub SetTrayIconAlwaysVisible(visible As Boolean, interactive As Boolean)
            _manager.Settings.TrayIconAlwaysVisible = visible
            _manager.SaveNow()
            If Not TrayIconPromotion.TrySet(visible) AndAlso interactive Then
                MessageBox.Show(L.T(If(visible, "tray.promoteManual", "tray.unpromoteManual")), Program.DisplayName,
                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                TrayIconPromotion.OpenTaskbarSettings()
            End If
            RefreshMenuState()
        End Sub

        ''' <summary>Lingua cambiata: i menu vengono ricostruiti con i nuovi testi.</summary>
        Private Sub OnLanguageChanged()
            DesktopContextMenu.Apply(_manager.Settings.DesktopMenuEnabled) ' testi della voce nel menu del desktop
            _menus.ApplyTexts()
            RefreshMenuState()
            _manager.RefreshTexts()
        End Sub

        ' ---------------------------------------------------------------- Menu principale

        ''' <summary>Collega le voci del menu principale (create in TrayMenus.Designer.vb) ai comandi.</summary>
        Private Sub WireMainMenu()
            Dim m = _menus
            AddHandler m.miNewDesktopFence.Click, Sub(s, e) NewFence(FenceKind.Desktop)
            AddHandler m.miNewLinksFence.Click, Sub(s, e) NewFence(FenceKind.Links)
            AddHandler m.miNewFolderFence.Click, Sub(s, e) NewFence(FenceKind.Folder)
            AddHandler m.miHide.Click, Sub(s, e) _manager.ToggleHidden()
            AddHandler m.miLock.Click, Sub(s, e)
                                           _manager.SetLocked(Not _manager.Settings.Locked)
                                           RefreshMenuState()
                                       End Sub
            AddHandler m.miSaveSnapshot.Click, Sub(s, e) SaveSnapshot()
            AddHandler m.miManageSnapshots.Click, Sub(s, e) ShowSnapshots()
            AddHandler m.miRestoreBase.Click, Sub(s, e) RestoreBaseSnapshot()
            AddHandler m.miSettings.Click, Sub(s, e) ShowSettings()
            AddHandler m.miCatalog.Click, Sub(s, e) ShowCatalog()
            AddHandler m.miAutostart.Click, Sub(s, e) SetAutostart(Not Autostart.IsEnabled)
            AddHandler m.miTrayVisible.Click, Sub(s, e) SetTrayIconAlwaysVisible(Not _manager.Settings.TrayIconAlwaysVisible, interactive:=True)
            AddHandler m.miPublic.Click, Sub(s, e)
                                             If _manager.HasPublicDesktopAccess Then
                                                 RevokePublicAccess()
                                             Else
                                                 GrantPublicAccess(askFirst:=True)
                                             End If
                                         End Sub
            AddHandler m.miOpenData.Click, Sub(s, e) OpenDataFolder()
            AddHandler m.miAbout.Click, Sub(s, e) ShowAbout()
            AddHandler m.miExit.Click, Sub(s, e) ExitThread()
        End Sub

        Private Sub FillLanguageMenu()
            _menus.miLanguage.DropDownItems.Clear()
            Dim current = If(_manager.Settings.Language, "")
            Dim autoItem As New ToolStripMenuItem(L.T("menu.languageAuto")) With {.Checked = String.Equals(current, L.Auto)}
            AddHandler autoItem.Click, Sub(s, e) SetLanguage(L.Auto)
            _menus.miLanguage.DropDownItems.Add(autoItem)
            _menus.miLanguage.DropDownItems.Add(New ToolStripSeparator())
            For Each lang In L.Available()
                Dim item As New ToolStripMenuItem(lang.Name) With {.Checked = String.Equals(current, lang.Code, StringComparison.OrdinalIgnoreCase)}
                Dim c = lang.Code
                AddHandler item.Click, Sub(s, e) SetLanguage(c)
                _menus.miLanguage.DropDownItems.Add(item)
            Next
        End Sub

        Private Sub SetLanguage(code As String)
            _manager.Settings.Language = code
            _manager.SaveNow()
            L.Apply(code)
        End Sub

        Private Sub FillRestoreMenu()
            _menus.miRestore.DropDownItems.Clear()
            Dim snaps = Storage.LoadSnapshots()
            If snaps.Count = 0 Then
                _menus.miRestore.DropDownItems.Add(New ToolStripMenuItem(L.T("menu.noSnapshots")) With {.Enabled = False})
            End If
            Dim baseFile = _manager.Settings.BaseSnapshotFile
            For Each s In snaps.Take(15)
                Dim item = RestoreItem(s, $"{s.Name}   ({s.Created:g})")
                ' l'istantanea di base con il segno di spunta
                item.Checked = Not String.IsNullOrEmpty(baseFile) AndAlso String.Equals(Path.GetFileName(s.FilePath), baseFile, StringComparison.OrdinalIgnoreCase)
                _menus.miRestore.DropDownItems.Add(item)
            Next
            _menus.miRestoreBase.Enabled = Storage.FindBaseSnapshot(baseFile) IsNot Nothing

            ' salvataggi automatici in un sottomenu
            _menus.miRestore.DropDownItems.Add(New ToolStripSeparator())
            Dim autoMenu As New ToolStripMenuItem(L.T("menu.autoSnapshots"))
            Dim autos = Storage.LoadAutoSnapshots()
            If autos.Count = 0 Then
                autoMenu.DropDownItems.Add(New ToolStripMenuItem(L.T("menu.noAutoSnapshots")) With {.Enabled = False})
            End If
            For Each s In autos.Take(20)
                autoMenu.DropDownItems.Add(RestoreItem(s, s.Name))
            Next
            _menus.miRestore.DropDownItems.Add(autoMenu)
        End Sub

        Private Function RestoreItem(snap As Snapshot, caption As String) As ToolStripMenuItem
            Dim item As New ToolStripMenuItem(caption)
            AddHandler item.Click, Sub(s, e)
                                       If MessageBox.Show(L.F("snapshot.confirmRestore", snap.Name),
                                               Program.DisplayName, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) = DialogResult.OK Then
                                           RestoreWithBackup(snap)
                                       End If
                                   End Sub
            Return item
        End Function

        Private Sub RefreshMenuState()
            _menus.miHide.Text = If(_manager.IsHidden, L.T("menu.showAll"), L.T("menu.hideAll"))
            _menus.miLock.Checked = _manager.Settings.Locked
            _menus.miPublic.Checked = _manager.HasPublicDesktopAccess
            _menus.miAutostart.Checked = Autostart.IsEnabled
            _menus.miTrayVisible.Checked = _manager.Settings.TrayIconAlwaysVisible
        End Sub

        Private Sub SetAutostart(enabled As Boolean)
            If Not Autostart.Set(enabled) Then
                MessageBox.Show(L.T("autostart.failed"), Program.DisplayName, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            RefreshMenuState()
        End Sub

        ' ---------------------------------------------------------------- Menu del contenitore

        ''' <summary>Collega le voci del menu del contenitore (create in TrayMenus.Designer.vb) ai comandi.</summary>
        Private Sub WireFenceMenu()
            Dim m = _menus
            AddHandler m.fmConfigure.Click, Sub(s, e)
                                                If _menuFence IsNot Nothing Then ConfigureFence(_menuFence)
                                            End Sub
            AddHandler m.fmSortByName.Click, Sub(s, e)
                                                 If _menuFence IsNot Nothing Then _manager.SortFenceByName(_menuFence)
                                             End Sub
            AddHandler m.fmSortByDateNewest.Click, Sub(s, e)
                                                       If _menuFence IsNot Nothing Then _manager.SortFenceByCreation(_menuFence, newestFirst:=True)
                                                   End Sub
            AddHandler m.fmSortByDateOldest.Click, Sub(s, e)
                                                       If _menuFence IsNot Nothing Then _manager.SortFenceByCreation(_menuFence, newestFirst:=False)
                                                   End Sub
            AddHandler m.fmFrozen.Click, Sub(s, e)
                                             If _menuFence IsNot Nothing Then _manager.SetFrozen(_menuFence, Not _menuFence.Frozen)
                                         End Sub
            AddHandler m.fmLockPosition.Click, Sub(s, e)
                                                   If _menuFence IsNot Nothing Then _manager.SetLockPosition(_menuFence, Not _menuFence.LockPosition)
                                               End Sub
            AddHandler m.fmLockSize.Click, Sub(s, e)
                                               If _menuFence IsNot Nothing Then _manager.SetLockSize(_menuFence, Not _menuFence.LockSize)
                                           End Sub
            AddHandler m.fmProgramSettings.Click, Sub(s, e) ShowSettings()
            AddHandler m.fmRestoreBase.Click, Sub(s, e) RestoreBaseSnapshot()
            AddHandler m.fmNewLink.Click, Sub(s, e)
                                              If _menuFence IsNot Nothing Then ShowLinkItemForm(_menuFence, Nothing)
                                          End Sub
            AddHandler m.fmNewLinkFromCatalog.Click, Sub(s, e)
                                                         If _menuFence IsNot Nothing Then ShowCatalogPick(_menuFence)
                                                     End Sub
            AddHandler m.fmNewDesktopFence.Click, Sub(s, e) NewFence(FenceKind.Desktop)
            AddHandler m.fmNewLinksFence.Click, Sub(s, e) NewFence(FenceKind.Links)
            AddHandler m.fmNewFolderFence.Click, Sub(s, e) NewFence(FenceKind.Folder)
            ' menu del rettangolo disegnato col tasto destro
            AddHandler m.dmDesktop.Click, Sub(s, e) CreateDrawnFence(FenceKind.Desktop)
            AddHandler m.dmLinks.Click, Sub(s, e) CreateDrawnFence(FenceKind.Links)
            AddHandler m.dmFolder.Click, Sub(s, e) CreateDrawnFence(FenceKind.Folder)
            AddHandler m.DrawMenu.Closed, Sub(s, e)
                                              ' chiuso senza scegliere un tipo (Annulla, Esc, clic altrove): niente contenitore
                                              If e.CloseReason <> ToolStripDropDownCloseReason.ItemClicked Then EndDraw()
                                          End Sub
            AddHandler m.dmCancel.Click, Sub(s, e) EndDraw()
            AddHandler m.fmSortByNameDesc.Click, Sub(s, e)
                                                     If _menuFence IsNot Nothing Then _manager.SortFenceByNameDescending(_menuFence)
                                                 End Sub
            AddHandler m.fmSortByType.Click, Sub(s, e)
                                                 If _menuFence IsNot Nothing Then _manager.SortFenceByType(_menuFence)
                                             End Sub
            AddHandler m.fmSortByModifiedNewest.Click, Sub(s, e)
                                                           If _menuFence IsNot Nothing Then _manager.SortFenceByModified(_menuFence, newestFirst:=True)
                                                       End Sub
            AddHandler m.fmSortByModifiedOldest.Click, Sub(s, e)
                                                           If _menuFence IsNot Nothing Then _manager.SortFenceByModified(_menuFence, newestFirst:=False)
                                                       End Sub
            AddHandler m.fmViewIcons.Click, Sub(s, e)
                                                If _menuFence IsNot Nothing Then _manager.SetFolderView(_menuFence, 0)
                                            End Sub
            AddHandler m.fmViewDetails.Click, Sub(s, e)
                                                  If _menuFence IsNot Nothing Then _manager.SetFolderView(_menuFence, 1)
                                              End Sub
            AddHandler m.fmDelete.Click, Sub(s, e) DeleteFence()
        End Sub

        Private Sub ShowFenceMenu(f As Fence, screen As Point)
            _menuFence = f
            _menus.fmFrozen.Checked = f.Frozen
            _menus.fmLockPosition.Checked = f.LockPosition
            _menus.fmLockSize.Checked = f.LockSize
            ' contenuto congelato: niente riordino né eliminazione del contenitore (che riporterebbe fuori le icone)
            _menus.fmDelete.Enabled = Not f.Frozen
            _menus.fmRestoreBase.Enabled = Storage.FindBaseSnapshot(_manager.Settings.BaseSnapshotFile) IsNot Nothing
            ' "Nuovo collegamento…" solo nei contenitori di collegamenti
            _menus.fmNewLink.Visible = f.IsLinks
            _menus.fmNewLink.Enabled = Not f.Frozen
            _menus.fmNewLinkFromCatalog.Visible = f.IsLinks
            _menus.fmNewLinkFromCatalog.Enabled = Not f.Frozen
            ' cartella: ordinamento salvato (con il segno di spunta) anche per tipo; niente congelamento
            _menus.fmSort.Enabled = Not f.Frozen OrElse f.IsFolder
            _menus.fmSortByType.Visible = f.IsFolder
            _menus.fmSortByName.Checked = f.IsFolder AndAlso f.FolderSort = 0
            _menus.fmSortByDateNewest.Checked = f.IsFolder AndAlso f.FolderSort = 1
            _menus.fmSortByDateOldest.Checked = f.IsFolder AndAlso f.FolderSort = 2
            _menus.fmSortByType.Checked = f.IsFolder AndAlso f.FolderSort = 3
            _menus.fmSortByNameDesc.Visible = f.IsFolder
            _menus.fmSortByNameDesc.Checked = f.IsFolder AndAlso f.FolderSort = 4
            _menus.fmSortByModifiedNewest.Visible = f.IsFolder
            _menus.fmSortByModifiedNewest.Checked = f.IsFolder AndAlso f.FolderSort = 5
            _menus.fmSortByModifiedOldest.Visible = f.IsFolder
            _menus.fmSortByModifiedOldest.Checked = f.IsFolder AndAlso f.FolderSort = 6
            ' visualizzazione: solo contenitori Cartella
            _menus.fmView.Visible = f.IsFolder
            _menus.fmViewIcons.Checked = f.IsFolder AndAlso f.FolderView = 0
            _menus.fmViewDetails.Checked = f.IsFolder AndAlso f.FolderView = 1
            _menus.fmFrozen.Visible = Not f.IsFolder
            SetForegroundWindow(_messages.Handle) ' altrimenti il menu non si chiude cliccando altrove
            _menus.FenceMenu.Show(screen)
        End Sub

        Private Sub RenameFence(f As Fence)
            Dim name = InputDialog.Ask(L.T("fence.renameTitle"), L.T("fence.renamePrompt"), f.Title)
            If name Is Nothing Then Return
            f.Title = name
            _manager.UpdateFenceAppearance(f)
        End Sub

        ''' <summary>Nome mostrato nel contenitore: il file vero mantiene il suo nome (vuoto = nome originale).</summary>
        Private Sub RenameItem(f As Fence, path As String)
            Dim current = _manager.DisplayName(path)
            Dim name = InputDialog.Ask(L.T("item.renameTitle"), L.F("item.renamePrompt", _manager.OriginalName(path)), current, allowEmpty:=True)
            If name Is Nothing OrElse String.Equals(name, current) Then Return
            _manager.SetCustomName(f, path, name)
        End Sub

        ' ---------------------------------------------------------------- Contenitore disegnato col tasto destro

        Private _drawOverlay As DrawRectangleOverlay
        Private _drawnRect As Rectangle?

        ''' <summary>Rettangolo in corso: lo mostra; null = finito o annullato (con Esc).</summary>
        Private Sub OnFenceDrawing(r As Rectangle?)
            If r.HasValue Then
                If _drawOverlay Is Nothing OrElse _drawOverlay.IsDisposed Then _drawOverlay = New DrawRectangleOverlay(Color.FromArgb(_manager.Settings.DefaultColorArgb))
                _drawOverlay.ShowAt(r.Value)
            ElseIf Not _drawnRect.HasValue Then
                _drawOverlay?.Hide()
            End If
        End Sub

        ''' <summary>Rettangolo completato: resta visibile mentre il menu chiede il tipo del contenitore.</summary>
        Private Sub OnFenceDrawn(r As Rectangle)
            _drawnRect = r
            OnFenceDrawing(r)
            SetForegroundWindow(_messages.Handle) ' altrimenti il menu non si chiude cliccando altrove
            _menus.DrawMenu.Show(Cursor.Position)
        End Sub

        Private Sub EndDraw()
            _drawnRect = Nothing
            _drawOverlay?.Hide()
        End Sub

        Private Sub CreateDrawnFence(kind As FenceKind)
            Dim r = _drawnRect
            EndDraw()
            If Not r.HasValue Then Return
            Dim folder As String = Nothing
            If kind = FenceKind.Folder Then
                folder = AskFolder()
                If folder Is Nothing Then Return
            End If
            If _manager.CreateFence(r.Value.Location, kind, folder, r.Value.Size) Is Nothing Then
                MessageBox.Show(L.T("desktop.notResponding"), Program.DisplayName, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub

        ''' <summary>Ricerca in un contenitore Cartella: il contenuto si filtra mentre si scrive.</summary>
        Private Sub ShowSearch(f As Fence, initial As String)
            If Not f.IsFolder OrElse Not _manager.Fences.Contains(f) OrElse _searchOpen Then Return
            _searchOpen = True
            Try
                SetForegroundWindow(_messages.Handle)
                Using form As New SearchForm(f.Title, f.SearchText, initial, Sub(t) _manager.SetSearch(f, t), f.Bounds)
                    form.ShowDialog()
                End Using
            Finally
                _searchOpen = False
            End Try
        End Sub

        Private _searchOpen As Boolean

        ''' <summary>
        ''' Finestra "Nuovo collegamento" (programId null) o "Modifica collegamento" di un contenitore di collegamenti:
        ''' un programma viene salvato nello stato, un file aggiunto come riferimento al percorso.
        ''' </summary>
        Private Sub ShowLinkItemForm(f As Fence, programId As String)
            If Not f.IsLinks OrElse f.Frozen Then Return
            Dim existing As ProgramLink = Nothing
            If programId IsNot Nothing Then
                existing = _manager.GetProgram(programId)
                If existing Is Nothing Then Return
            End If
            Dim currentIcon = If(programId IsNot Nothing AndAlso _manager.HasCustomIcon(programId), _manager.CustomIcon(programId, 48), Nothing)
            Using form As New LinkItemForm(existing, If(programId Is Nothing, Nothing, _manager.DisplayName(programId)), currentIcon)
                Try
                    If form.ShowDialog() <> DialogResult.OK OrElse Not _manager.Fences.Contains(f) Then Return
                    Dim id As String
                    If form.IsProgram Then
                        If programId Is Nothing Then
                            id = _manager.AddProgram(f, form.Program)
                        Else
                            _manager.UpdateProgram(programId, form.Program)
                            id = programId
                        End If
                    Else
                        id = _manager.AddFileLink(f, Environment.ExpandEnvironmentVariables(form.FilePath))
                        If id IsNot Nothing AndAlso form.ChosenName.Length > 0 Then _manager.SetCustomName(f, id, form.ChosenName)
                    End If
                    If id Is Nothing Then Return
                    Select Case form.IconChangeResult
                        Case LinkItemForm.IconChange.SetImage
                            If form.IconImage IsNot Nothing Then _manager.SetCustomIcon(f, {id}, form.IconImage)
                        Case LinkItemForm.IconChange.Reset
                            _manager.ResetCustomIcon(f, {id})
                    End Select
                Finally
                    form.IconImage?.Dispose()
                End Try
            End Using
        End Sub

        ''' <summary>Icona personalizzata per gli elementi selezionati: scelta dell'icona o dell'immagine, oppure ripristino.</summary>
        Private Sub ChangeCustomIcon(f As Fence, items As IReadOnlyList(Of String), action As CustomIconAction)
            If action = CustomIconAction.Reset Then
                _manager.ResetCustomIcon(f, items)
                Return
            End If
            SetForegroundWindow(_messages.Handle)
            Using image = If(action = CustomIconAction.FromIconFile,
                IconPicker.PickFromIconFile(_messages.Handle, items(0)),
                IconPicker.PickImage(_messages))
                If image Is Nothing Then Return ' annullata (se non leggibile l'ha già detto IconPicker)
                _manager.SetCustomIcon(f, items, image)
            End Using
        End Sub

        ''' <summary>Chiede (una volta sola) il permesso di nascondere le icone del desktop comune.</summary>
        Private Function GrantPublicAccess(askFirst As Boolean) As Boolean
            If _manager.HasPublicDesktopAccess Then Return True
            If askFirst AndAlso MessageBox.Show(L.T("public.confirmGrant"), Program.DisplayName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                Return False
            End If
            Dim ok As Boolean = PublicDesktopAccess.RequestGrant()
            _manager.RefreshPublicAccess()
            If Not ok Then
                MessageBox.Show(L.T("public.notGranted"), Program.DisplayName, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            RefreshMenuState()
            Return ok
        End Function

        ''' <summary>Riporta sul desktop le icone comuni dei contenitori e poi toglie il permesso.</summary>
        Private Sub RevokePublicAccess()
            If MessageBox.Show(L.T("public.confirmRevoke"), Program.DisplayName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                Return
            End If
            Dim released As Integer = _manager.ReleasePublicItems() ' prima, finché il permesso c'è
            Dim ok As Boolean = PublicDesktopAccess.RequestRevoke()
            _manager.RefreshPublicAccess()
            RefreshMenuState()
            Dim icons = If(released = 1, L.T("public.iconsReturnedOne"), L.F("public.iconsReturnedMany", released))
            If ok Then
                _tray.ShowBalloonTip(5000, Program.DisplayName, L.F("public.revoked", icons), ToolTipIcon.Info)
            Else
                MessageBox.Show(L.F("public.revokeFailed", icons), Program.DisplayName, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub

        Private Shared Function AskShowHidden() As ShowHiddenChoice
            Using d As New ShowHiddenDialog()
                Return If(d.ShowDialog() = DialogResult.Yes OrElse d.DialogResult = DialogResult.No, d.Choice, Nothing)
            End Using
        End Function

        ''' <summary>Finestra "Configura contenitore": le scelte si applicano con OK o con Applica.</summary>
        Private Sub ConfigureFence(f As Fence)
            Using form As New FenceSettingsForm(f, _manager.Settings)
                AddHandler form.ApplyRequested, Sub() ApplyFenceSettings(f, form)
                If form.ShowDialog() = DialogResult.OK Then ApplyFenceSettings(f, form)
            End Using
        End Sub

        Private Sub ApplyFenceSettings(f As Fence, form As FenceSettingsForm)
            If Not _manager.Fences.Contains(f) Then Return ' eliminato nel frattempo
            If form.FenceTitle IsNot Nothing Then f.Title = form.FenceTitle
            f.Color = form.BackgroundColor
            f.TitleColor = form.TitleColor
            f.LabelColor = form.LabelColor
            f.Opacity = form.Opacity
            If form.AlwaysVisible <> f.AlwaysVisible Then _manager.SetAlwaysVisible(f, form.AlwaysVisible)
            If f.IsDesktop AndAlso form.ReceivesNewFiles <> f.ReceivesNewFiles Then _manager.SetNewFilesFence(If(form.ReceivesNewFiles, f, Nothing))
            If f.IsFolder Then _manager.SetFolderOptions(f, form.FolderPath, form.FolderSort, form.FolderFilter, form.FolderMaxItems)
            If f.IsFolder Then _manager.SetFolderView(f, form.FolderView)
            ' prima il congelamento (cambia anche i blocchi), poi i blocchi scelti a mano
            If Not f.IsFolder AndAlso form.Frozen <> f.Frozen Then _manager.SetFrozen(f, form.Frozen)
            If form.LockPosition <> f.LockPosition Then _manager.SetLockPosition(f, form.LockPosition)
            If form.LockSize <> f.LockSize Then _manager.SetLockSize(f, form.LockSize)
            _manager.SetFenceLayout(f, form.FitWidth, form.FitHeight, form.TitleFontSpec, form.LabelFontSpec)
            _manager.UpdateFenceAppearance(f)
        End Sub

        Private Sub DeleteFence()
            Dim f = _menuFence
            If f Is Nothing Then Return
            If MessageBox.Show(L.F(If(f.IsDesktop, "fence.confirmDelete", If(f.IsLinks, "fence.confirmDeleteLinks", "fence.confirmDeleteFolder")), f.Title),
                    Program.DisplayName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            _manager.DeleteFence(f)
        End Sub

        Private Sub NewFence(kind As FenceKind)
            Dim folder As String = Nothing
            If kind = FenceKind.Folder Then
                folder = AskFolder()
                If folder Is Nothing Then Return
            End If
            If _manager.CreateFence(kind:=kind, folderPath:=folder) Is Nothing Then
                MessageBox.Show(L.T("desktop.notResponding"), Program.DisplayName,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub

        ''' <summary>Scelta della cartella per un nuovo contenitore Cartella (null se annullata); il desktop non è ammesso.</summary>
        Private Function AskFolder() As String
            SetForegroundWindow(_messages.Handle)
            Do
                Using dlg As New FolderBrowserDialog With {.Description = L.T("folder.pick")}
                    If dlg.ShowDialog(_messages) <> DialogResult.OK OrElse String.IsNullOrWhiteSpace(dlg.SelectedPath) Then Return Nothing
                    If Not FolderItems.IsDesktopFolder(dlg.SelectedPath) Then Return dlg.SelectedPath
                End Using
                MessageBox.Show(L.T("folder.desktopNotAllowed"), Program.DisplayName, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Loop
        End Function

        ' ---------------------------------------------------------------- Istantanee e impostazioni

        Private Sub SaveSnapshot()
            Dim name = InputDialog.Ask(L.T("snapshot.saveTitle"), L.T("snapshot.namePrompt"), L.F("snapshot.defaultName", DateTime.Now))
            If name Is Nothing Then Return
            Try
                Using image = DesktopCapture.Capture()
                    Storage.SaveSnapshot(_manager.CreateSnapshot(name), image)
                End Using
                _tray.ShowBalloonTip(3000, Program.DisplayName, L.F("snapshot.saved", name), ToolTipIcon.Info)
            Catch ex As Exception
                Log.Error("Salvataggio istantanea", ex)
                MessageBox.Show(L.F("snapshot.saveFailed", ex.Message), Program.DisplayName, MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        ''' <summary>Prima di ripristinare salva la disposizione attuale, così si può tornare indietro.</summary>
        Private Function RestoreWithBackup(s As Snapshot) As Boolean
            Try
                ' fra i salvataggi automatici, sempre nello stesso file (una sola copia, esclusa dalla pulizia)
                Dim backup = _manager.CreateSnapshot(L.T("snapshot.autoBeforeRestore"))
                Using backupImage = DesktopCapture.Capture()
                    Storage.SaveBeforeRestoreSnapshot(backup, backupImage)
                End Using
            Catch ex As Exception
                Log.Error("Copia di sicurezza prima del ripristino", ex)
            End Try
            Return _manager.RestoreSnapshot(s)
        End Function

        ''' <summary>
        ''' "Ripristina istantanea di base": copia "prima del ripristino" e ripristino immediato, senza conferma; poi un
        ''' avviso. Se l'istantanea di base non c'è (mai scelta o eliminata) lo dice.
        ''' </summary>
        Private Sub RestoreBaseSnapshot()
            Dim s = Storage.FindBaseSnapshot(_manager.Settings.BaseSnapshotFile)
            If s Is Nothing Then
                If Not String.IsNullOrEmpty(_manager.Settings.BaseSnapshotFile) Then
                    _manager.Settings.BaseSnapshotFile = "" ' il file non esiste più
                    _manager.SaveNow()
                End If
                MessageBox.Show(L.T("snapshot.noBase"), Program.DisplayName, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim ok = RestoreWithBackup(s)
            _tray.ShowBalloonTip(5000, Program.DisplayName,
                                 If(ok, L.F("snapshot.baseRestored", s.Name, L.T("snapshot.autoBeforeRestore")), L.T("snapshots.restoreDeferred")),
                                 ToolTipIcon.Info)
        End Sub

        Private Sub ShowSnapshots()
            Using form As New SnapshotsForm(AddressOf RestoreWithBackup, AddressOf _manager.CreateSnapshot, _manager.Settings)
                form.ShowDialog()
            End Using
            _manager.SaveNow() ' dimensioni, larghezza dell'elenco e filtro della finestra
        End Sub

        ''' <summary>Finestra "Elenco collegamenti" (gestione dell'elenco dei collegamenti predefiniti).</summary>
        Private Sub ShowCatalog()
            Dim updateNow As Func(Of IWin32Window, Task) = Nothing
            If Not String.IsNullOrWhiteSpace(_manager.Settings.CatalogSourcePath) Then
                updateNow = Function(owner) UpdateCatalogInteractive(owner, Nothing)
            End If
            Using form As New CatalogForm(_manager.Catalog, AddressOf _manager.CountFromCatalog, AddressOf _manager.UpdateFromCatalog, updateNow)
                form.ShowDialog()
            End Using
        End Sub

        ''' <summary>
        ''' "Aggiorna ora" (Impostazioni o finestra dell'elenco): scarica l'elenco di base, mostra l'esito e, se ci sono
        ''' copie nei contenitori degli elementi cambiati, chiede se riallinearle. Restituisce il testo dell'esito.
        ''' </summary>
        ''' <param name="source">Percorso da usare (null = quello delle Impostazioni).</param>
        Private Async Function UpdateCatalogInteractive(owner As IWin32Window, source As String) As Task(Of String)
            Dim r = Await _manager.UpdateCatalogAsync(source, manual:=True)
            If Not r.Ok Then
                MessageBox.Show(owner, L.F("catalog.remoteFailed", r.Message), Program.DisplayName, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return r.Status
            End If
            Dim text = L.F("catalog.remoteDone", r.Merge.Total, r.Merge.Added, r.Merge.Changed, r.Merge.Removed)
            If r.Copies > 0 Then
                If MessageBox.Show(owner, text & Environment.NewLine & Environment.NewLine & L.F("catalog.remoteUpdateCopies", r.Copies), Program.DisplayName,
                                   MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    _manager.UpdateCopiesFromCatalog(r.Merge.ChangedIds)
                End If
            Else
                MessageBox.Show(owner, text, Program.DisplayName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            Return r.Status
        End Function

        ''' <summary>"Nuovo collegamento da elenco…": gli elementi scelti vengono copiati in fondo al contenitore.</summary>
        Private Sub ShowCatalogPick(f As Fence)
            If Not f.IsLinks OrElse f.Frozen Then Return
            If _manager.Catalog.Entries.Count = 0 Then
                If MessageBox.Show(L.T("catalog.empty"), Program.DisplayName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
                ShowCatalog()
                If _manager.Catalog.Entries.Count = 0 Then Return
            End If
            Using form As New CatalogPickForm(f.Title, _manager.Catalog, AddressOf ShowCatalog)
                If form.ShowDialog() <> DialogResult.OK OrElse Not _manager.Fences.Contains(f) Then Return
                _manager.AddFromCatalog(f, form.SelectedEntries)
            End Using
        End Sub

        Private Sub ShowSettings()
            Dim s = _manager.Settings
            Using form As New SettingsForm(s, _manager.Fences, _manager.NewFilesFence) With {
                .OpenCatalog = AddressOf ShowCatalog,
                .UpdateCatalogNow = AddressOf UpdateCatalogInteractive
            }
                If form.ShowDialog() <> DialogResult.OK Then Return
                s.RestoreLooseIconsAtStartup = form.RestoreLoose
                Dim languageChanged As Boolean = Not String.Equals(If(s.Language, ""), form.Language, StringComparison.OrdinalIgnoreCase)
                s.Language = form.Language
                s.ShowHiddenAtStartup = form.ShowHiddenAtStartup
                s.RestoreShowHiddenOnExit = form.RestoreShowHiddenOnExit
                s.DefaultColorArgb = form.DefaultColor.ToArgb()
                s.DefaultTitleColorArgb = form.DefaultTitleColor.ToArgb()
                s.DefaultLabelColorArgb = form.DefaultLabelColor.ToArgb()
                s.DefaultOpacity = form.DefaultOpacity
                Dim titleFont = form.DefaultTitleFont, labelFont = form.DefaultLabelFont
                s.DefaultLabelFontSize = Fence.ClampFontSize(labelFont.Size)
                s.DefaultLabelFontFamily = labelFont.Family
                s.DefaultLabelFontStyle = labelFont.Style
                s.DefaultTitleFontFamily = titleFont.Family
                s.DefaultTitleFontSize = Fence.ClampTitleFontSize(titleFont.Size)
                s.DefaultTitleFontStyle = titleFont.Style
                s.DefaultFolderMaxItems = FolderItems.ClampMaxItems(form.DefaultFolderMaxItems)
                s.DefaultFitWidth = form.DefaultFitWidth
                s.DefaultFitHeight = form.DefaultFitHeight
                s.AutoSnapshotDelaySeconds = form.AutoSnapshotDelaySeconds
                ' elenco di base: con un percorso nuovo si aggiorna subito; senza percorso i suoi elementi vengono tolti
                Dim catalogSourceChanged As Boolean = Not String.Equals(If(s.CatalogSourcePath, ""), form.CatalogSource, StringComparison.OrdinalIgnoreCase)
                s.CatalogSourcePath = form.CatalogSource
                s.CatalogUpdateAtStartup = form.CatalogUpdateAtStartup
                s.CatalogUpdateHours = form.CatalogUpdateHours
                If catalogSourceChanged Then
                    If s.CatalogSourcePath.Length = 0 Then
                        _manager.ClearRemoteCatalog()
                    Else
                        _manager.UpdateCatalogInBackground()
                    End If
                End If
                s.AutoSnapshotKeep = form.AutoSnapshotKeep
                _manager.ApplyAutoSnapshotSettings()
                _manager.SetDoubleClickToHide(form.DoubleClickToHide)
                _manager.SetDrawToCreateFence(form.DrawToCreateFence)
                _manager.SetGrid(form.GridSize, form.GridSnapSize)
                If form.NewFilesFence IsNot _manager.NewFilesFence Then _manager.SetNewFilesFence(form.NewFilesFence)
                If form.StartWithWindows <> Autostart.IsEnabled Then SetAutostart(form.StartWithWindows)
                If form.DesktopMenuEnabled <> _manager.Settings.DesktopMenuEnabled Then
                    _manager.Settings.DesktopMenuEnabled = form.DesktopMenuEnabled
                    DesktopContextMenu.Apply(form.DesktopMenuEnabled)
                End If
                If form.TrayIconAlwaysVisible <> _manager.Settings.TrayIconAlwaysVisible Then
                    SetTrayIconAlwaysVisible(form.TrayIconAlwaysVisible, interactive:=True)
                End If
                _manager.SaveNow()
                If languageChanged Then L.Apply(s.Language)
                If form.PortableData <> AppPaths.IsPortable Then ChangeDataFolder(form.PortableData)
            End Using
        End Sub

        ''' <summary>Sposta la cartella dati (portatile accanto all'exe, oppure %AppData%) con tutti i file.</summary>
        Private Sub ChangeDataFolder(portable As Boolean)
            _manager.SaveNow()
            Dim result = DataFolder.Switch(portable,
                Function(target)
                    Select Case MessageBox.Show(L.F("data.conflict", target), Program.DisplayName, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
                        Case DialogResult.Yes : Return DataConflictChoice.ReplaceExisting
                        Case DialogResult.No : Return DataConflictChoice.UseExisting
                        Case Else : Return DataConflictChoice.Cancel
                    End Select
                End Function)
            Select Case result
                Case DataMoveResult.Moved
                    L.Reload(_manager.Settings.Language) ' eventuali lingue aggiunte nella cartella dati
                    _manager.SaveNow()
                    _tray.ShowBalloonTip(5000, Program.DisplayName, L.F("data.moved", AppPaths.DataDir), ToolTipIcon.Info)
                Case DataMoveResult.MovedNeedsRestart
                    MessageBox.Show(L.F("data.restart", AppPaths.DataDir), Program.DisplayName, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Restart()
                Case DataMoveResult.NotWritable
                    MessageBox.Show(L.F("data.notWritable", If(portable, AppPaths.PortableDataDir, AppPaths.RoamingDataDir)),
                        Program.DisplayName, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Case DataMoveResult.Failed
                    MessageBox.Show(L.F("data.failed", Log.FilePath), Program.DisplayName, MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Select
        End Sub

        ''' <summary>
        ''' Riavvia il programma senza salvare: la nuova copia legge i dati della nuova cartella.
        ''' All'uscita i file dei contenitori tornano comunque visibili, come in una chiusura normale.
        ''' </summary>
        Private Sub Restart()
            _manager.SavingDisabled = True
            Try
                Dim exe = If(Environment.ProcessPath, Application.ExecutablePath)
                Process.Start(New ProcessStartInfo(exe, Program.RestartArgument) With {.UseShellExecute = False})
            Catch ex As Exception
                Log.Error("Riavvio del programma", ex)
                MessageBox.Show(L.T("data.restartFailed"), Program.DisplayName, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
            ExitThread()
        End Sub

        Private Shared Sub OpenDataFolder()
            Directory.CreateDirectory(AppPaths.DataDir)
            Process.Start(New ProcessStartInfo("explorer.exe", $"""{AppPaths.DataDir}""") With {.UseShellExecute = True})
        End Sub

        Private Sub OnFreePositioningChanged()
            _tray.ShowBalloonTip(8000, Program.DisplayName,
                L.T("notice.freePositioning"),
                ToolTipIcon.Info)
        End Sub

        ' ---------------------------------------------------------------- Uscita

        Protected Overrides Sub ExitThreadCore()
            _trayPromoteTimer.Stop()
            _trayPromoteTimer.Dispose()
            _manager.Dispose()
            _tray.Visible = False
            _tray.Dispose()
            _messages.DestroyHandle()
            _menus.Dispose()
            MyBase.ExitThreadCore()
        End Sub
    End Class

    ''' <summary>Finestra invisibile di primo livello che riceve i messaggi inviati a tutte le finestre.</summary>
    Friend NotInheritable Class MessageWindow
        Inherits NativeWindow

        Private Shared ReadOnly TaskbarCreated As UInteger = RegisterWindowMessage("TaskbarCreated")

        Public Event ExplorerRestarted As Action
        Public Event SessionEnding As Action
        Public Event DisplayChanged As Action
        Public Event CommandReceived As Action(Of String)

        Private ReadOnly _debounce As New Timer() With {.Interval = 1500}

        Public Sub New()
            CreateHandle(New CreateParams With {.Caption = CommandRelay.WindowCaption, .ExStyle = WS_EX_TOOLWINDOW})
            AddHandler _debounce.Tick, Sub(s, e)
                                           _debounce.Stop()
                                           RaiseEvent DisplayChanged()
                                       End Sub
        End Sub

        Protected Overrides Sub WndProc(ByRef m As Message)
            If TaskbarCreated <> 0UI AndAlso m.Msg = CInt(TaskbarCreated) Then
                RaiseEvent ExplorerRestarted()
            ElseIf m.Msg = &H16 AndAlso m.WParam <> IntPtr.Zero Then ' WM_ENDSESSION
                RaiseEvent SessionEnding()
            ElseIf m.Msg = CommandRelay.WM_COPYDATA Then
                Dim cmd = CommandRelay.Read(m.LParam)
                If cmd IsNot Nothing Then
                    RaiseEvent CommandReceived(cmd)
                    m.Result = New IntPtr(1)
                    Return
                End If
            ElseIf m.Msg = WM_DISPLAYCHANGE OrElse m.Msg = WM_DPICHANGED OrElse
                     (m.Msg = WM_SETTINGCHANGE AndAlso m.WParam = New IntPtr(&H2F)) Then ' SPI_SETWORKAREA
                _debounce.Stop()
                _debounce.Start()
            End If
            MyBase.WndProc(m)
        End Sub
    End Class

End Namespace
