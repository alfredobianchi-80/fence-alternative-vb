Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports FenceAlternative.Desktop
Imports FenceAlternative.Localization
Imports FenceAlternative.Model
Imports FenceAlternative.Native
Imports FenceAlternative.Shell
Imports FenceAlternative.Util
Imports FenceAlternative.Native.Win32
Imports ComDataObject = System.Runtime.InteropServices.ComTypes.IDataObject
Imports Timer = System.Windows.Forms.Timer

Namespace Fences

    ''' <summary>
    ''' Cuore del programma (approccio B).
    '''
    ''' - Ogni contenitore mostra da sé i file che contiene; gli originali sul desktop ricevono l'attributo "nascosto".
    ''' - Si entra in un contenitore trascinandoci sopra un'icona (dal desktop, da un altro contenitore o da una cartella).
    ''' - Si esce trascinando l'icona sul desktop o con "Togli dal contenitore".
    ''' - Le icone del desktop che finiscono sotto un contenitore vengono spostate in un punto libero.
    ''' - Alla chiusura gli originali tornano visibili, disposti nell'area di ogni contenitore;
    '''   all'avvio successivo vengono nascosti di nuovo.
    '''
    ''' Tutto questo vale per i contenitori del desktop (FenceKind.Desktop). I contenitori di collegamenti
    ''' (FenceKind.Links) contengono solo riferimenti a file e cartelle di qualsiasi posizione: niente viene
    ''' spostato, copiato (tranne i file .lnk/.url, copiati nella cartella Collegamenti) o nascosto.
    ''' </summary>
    Friend NotInheritable Class FenceManager
        Implements IFenceHost, IDisposable

        Private NotInheritable Class DragContext
            Public Property Source As Fence
            Public Property Items As List(Of String)
            Public Property Handled As Boolean
        End Class

        ''' <summary>
        ''' Controlla il trascinamento in uscita. Se il pulsante viene rilasciato su un punto vuoto del desktop,
        ''' annulla il rilascio prima che arrivi a Esplora risorse (che proverebbe a spostare l'elemento
        ''' nella cartella Desktop in cui si trova già, con il messaggio "origine e destinazione coincidono")
        ''' e lascia al programma il posizionamento dell'icona.
        ''' </summary>
        Private NotInheritable Class FenceDropSource
            Implements IOleDropSource

            Private ReadOnly _owner As FenceManager
            Private _releasedOnDesktop As Boolean

            ''' <summary>Intercetta il rilascio su un punto vuoto del desktop (false: lo lascia fare a Esplora risorse).</summary>
            Public Property InterceptDesktop As Boolean = True
            Private _releasePoint As Point

            Public Property ReleasedOnDesktop As Boolean
                Get
                    Return _releasedOnDesktop
                End Get
                Private Set(value As Boolean)
                    _releasedOnDesktop = value
                End Set
            End Property

            Public Property ReleasePoint As Point
                Get
                    Return _releasePoint
                End Get
                Private Set(value As Point)
                    _releasePoint = value
                End Set
            End Property

            Public Sub New(owner As FenceManager)
                _owner = owner
            End Sub

            Public Function QueryContinueDrag(fEscapePressed As Integer, grfKeyState As UInteger) As Integer Implements IOleDropSource.QueryContinueDrag
                If fEscapePressed <> 0 Then Return ShellNative.DRAGDROP_S_CANCEL
                If (grfKeyState And (ShellNative.MK_LBUTTON Or ShellNative.MK_RBUTTON)) <> 0UI Then Return 0 ' trascinamento in corso
                Dim pt As WinPoint
                GetCursorPos(pt)
                Dim p As New Point(pt.X, pt.Y)
                If InterceptDesktop AndAlso _owner.IsEmptyDesktopPoint(p) Then
                    ReleasedOnDesktop = True
                    ReleasePoint = p
                    Return ShellNative.DRAGDROP_S_CANCEL
                End If
                Return ShellNative.DRAGDROP_S_DROP
            End Function

            Public Function GiveFeedback(dwEffect As UInteger) As Integer Implements IOleDropSource.GiveFeedback
                Return ShellNative.DRAGDROP_S_USEDEFAULTCURSORS
            End Function
        End Class

        ''' <summary>
        ''' Punto del desktop senza icone sotto (non un contenitore, non un'icona come il Cestino o una cartella,
        ''' sulle quali il rilascio deve funzionare normalmente).
        ''' </summary>
        Private Function IsEmptyDesktopPoint(p As Point) As Boolean
            Dim hwnd = WindowFromPoint(New WinPoint(p.X, p.Y))
            Dim cls = If(hwnd <> IntPtr.Zero, GetClassName(hwnd), "")
            Dim onDesktop As Boolean = hwnd <> IntPtr.Zero AndAlso (hwnd = _shell.ListViewHwnd OrElse hwnd = _shell.DefViewHwnd _
                           OrElse cls = "WorkerW" OrElse cls = "Progman")
            If Not onDesktop Then Return False
            For Each pos In _visible.Values
                If New Rectangle(pos, _spacing).Contains(p) Then Return False
            Next
            Return True
        End Function

        Private ReadOnly _shell As New ShellDesktop()
        Private ReadOnly _fences As New List(Of Fence)()
        Private ReadOnly _visible As New Dictionary(Of String, Point)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _looseRel As New Dictionary(Of String, IconPosition)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _pending As New Dictionary(Of String, (Target As Point, Until As Long))(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _hiddenByApp As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _customIcons As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _customNames As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _pollTimer As New Timer() With {.Interval = 1500}
        Private ReadOnly _placeTimer As New Timer() With {.Interval = 300}
        Private ReadOnly _saveTimer As New Timer() With {.Interval = 1000}
        Private ReadOnly _recoverTimer As New Timer() With {.Interval = 2500}
        Private ReadOnly _autoSnapshotTimer As New Timer() With {.Interval = 30000}
        Private ReadOnly _newFilesTimer As New Timer() With {.Interval = 1000}
        Private ReadOnly _linkTimer As New Timer() With {.Interval = 30000}
        Private ReadOnly _catalogTimer As New Timer() With {.Interval = 15 * 60 * 1000} ' elenco di base: controlla se è ora di aggiornare
        Private _catalogUpdating As Boolean
        Private _catalogLastAttempt As DateTime = DateTime.MinValue
        Private ReadOnly _folderTimer As New Timer() With {.Interval = 700} ' raggruppa le modifiche a una cartella

        ' contenitori Cartella: lettura e osservazione della cartella
        Private NotInheritable Class FolderView
            Public Watcher As FileSystemWatcher
            Public WatchedPath As String
            Public Loading As Boolean
            Public Pending As Boolean
            Public Loaded As Boolean
            Public Unreachable As Boolean
            Public Total As Integer
            ''' <summary>Elementi letti dalla cartella (dopo il filtro, ordinati, senza limite): la ricerca si applica a questi.</summary>
            Public All As New List(Of String)()
            ''' <summary>Elementi che corrispondono alla ricerca (prima del limite).</summary>
            Public Matches As Integer
            ''' <summary>Data di modifica, dimensione e tipo per la vista Dettagli.</summary>
            Public Infos As New Dictionary(Of String, FolderEntryInfo)(StringComparer.OrdinalIgnoreCase)
        End Class
        Private ReadOnly _folders As New Dictionary(Of Fence, FolderView)()
        Private ReadOnly _folderDirty As New HashSet(Of Fence)()

        ' contenitori di collegamenti: elementi verificati (true = raggiungibile, false = non raggiungibile; assente = da verificare)
        Private ReadOnly _linkState As New Dictionary(Of String, Boolean)(StringComparer.OrdinalIgnoreCase)

        ' programmi dei contenitori di collegamenti (chiave: identificatore "programma:…" usato negli elementi)
        Private ReadOnly _programs As New Dictionary(Of String, ProgramLink)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _catalog As New LinkCatalog()
        Private _linkCheckRunning As Boolean

        ' nuovi file del desktop in attesa di finire nel contenitore che li riceve
        Private ReadOnly _newFiles As New Dictionary(Of String, NewFile)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _recentlyDeleted As New Dictionary(Of String, Long)(StringComparer.OrdinalIgnoreCase)
        Private NotInheritable Class NewFile
            Public Due As Long
            Public GiveUp As Long
            Public LastSize As Long = -1
        End Class
        Private _lastSavedFingerprint As String   ' disposizione dell'ultimo salvataggio (contenitori.json)
        Private _lastAutoFingerprint As String    ' disposizione dell'ultimo salvataggio automatico
        Private ReadOnly _hook As New DoubleClickHook()
        Private ReadOnly _watchers As New List(Of FileSystemWatcher)()
        Private _publicAccess As Boolean
        Private _publicNoticeShown As Boolean
        Private _ui As SynchronizationContext = New SynchronizationContext()

        Private _state As New AppState()
        Private _spacing As New Size(76, 100)
        Private _iconSize As Integer = 48
        Private _ready As Boolean
        Private _interacting As Boolean
        Private _hidden As Boolean
        Private _showHiddenNoticeShown As Boolean
        Private _lastShowHidden As Boolean
        Private _shutDown As Boolean
        Private _screenSignature As String = ""
        Private _drag As DragContext
        Private _pendingRecovery As Action

        Public Event FreePositioningChanged As Action
        Public Event FenceMenuRequested As Action(Of Fence, Point)

        ''' <summary>Rettangolo di un nuovo contenitore in corso di disegno col tasto destro (null = finito o annullato).</summary>
        Public Event FenceDrawing As Action(Of Rectangle?)

        ''' <summary>Rettangolo disegnato col tasto destro: chi lo riceve chiede il tipo e crea il contenitore.</summary>
        Public Event FenceDrawn As Action(Of Rectangle)

        ''' <summary>"Modifica collegamento…" su un programma di un contenitore di collegamenti.</summary>
        Public Event ProgramEditRequested As Action(Of Fence, String)

        ''' <summary>Ricerca in un contenitore Cartella (lente nel titolo o tasto premuto): testo iniziale, eventualmente vuoto.</summary>
        Public Event SearchRequested As Action(Of Fence, String)
        Public Event FenceRenameRequested As Action(Of Fence)
        Public Event ItemRenameRequested As Action(Of Fence, String)
        Public Event CustomIconRequested As Action(Of Fence, IReadOnlyList(Of String), CustomIconAction)
        Public Event Notice As Action(Of String)

        ''' <summary>Icone del desktop comune rilasciate su un contenitore senza il permesso necessario.</summary>
        Public Event PublicAccessRequested As Action(Of Fence, IReadOnlyList(Of String), Integer)

        Public ReadOnly Property HasPublicDesktopAccess As Boolean
            Get
                Return _publicAccess
            End Get
        End Property

        ''' <summary>Da chiamare dopo aver concesso il permesso sul desktop comune.</summary>
        Public Sub RefreshPublicAccess()
            _publicAccess = PublicDesktopAccess.HasAccess()
            If _publicAccess Then
                For Each f In _fences
                    For Each id In f.Items.Where(Function(x) DesktopFolders.IsOnPublicDesktop(x))
                        Hide(id)
                    Next
                Next
            End If
            SaveNow()
        End Sub

        Public Event StateChanged As Action

        Public ReadOnly Property Settings As AppSettings
            Get
                Return _state.Settings
            End Get
        End Property

        Public ReadOnly Property Fences As IReadOnlyList(Of Fence)
            Get
                Return _fences
            End Get
        End Property

        Public ReadOnly Property IsHidden As Boolean
            Get
                Return _hidden
            End Get
        End Property

        Public ReadOnly Property IsConnected As Boolean
            Get
                Return _ready AndAlso _shell.IsConnected
            End Get
        End Property

        Private ReadOnly Property IFenceHost_DesktopIconSize As Integer Implements IFenceHost.DesktopIconSize
            Get
                Return _iconSize
            End Get
        End Property

        Private ReadOnly Property IFenceHost_Locked As Boolean Implements IFenceHost.Locked
            Get
                Return Settings.Locked
            End Get
        End Property

        Public Sub New()
            AddHandler _pollTimer.Tick, Sub(s, e) Poll()
            AddHandler _placeTimer.Tick, Sub(s, e) ProcessPlacements()
            AddHandler _saveTimer.Tick, Sub(s, e)
                                            _saveTimer.Stop()
                                            SaveNow()
                                        End Sub
            AddHandler _recoverTimer.Tick, Sub(s, e) TryRecover()
            AddHandler _autoSnapshotTimer.Tick, Sub(s, e)
                                                    _autoSnapshotTimer.Stop()
                                                    CreateAutoSnapshot()
                                                End Sub
            AddHandler _newFilesTimer.Tick, Sub(s, e) ProcessNewFiles()
            AddHandler _catalogTimer.Tick, Sub(s, e) CatalogTimerTick()
            AddHandler _linkTimer.Tick, Sub(s, e)
                                            CheckLinks()
                                            RefreshAllFolders()
                                        End Sub
            AddHandler _folderTimer.Tick, Sub(s, e)
                                              _folderTimer.Stop()
                                              Dim dirty = _folderDirty.ToList()
                                              _folderDirty.Clear()
                                              For Each f In dirty
                                                  RefreshFolder(f)
                                              Next
                                          End Sub
            AddHandler _hook.DoubleClick, AddressOf OnDoubleClick
            AddHandler _hook.DrawProgress, Sub(r) RaiseEvent FenceDrawing(r)
            AddHandler _hook.DrawCompleted, Sub(r) RaiseEvent FenceDrawn(r)
        End Sub

        ' =====================================================================
        ' Avvio e ricostruzione
        ' =====================================================================

        ''' <param name="askShowHidden">Mostra la domanda su "Elementi nascosti" (null = annullata).</param>
        Public Sub Start(askShowHidden As Func(Of ShowHiddenChoice))
            _ui = If(SynchronizationContext.Current, New SynchronizationContext())
            _state = Storage.LoadState()
            _catalog.Load()
            Settings.GridSize = Math.Clamp(Settings.GridSize, 0, 200)
            Fence.GridSize = Settings.GridSize
            Fence.GridSnapSize = Settings.GridSnapSize
            Settings.DefaultLabelFontSize = Fence.ClampFontSize(Settings.DefaultLabelFontSize)
            Settings.DefaultTitleFontSize = Fence.ClampTitleFontSize(Settings.DefaultTitleFontSize)
            CheckShowHiddenAtStartup(askShowHidden)
            _hiddenByApp.UnionWith(_state.HiddenByApp)
            Storage.MigrateBeforeRestoreSnapshot()
            Dim lastAuto = Storage.LoadAutoSnapshots().FirstOrDefault(Function(x) Not Storage.IsBeforeRestore(x))
            If lastAuto IsNot Nothing Then _lastAutoFingerprint = Storage.Fingerprint(lastAuto.Layout)
            For Each kv In _state.Current.Icons
                _looseRel(kv.Key) = kv.Value
            Next
            CleanupCustomIcons()
            CleanupLinkCopies()
            LinkItems.CleanupTemp()
            _screenSignature = ScreenSignature()
            _hook.CanStartDraw = AddressOf CanStartDraw
            _hook.DoubleClickEnabled = Settings.DoubleClickToHide
            _hook.DrawEnabled = Settings.DrawToCreateFence

            If DesktopFolders.IsDesktopOnOneDrive() AndAlso Not Settings.OneDriveNoticeShown Then
                Settings.OneDriveNoticeShown = True
                RaiseEvent Notice(L.T("notice.oneDrive"))
            End If

            Dim layout = _state.Current
            Dim restoreLoose As Boolean = Settings.RestoreLooseIconsAtStartup
            RequestRecovery(Function() FullRebuild(layout, restoreLoose), delayed:=False)
            StartWatcher()
            _pollTimer.Start()
            _linkTimer.Start()
            _catalogTimer.Start()
            ' elenco di base: all'avvio (in background); altrimenti il primo controllo del timer conta dall'avvio
            If Settings.CatalogUpdateAtStartup Then
                UpdateCatalogInBackground()
            Else
                _catalogLastAttempt = DateTime.Now
            End If
        End Sub

        Public Sub OnExplorerRestarted()
            Log.Info("Esplora risorse riavviato: ricostruzione delle finestre")
            RequestRecovery(Function() WindowsRebuild(reanchor:=False, restoreLoose:=False), delayed:=True)
        End Sub

        Public Sub OnDisplayChanged()
            Log.Info($"Configurazione schermi: {MonitorHelper.Describe()}")
            _screenSignature = ScreenSignature()
            RequestRecovery(Function() WindowsRebuild(reanchor:=True, restoreLoose:=True), delayed:=True)
        End Sub

        ''' <summary>Sospende il lavoro ed esegue la ricostruzione (subito o dopo una breve attesa), ritentando finché riesce.</summary>
        Private Sub RequestRecovery(action As Func(Of Boolean), delayed As Boolean)
            _ready = False
            _pendingRecovery = Sub()
                                   If action() Then _pendingRecovery = Nothing
                               End Sub
            _recoverTimer.Stop()
            If delayed Then
                _recoverTimer.Start()
            Else
                TryRecover()
            End If
        End Sub

        Private Sub TryRecover()
            _recoverTimer.Stop()
            _pendingRecovery?.Invoke()
            If _pendingRecovery IsNot Nothing Then
                _recoverTimer.Start()
            Else
                RaiseEvent StateChanged()
            End If
        End Sub

        Private Function Connect() As Boolean
            If Not _shell.Connect() Then Return False
            Try
                If _shell.EnsureFreePositioning() Then RaiseEvent FreePositioningChanged()
            Catch ex As Exception
                Log.Error("Impostazioni del desktop", ex)
            End Try
            _iconSize = _shell.GetIconSize()
            Fence.DesktopIconSize = _iconSize
            _spacing = _shell.GetSpacing()
            _publicAccess = PublicDesktopAccess.HasAccess()
            If DesktopFolders.ShowHiddenFilesEnabled() AndAlso Not _showHiddenNoticeShown Then
                _showHiddenNoticeShown = True
                RaiseEvent Notice(L.T("notice.showHiddenOn"))
            End If
            Return True
        End Function

        ''' <summary>
        ''' Controllo all'avvio di "Elementi nascosti": se è attivo chiede (o applica la scelta ricordata)
        ''' se disattivarlo e se riattivarlo alla chiusura.
        ''' </summary>
        Private Sub CheckShowHiddenAtStartup(ask As Func(Of ShowHiddenChoice))
            Dim enabled As Boolean = DesktopFolders.ShowHiddenFilesEnabled()
            _lastShowHidden = enabled
            If Not enabled Then Return

            ' attivo ma "disattivato dal programma": l'utente l'ha riattivato a mano dopo l'ultima esecuzione
            _state.ShowHiddenDisabledByApp = False

            Dim disable As Boolean
            Select Case Settings.ShowHiddenAtStartup
                Case 1
                    disable = True
                Case 2
                    disable = False
                Case Else
                    Dim choice = ask()
                    If choice Is Nothing Then
                        disable = False
                    Else
                        disable = choice.Disable
                        If disable Then Settings.RestoreShowHiddenOnExit = choice.RestoreOnExit
                        If choice.Remember Then Settings.ShowHiddenAtStartup = If(disable, 1, 2)
                    End If
            End Select

            If disable AndAlso DesktopFolders.SetShowHiddenFiles(False) Then
                _state.ShowHiddenDisabledByApp = True
                _lastShowHidden = False
            Else
                _showHiddenNoticeShown = True ' scelta consapevole: niente avviso ripetuto
            End If
            SaveNow()
        End Sub

        ''' <summary>Riattiva "Elementi nascosti" alla chiusura, se l'aveva disattivato il programma e se richiesto.</summary>
        Private Sub RestoreShowHiddenOnExit()
            If Not _state.ShowHiddenDisabledByApp Then Return
            If Settings.RestoreShowHiddenOnExit AndAlso Not DesktopFolders.ShowHiddenFilesEnabled() Then
                DesktopFolders.SetShowHiddenFiles(True)
            End If
            _state.ShowHiddenDisabledByApp = False
        End Sub

        ''' <summary>Durante l'uso: se l'utente riattiva "Elementi nascosti" a mano, solo una notifica.</summary>
        Private Sub WatchShowHidden()
            Dim enabled As Boolean = DesktopFolders.ShowHiddenFilesEnabled()
            If enabled AndAlso Not _lastShowHidden Then RaiseEvent Notice(L.T("notice.showHiddenReenabled"))
            _lastShowHidden = enabled
        End Sub

        ''' <summary>Applica una disposizione completa: contenitori, file nascosti e posizioni delle icone libere.</summary>
        Private Function FullRebuild(layout As LayoutData, restoreLoose As Boolean) As Boolean
            StopAllFolders()
            For Each f In _fences
                f.Dispose()
            Next
            If Not Connect() Then Return False
            Try
                _fences.Clear()
                Dim defaultColor = Color.FromArgb(Settings.DefaultColorArgb)
                For Each fd As FenceData In layout.Fences
                    _fences.Add(New Fence(fd, defaultColor))
                Next
                ' gli elementi dei collegamenti tengono nome e icona anche se ora non sono raggiungibili (prima il controllo
                ' sull'insieme: verificare un percorso di rete può bloccare per molti secondi)
                Dim links As New HashSet(Of String)(layout.Fences.Where(Function(x) x.Kind = FenceKind.Links).SelectMany(Function(x) x.Items),
                                                    StringComparer.OrdinalIgnoreCase)
                ' anche gli elementi delle cartelle dei contenitori Cartella (riconosciuti dal percorso, senza accedere ai file)
                Dim folders = layout.Fences.Where(Function(x) x.Kind = FenceKind.Folder AndAlso Not String.IsNullOrWhiteSpace(x.FolderPath)) _
                                           .Select(Function(x) Environment.ExpandEnvironmentVariables(x.FolderPath).TrimEnd("\"c) & "\").ToList()
                Dim keep As Func(Of String, Boolean) = Function(k) links.Contains(k) _
                    OrElse folders.Any(Function(d) k.StartsWith(d, StringComparison.OrdinalIgnoreCase)) OrElse ShellItems.Exists(k)
                _customIcons.Clear()
                For Each kv In layout.CustomIcons
                    If keep(kv.Key) Then _customIcons(kv.Key) = kv.Value
                Next
                _customNames.Clear()
                For Each kv In layout.CustomNames
                    If String.IsNullOrWhiteSpace(kv.Value) Then Continue For
                    If keep(kv.Key) Then _customNames(kv.Key) = kv.Value
                Next
                _programs.Clear()
                If layout.Programs IsNot Nothing Then
                    For Each kv In layout.Programs
                        If kv.Value IsNot Nothing Then _programs(kv.Key) = kv.Value.Clone()
                    Next
                End If
                ReadVisible()
                ApplyMembership(layout)
                _linkState.Clear()
                CheckLinks()
                For Each f In _fences
                    CreateWindow(f)
                Next
                If restoreLoose Then RestoreLoosePositions(layout.Icons)
                FinishRebuild()
                RefreshAllFolders()
                Log.Info($"Desktop pronto: {_fences.Count} contenitori, {_hiddenByApp.Count} file nei contenitori")
                Return True
            Catch ex As Exception
                Log.Error("Ricostruzione non riuscita", ex)
                _shell.Disconnect()
                Return False
            End Try
        End Function

        ''' <summary>Ricrea solo le finestre (dopo un riavvio di Esplora risorse o un cambio di monitor).</summary>
        Private Function WindowsRebuild(reanchor As Boolean, restoreLoose As Boolean) As Boolean
            For Each f In _fences
                f.Dispose()
            Next
            If Not Connect() Then Return False
            Try
                Dim looseLayout As New Dictionary(Of String, IconPosition)(_looseRel, StringComparer.OrdinalIgnoreCase)
                For Each f In _fences
                    If reanchor Then f.ReanchorToMonitor()
                    CreateWindow(f)
                Next
                ' file dei contenitori resi visibili da altri nel frattempo
                For Each f In _fences.Where(Function(x) x.IsDesktop)
                    For Each id In f.Items
                        Hide(id)
                    Next
                Next
                ReadVisible()
                If restoreLoose Then RestoreLoosePositions(looseLayout)
                FinishRebuild()
                Return True
            Catch ex As Exception
                Log.Error("Ricostruzione delle finestre non riuscita", ex)
                _shell.Disconnect()
                Return False
            End Try
        End Function

        Private Sub FinishRebuild()
            If Not IsWindowVisible(_shell.ListViewHwnd) Then _hidden = True
            If _hidden Then SetHidden(True)
            _screenSignature = ScreenSignature()
            _ready = True
            SaveNow()
        End Sub

        ''' <summary>
        ''' Nasconde i file dei contenitori e rende di nuovo visibili quelli nascosti dal programma
        ''' che non appartengono più a nessun contenitore.
        ''' </summary>
        Private Sub ApplyMembership(layout As LayoutData)
            Dim members As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each f In _fences
                If f.IsFolder Then Continue For ' elementi letti dalla cartella (RefreshFolder)
                If f.IsLinks Then
                    ' collegamenti: restano anche se ora non raggiungibili (es. rete) o se manca la loro voce in
                    ' collegamenti.json (mostrati come non disponibili); solo i doppioni vengono tolti
                    Dim unique = f.Items.Distinct(StringComparer.OrdinalIgnoreCase).ToList()
                    f.Items.Clear()
                    f.Items.AddRange(unique)
                    Continue For
                End If
                Dim valid As New List(Of String)()
                For Each id In f.Items
                    If Not ShellItems.Exists(id) OrElse Not DesktopFolders.IsDesktopItem(id) OrElse Not members.Add(id) Then Continue For
                    valid.Add(id)
                Next
                f.Items.Clear()
                f.Items.AddRange(valid)
            Next

            Dim released As New List(Of String)()
            For Each id In _hiddenByApp.Where(Function(x) Not members.Contains(x)).ToList()
                _hiddenByApp.Remove(id)
                If Not ShellItems.Exists(id) Then Continue For
                FileOps.SetHidden(id, False)
                released.Add(id)
            Next
            ' icone liberate: posizione salvata se c'è, altrimenti un punto libero
            Dim free As New List(Of String)()
            For Each id In released
                Dim pos As IconPosition = Nothing
                Dim target As Point? = Nothing
                If layout.Icons.TryGetValue(id, pos) Then target = MonitorHelper.ToAbsolute(pos.Monitor, New Point(pos.X, pos.Y))
                If target.HasValue Then
                    Place(id, target.Value)
                Else
                    free.Add(id)
                End If
            Next
            PlaceFree(free, Nothing)

            For Each id In members
                If DesktopFolders.IsOnPublicDesktop(id) AndAlso Not _publicAccess Then
                    NotifyPublicAccessMissing()
                    Continue For
                End If
                Hide(id)
            Next
        End Sub

        Private Sub NotifyPublicAccessMissing()
            If _publicNoticeShown Then Return
            _publicNoticeShown = True
            RaiseEvent Notice(L.T("notice.publicMissing"))
        End Sub

        Private Sub CreateWindow(f As Fence)
            f.Window = New FenceWindow(f, Me)
            ' Padre: SHELLDLL_DefView, cioè lo stesso della vista delle icone. Così "Mostra icone del desktop"
            ' nasconde le icone ma non i contenitori, che restano visibili o no secondo la loro impostazione.
            If Not f.Window.Create(_shell.DefViewHwnd) Then
                f.Window.Dispose()
                f.Window = Nothing
            ElseIf _hidden AndAlso Not f.AlwaysVisible Then
                f.Window.SetVisible(False)
            End If
        End Sub

        Private Sub RestoreLoosePositions(icons As IReadOnlyDictionary(Of String, IconPosition))
            Dim targets As New List(Of (Id As String, Screen As Point))()
            For Each id In _visible.Keys
                Dim pos As IconPosition = Nothing
                If _pending.ContainsKey(id) OrElse IsMember(id) OrElse Not icons.TryGetValue(id, pos) Then Continue For
                Dim p = MonitorHelper.ToAbsolute(pos.Monitor, New Point(pos.X, pos.Y))
                If p.HasValue Then targets.Add((id, p.Value))
            Next
            SafeSetPositions(targets)
            For Each t In targets
                _visible(t.Id) = t.Screen
            Next
        End Sub

        ' =====================================================================
        ' Nascondere / mostrare gli originali
        ' =====================================================================

        ''' <summary>Nasconde un file del desktop. I file che l'utente aveva già nascosto non vengono registrati.</summary>
        Private Function Hide(id As String) As Boolean
            If Not ShellItems.Exists(id) Then Return False
            If FileOps.IsHidden(id) Then Return True
            If Not FileOps.SetHidden(id, True) Then Return False
            _hiddenByApp.Add(id)
            _pending.Remove(id)
            Return True
        End Function

        Private Sub Unhide(id As String)
            If _hiddenByApp.Remove(id) AndAlso ShellItems.Exists(id) Then FileOps.SetHidden(id, False)
        End Sub

        ' =====================================================================
        ' Controllo periodico delle icone libere del desktop
        ' =====================================================================

        Private Sub ReadVisible()
            _visible.Clear()
            For Each it In _shell.GetItems()
                _visible(it.Id) = it.Screen
            Next
        End Sub

        Private Sub Poll()
            If Not _ready OrElse _interacting OrElse _drag IsNot Nothing Then Return
            If ScreenSignature() <> _screenSignature Then
                OnDisplayChanged()
                Return
            End If
            If Not _shell.IsConnected Then
                RequestRecovery(Function() WindowsRebuild(reanchor:=False, restoreLoose:=False), delayed:=True)
                Return
            End If

            Dim items As List(Of DesktopItem)
            Try
                items = _shell.GetItems()
                _spacing = _shell.GetSpacing()
                Dim iconSize As Integer = _shell.GetIconSize()
                If iconSize <> _iconSize Then
                    _iconSize = iconSize
                    Fence.DesktopIconSize = iconSize
                    For Each f In _fences
                        ' la larghezza adattata dipende dalla dimensione delle icone
                        If f.FitWidth Then
                            f.Reconstrain()
                            f.Window?.SyncBounds()
                        Else
                            f.Window?.Render()
                        End If
                    Next
                End If
            Catch ex As Exception
                Log.Error("Lettura delle icone non riuscita", ex)
                RequestRecovery(Function() WindowsRebuild(reanchor:=False, restoreLoose:=False), delayed:=True)
                Return
            End Try
            If items.Count = 0 AndAlso _visible.Count > 2 Then Return ' Esplora risorse in riavvio

            Dim changed As Boolean = False
            _visible.Clear()
            For Each it In items
                _visible(it.Id) = it.Screen
            Next
            For Each f In _fences
                f.Window?.EnsureOnTop()
            Next
            WatchShowHidden()

            ' un file di un contenitore è tornato visibile (attributo tolto da altri): lo nascondo di nuovo
            For Each f In _fences.Where(Function(x) x.IsDesktop)
                For Each id In f.Items
                    If _visible.ContainsKey(id) AndAlso Not FileOps.IsHidden(id) _
                        AndAlso (_publicAccess OrElse Not DesktopFolders.IsOnPublicDesktop(id)) Then
                        Hide(id)
                        changed = True
                    End If
                Next
            Next

            ' icone libere finite sotto un contenitore: spostate in un punto libero
            Dim covered = items.Where(Function(it) Not _pending.ContainsKey(it.Id) AndAlso Not IsMember(it.Id) AndAlso IsCovered(it.Screen)) _
                               .Select(Function(it) it.Id).ToList()
            If covered.Count > 0 Then PlaceFree(covered, Nothing)

            For Each it In items
                If _pending.ContainsKey(it.Id) OrElse IsMember(it.Id) Then Continue For
                Dim rel = ToIconPosition(it.Screen)
                Dim old As IconPosition = Nothing
                If Not _looseRel.TryGetValue(it.Id, old) OrElse old.X <> rel.X OrElse old.Y <> rel.Y OrElse Not String.Equals(old.Monitor, rel.Monitor) Then
                    _looseRel(it.Id) = rel
                    changed = True
                End If
            Next
            For Each id In _looseRel.Keys.Where(Function(k) Not _visible.ContainsKey(k) AndAlso Not IsMember(k)).ToList()
                _looseRel.Remove(id)
                changed = True
            Next
            If changed Then ScheduleSave()
        End Sub

        ''' <summary>Il file è in un contenitore del desktop (quindi nascosto)? I contenitori di collegamenti non contano.</summary>
        Private Function IsMember(id As String) As Boolean
            Return _fences.Any(Function(f) f.IsDesktop AndAlso f.Items.Contains(id, StringComparer.OrdinalIgnoreCase))
        End Function

        ''' <summary>L'elemento è in un contenitore di collegamenti?</summary>
        Private Function IsLinkItem(id As String) As Boolean
            Return _fences.Any(Function(f) f.IsLinks AndAlso f.Items.Contains(id, StringComparer.OrdinalIgnoreCase))
        End Function

        Private Function IsCovered(itemPos As Point) As Boolean
            Dim center As New Point(itemPos.X + _spacing.Width \ 2, itemPos.Y + _spacing.Height \ 3)
            Return _fences.Any(Function(f) f.Window IsNot Nothing AndAlso f.Bounds.Contains(center))
        End Function

        ' =====================================================================
        ' Posizionamento delle icone rese visibili
        ' =====================================================================

        ''' <summary>Mette in coda lo spostamento di un'icona: avviene quando Esplora risorse la mostra.</summary>
        Private Sub Place(id As String, target As Point)
            _pending(id) = (target, Environment.TickCount64 + 6000)
            _placeTimer.Start()
        End Sub

        ''' <summary>Sposta le icone in punti liberi del desktop, vicino al rettangolo indicato se c'è.</summary>
        Private Sub PlaceFree(ids As IReadOnlyList(Of String), near As Rectangle?)
            If ids.Count = 0 Then Return
            Dim spots = FindFreeSpots(ids.Count, near, ids)
            Dim i As Integer = 0
            While i < ids.Count AndAlso i < spots.Count
                Place(ids(i), spots(i))
                i += 1
            End While
        End Sub

        ''' <summary>Dispone le icone in griglia dentro un'area (es. quella di un contenitore che si chiude).</summary>
        Private Sub PlaceInArea(ids As IReadOnlyList(Of String), area As Rectangle)
            Dim pad As Integer = 8
            Dim cols As Integer = Math.Max(1, (area.Width - 2 * pad) \ _spacing.Width)
            Dim top As Integer = area.Top + 30
            For i As Integer = 0 To ids.Count - 1
                Place(ids(i), New Point(area.Left + pad + (i Mod cols) * _spacing.Width, top + (i \ cols) * _spacing.Height))
            Next
        End Sub

        Private Function FindFreeSpots(count As Integer, near As Rectangle?, exclude As IReadOnlyCollection(Of String)) As List(Of Point)
            Dim result As New List(Of Point)()
            Dim scr = If(near.HasValue, Screen.FromRectangle(near.Value), If(Screen.PrimaryScreen, Screen.AllScreens(0)))
            Dim wa = scr.WorkingArea
            Dim cellSize = _spacing
            Dim excluded As New HashSet(Of String)(exclude, StringComparer.OrdinalIgnoreCase)
            Dim blocked As New List(Of Rectangle)()
            For Each f In _fences
                Dim r = f.Bounds
                r.Inflate(6, 6)
                blocked.Add(r)
            Next
            For Each kv In _visible
                If Not excluded.Contains(kv.Key) AndAlso Not IsMember(kv.Key) Then blocked.Add(New Rectangle(kv.Value, cellSize))
            Next
            For Each kv In _pending
                If Not excluded.Contains(kv.Key) Then blocked.Add(New Rectangle(kv.Value.Target, cellSize))
            Next

            Dim candidates As New List(Of Point)()
            Dim x As Integer = wa.Left + 2
            While x + cellSize.Width <= wa.Right
                Dim y As Integer = wa.Top + 2
                While y + cellSize.Height <= wa.Bottom
                    candidates.Add(New Point(x, y))
                    y += cellSize.Height
                End While
                x += cellSize.Width
            End While
            If near.HasValue Then
                Dim anchor As New Point(near.Value.Right + cellSize.Width \ 2, near.Value.Top)
                candidates = candidates.OrderBy(Function(p) CLng(p.X - anchor.X) * (p.X - anchor.X) + CLng(p.Y - anchor.Y) * (p.Y - anchor.Y)).ToList()
            End If

            For Each p In candidates
                Dim r As New Rectangle(p, cellSize)
                If blocked.Any(Function(b) b.IntersectsWith(r)) Then Continue For
                result.Add(p)
                blocked.Add(r)
                If result.Count = count Then Exit For
            Next
            ' desktop pieno: le restanti in basso a sinistra, sovrapposte
            While result.Count < count
                result.Add(New Point(wa.Left + 2, wa.Bottom - cellSize.Height))
            End While
            Return result
        End Function

        Private Sub ProcessPlacements()
            If _pending.Count = 0 OrElse Not _shell.IsConnected Then
                _placeTimer.Stop()
                Return
            End If
            Try
                Dim items = _shell.GetItems()
                Dim now = Environment.TickCount64
                Dim targets As New List(Of (Id As String, Screen As Point))()
                For Each it In items
                    Dim p As (Target As Point, Until As Long) = Nothing
                    If _pending.TryGetValue(it.Id, p) Then targets.Add((it.Id, p.Target))
                Next
                SafeSetPositions(targets)
                For Each t In targets
                    _pending.Remove(t.Id)
                    _visible(t.Id) = t.Screen
                    _looseRel(t.Id) = ToIconPosition(t.Screen)
                Next
                For Each id In _pending.Where(Function(kv) kv.Value.Until < now).Select(Function(kv) kv.Key).ToList()
                    _pending.Remove(id)
                Next
                If targets.Count > 0 Then ScheduleSave()
            Catch ex As Exception
                Log.Error("Posizionamento delle icone", ex)
            End Try
            If _pending.Count = 0 Then _placeTimer.Stop()
        End Sub

        Private Sub SafeSetPositions(targets As List(Of (Id As String, Screen As Point)))
            If targets.Count = 0 Then Return
            Try
                _shell.SetPositions(targets)
            Catch ex As Exception
                Log.Error("Spostamento delle icone non riuscito", ex)
            End Try
        End Sub

        ' =====================================================================
        ' Osservazione della cartella Desktop (rinomine, eliminazioni, modifiche)
        ' =====================================================================

        ''' <summary>Osserva il desktop dell'utente e quello comune.</summary>
        Private Sub StartWatcher()
            For Each w In _watchers
                w.Dispose()
            Next
            _watchers.Clear()
            For Each dir As String In {DesktopFolders.UserDesktop, DesktopFolders.PublicDesktop}
                If String.IsNullOrEmpty(dir) OrElse Not Directory.Exists(dir) Then Continue For
                Try
                    Dim w As New FileSystemWatcher(dir) With {
                        .IncludeSubdirectories = False,
                        .NotifyFilter = NotifyFilters.FileName Or NotifyFilters.DirectoryName Or NotifyFilters.LastWrite
                    }
                    AddHandler w.Created, Sub(s, e) _ui.Post(Sub(state) NoteNewFile(e.FullPath), Nothing)
                    AddHandler w.Renamed, Sub(s, e) _ui.Post(Sub(state) OnRenamed(e.OldFullPath, e.FullPath), Nothing)
                    AddHandler w.Deleted, Sub(s, e) _ui.Post(Sub(state) OnDeleted(e.FullPath), Nothing)
                    AddHandler w.Changed, Sub(s, e) _ui.Post(Sub(state) OnChanged(e.FullPath), Nothing)
                    AddHandler w.Error, Sub(s, e) _ui.Post(Sub(state)
                                                               Log.Error("Osservazione del desktop", e.GetException())
                                                               StartWatcher()
                                                           End Sub, Nothing)
                    w.EnableRaisingEvents = True
                    _watchers.Add(w)
                Catch ex As Exception
                    Log.Error($"Osservazione di {dir} non avviata", ex)
                End Try
            Next
        End Sub

        Private Sub OnRenamed(oldPath As String, newPath As String)
            ' download o salvataggio completato: un file temporaneo prende il nome definitivo
            If IsTemporaryName(oldPath) AndAlso Not IsTemporaryName(newPath) Then NoteNewFile(newPath)
            If _newFiles.Remove(oldPath) Then NoteNewFile(newPath)
            ShellItems.InvalidateIcon(oldPath)
            ShellItems.InvalidateIcon(newPath)
            Dim touched As Boolean = False
            For Each f In _fences
                Dim i As Integer = f.Items.FindIndex(Function(x) String.Equals(x, oldPath, StringComparison.OrdinalIgnoreCase))
                If i < 0 Then Continue For
                f.Items(i) = newPath
                f.Window?.ItemsChanged()
                touched = True
            Next
            If _hiddenByApp.Remove(oldPath) Then _hiddenByApp.Add(newPath)
            Dim rel As IconPosition = Nothing
            If _looseRel.Remove(oldPath, rel) Then _looseRel(newPath) = rel
            Dim iconName As String = Nothing
            If _customIcons.Remove(oldPath, iconName) Then
                _customIcons(newPath) = iconName
                touched = True
            End If
            Dim [alias] As String = Nothing
            If _customNames.Remove(oldPath, [alias]) Then
                _customNames(newPath) = [alias]
                touched = True
            End If
            If touched Then SaveNow()
        End Sub

        Private Sub OnDeleted(path As String)
            _recentlyDeleted(path) = Environment.TickCount64
            If ShellItems.Exists(path) Then Return ' sostituito (es. salvataggio "sicuro" di alcuni programmi)
            ShellItems.InvalidateIcon(path)
            Dim touched As Boolean = False
            For Each f In _fences
                If f.IsDesktop AndAlso f.Items.RemoveAll(Function(x) String.Equals(x, path, StringComparison.OrdinalIgnoreCase)) > 0 Then
                    f.Window?.ItemsChanged()
                    touched = True
                End If
            Next
            _hiddenByApp.Remove(path)
            _looseRel.Remove(path)
            If IsLinkItem(path) Then
                ' nei contenitori di collegamenti resta, segnato come non raggiungibile (con nome e icona personalizzati)
                SetLinkState(path, False)
                RenderLinkFences()
            Else
                If _customIcons.Remove(path) Then touched = True
                If _customNames.Remove(path) Then touched = True
            End If
            If touched Then SaveNow()
        End Sub

        Private Sub OnChanged(path As String)
            If Not _fences.Any(Function(f) f.Items.Contains(path, StringComparer.OrdinalIgnoreCase)) Then Return
            ShellItems.InvalidateIcon(path)
            For Each f In _fences
                If f.Items.Contains(path, StringComparer.OrdinalIgnoreCase) Then f.Window?.Render()
            Next
        End Sub

        ' =====================================================================
        ' Contenitore che riceve i nuovi file del desktop
        ' =====================================================================

        ''' <summary>Contenitore che riceve i nuovi file (al massimo uno), o null.</summary>
        Public ReadOnly Property NewFilesFence As Fence
            Get
                Return _fences.FirstOrDefault(Function(f) f.ReceivesNewFiles)
            End Get
        End Property

        ''' <summary>Sceglie il contenitore che riceve i nuovi file (null = nessuno).</summary>
        Public Sub SetNewFilesFence(fence As Fence)
            If fence IsNot Nothing AndAlso Not fence.IsDesktop Then Return ' solo i contenitori del desktop ricevono i nuovi file
            For Each f In _fences
                Dim receives As Boolean = f Is fence
                If f.ReceivesNewFiles = receives Then Continue For
                f.ReceivesNewFiles = receives
                f.Window?.Render() ' aggiorna il simbolo del vassoio nel titolo
            Next
            If fence Is Nothing Then _newFiles.Clear()
            ScheduleSave()
        End Sub

        ''' <summary>File temporanei che non vanno mai raccolti (salvataggi in corso, download non finiti…).</summary>
        Private Shared Function IsTemporaryName(path As String) As Boolean
            Dim name = IO.Path.GetFileName(path)
            If name.StartsWith("~", StringComparison.Ordinal) OrElse name.StartsWith(".~", StringComparison.Ordinal) Then Return True
            If name.Equals("desktop.ini", StringComparison.OrdinalIgnoreCase) OrElse name.Equals("thumbs.db", StringComparison.OrdinalIgnoreCase) Then Return True
            Dim ext = IO.Path.GetExtension(name).ToLowerInvariant()
            Select Case ext
                Case ".tmp", ".temp", ".crdownload", ".part", ".partial", ".download", ".opdownload", ".!ut", ".lnk~"
                    Return True
                Case Else
                    Return False
            End Select
        End Function

        ''' <summary>Un file o una cartella è comparso sul desktop: lo raccoglie dopo una breve attesa.</summary>
        Private Sub NoteNewFile(path As String)
            If NewFilesFence Is Nothing OrElse IsTemporaryName(path) OrElse IsMember(path) Then Return
            Dim now = Environment.TickCount64
            _newFiles(path) = New NewFile With {.Due = now + 2000, .GiveUp = now + 30000}
            If Not _newFilesTimer.Enabled Then _newFilesTimer.Start()
        End Sub

        Private Sub ProcessNewFiles()
            Dim now = Environment.TickCount64
            For Each k In _recentlyDeleted.Where(Function(kv) now - kv.Value > 15000).Select(Function(kv) kv.Key).ToList()
                _recentlyDeleted.Remove(k)
            Next
            If _newFiles.Count = 0 Then
                _newFilesTimer.Stop()
                Return
            End If
            If Not _ready OrElse _interacting Then Return

            Dim target = NewFilesFence
            If target Is Nothing OrElse target.Frozen Then
                ' nessun contenitore che riceve, o contenuto congelato: i nuovi file restano sul desktop
                _newFiles.Clear()
                Return
            End If

            Dim add As New List(Of String)()
            For Each kv In _newFiles.ToList()
                Dim path = kv.Key
                Dim info = kv.Value
                If info.Due > now Then Continue For
                If Not ShouldCollect(path) Then
                    _newFiles.Remove(path)
                    Continue For
                End If
                ' file ancora in scrittura: aspetta che la dimensione smetta di cambiare (al massimo 30 secondi)
                Dim length As Long = If(File.Exists(path), SafeLength(path), 0L)
                If length <> info.LastSize AndAlso now < info.GiveUp Then
                    info.LastSize = length
                    info.Due = now + 1000
                    Continue For
                End If
                _newFiles.Remove(path)
                add.Add(path)
            Next
            If add.Count = 0 Then Return
            Log.Info($"Nuovi file nel contenitore ""{target.Title}"": {String.Join(", ", add.Select(Function(x) IO.Path.GetFileName(x)))}")
            AddToFence(target, add, target.Items.Count)
        End Sub

        Private Function ShouldCollect(path As String) As Boolean
            If Not ShellItems.Exists(path) OrElse IsMember(path) OrElse IsTemporaryName(path) Then Return False
            If Not DesktopFolders.IsDesktopItem(path) Then Return False
            If DesktopFolders.IsOnPublicDesktop(path) AndAlso Not _publicAccess Then Return False ' senza permesso resta sul desktop
            ' sostituzione di un file esistente (salvataggio "sicuro": elimina e ricrea): non è un file nuovo
            If _recentlyDeleted.ContainsKey(path) Then Return False
            Try
                Dim attr = File.GetAttributes(path)
                If (attr And (FileAttributes.Hidden Or FileAttributes.System)) <> 0 Then Return False
            Catch
                Return False
            End Try
            Return True
        End Function

        Private Shared Function SafeLength(path As String) As Long
            Try
                Return New FileInfo(path).Length
            Catch
                Return -2
            End Try
        End Function

        ' =====================================================================
        ' Operazioni richieste dalla finestra del contenitore (IFenceHost)
        ' =====================================================================

        Private Shared Function Owner(f As Fence) As IntPtr
            Return If(f.Window?.Handle, IntPtr.Zero)
        End Function

        Public Sub OpenItems(fence As Fence, items As IReadOnlyList(Of String)) Implements IFenceHost.OpenItems
            For Each id In items.Take(20)
                If fence.IsLinks AndAlso IsUnavailable(id) Then
                    RaiseEvent Notice(L.F("links.unavailable", DisplayName(id)))
                    Continue For
                End If
                Dim pl As ProgramLink = Nothing
                If LinkItems.IsProgram(id) Then
                    If _programs.TryGetValue(id, pl) Then StartProgram(pl)
                    Continue For
                End If
                ShellItems.Open(id)
            Next
        End Sub

        Public Sub DeleteItems(fence As Fence, items As IReadOnlyList(Of String)) Implements IFenceHost.DeleteItems
            If fence.Frozen OrElse fence.IsFolder Then Return ' cartella: sola visualizzazione
            If Not fence.IsDesktop Then
                ' collegamenti: Canc toglie solo il riferimento, il file vero non viene toccato
                RemoveFromFence(fence, items)
                Return
            End If
            ' tornano visibili prima del Cestino: se poi vengono ripristinati non devono restare nascosti
            For Each id In items
                Unhide(id)
            Next
            FileOps.Recycle(Owner(fence), items)
            For Each id In items
                If ShellItems.Exists(id) Then Hide(id) ' eliminazione annullata
            Next
            For Each f In _fences
                If f.Items.RemoveAll(Function(x) Not ShellItems.Exists(x)) > 0 Then f.Window?.ItemsChanged()
            Next
            SaveNow()
        End Sub

        Public Sub RenameItem(fence As Fence, item As String) Implements IFenceHost.RenameItem
            If Not fence.Frozen Then _ui.Post(Sub(state) RaiseEvent ItemRenameRequested(fence, item), Nothing)
        End Sub

        Public Sub RemoveFromFence(fence As Fence, items As IReadOnlyList(Of String)) Implements IFenceHost.RemoveFromFence
            If fence.Frozen OrElse fence.IsFolder Then Return
            If Not fence.IsDesktop Then
                fence.Items.RemoveAll(Function(x) items.Contains(x, StringComparer.OrdinalIgnoreCase))
                fence.Window?.ItemsChanged()
                CheckLinks()
                SaveNow()
                Return
            End If
            For Each id In items
                fence.Items.RemoveAll(Function(x) String.Equals(x, id, StringComparison.OrdinalIgnoreCase))
                Unhide(id)
            Next
            PlaceFree(items, fence.Bounds)
            fence.Window?.ItemsChanged()
            SaveNow()
        End Sub

        Public Sub BeginDragOut(fence As Fence, items As IReadOnlyList(Of String)) Implements IFenceHost.BeginDragOut
            If fence.Frozen Then Return
            If Not fence.IsDesktop Then
                BeginLinksDragOut(fence, items)
                Return
            End If
            Dim list = items.ToList()
            Dim hwnd = Owner(fence)
            ' visibili durante il trascinamento: così, se finiscono in un'altra cartella, non restano nascosti
            Dim unhidden = list.Where(Function(id) _hiddenByApp.Contains(id)).ToList()
            For Each id In unhidden
                FileOps.SetHidden(id, False)
            Next

            Dim data = ShellItems.GetDataObject(hwnd, list)
            If data Is Nothing Then
                For Each id In unhidden
                    FileOps.SetHidden(id, True)
                Next
                Return
            End If

            Dim ctx As New DragContext With {.Source = fence, .Items = list}
            Dim source As New FenceDropSource(Me)
            Dim sourcePtr = Marshal.GetComInterfaceForObject(source, GetType(IOleDropSource))
            _drag = ctx
            Try
                Dim effect As UInteger
                ShellNative.SHDoDragDrop(hwnd, data, sourcePtr,
                    ShellNative.DROPEFFECT_COPY Or ShellNative.DROPEFFECT_MOVE Or ShellNative.DROPEFFECT_LINK, effect)
            Catch ex As Exception
                Log.Error("Trascinamento", ex)
            Finally
                _drag = Nothing
                Marshal.Release(sourcePtr)
                If Marshal.IsComObject(data) Then Marshal.ReleaseComObject(data)
            End Try

            If ctx.Handled Then
                ' rilasciati su un contenitore: restano in un contenitore, quindi nascosti
                For Each id In unhidden.Where(Function(x) IsMember(x))
                    FileOps.SetHidden(id, True)
                Next
                For Each id In unhidden.Where(Function(x) Not IsMember(x))
                    _hiddenByApp.Remove(id)
                    FileOps.SetHidden(id, False)
                Next
                SaveNow()
                Return
            End If

            Dim stillHere = list.Where(Function(x) ShellItems.Exists(x)).ToList()
            Dim pt = source.ReleasePoint

            If source.ReleasedOnDesktop Then
                ' rilasciati sul desktop: escono dal contenitore e restano dove sono stati lasciati
                For Each id In stillHere
                    fence.Items.RemoveAll(Function(x) String.Equals(x, id, StringComparison.OrdinalIgnoreCase))
                    _hiddenByApp.Remove(id)
                    FileOps.SetHidden(id, False)
                Next
                Dim dropPoint As New Point(pt.X - _spacing.Width \ 2, pt.Y - _spacing.Height \ 3)
                Dim others = stillHere.Skip(1).ToList()
                Dim spots = FindFreeSpots(others.Count, New Rectangle(dropPoint, _spacing), stillHere)
                If stillHere.Count > 0 Then Place(stillHere(0), dropPoint)
                For i As Integer = 0 To others.Count - 1
                    Place(others(i), spots(i))
                Next
            Else
                ' copiati altrove o trascinamento annullato: restano nel contenitore; spostati altrove: escono
                For Each id In stillHere.Where(Function(x) unhidden.Contains(x, StringComparer.OrdinalIgnoreCase))
                    FileOps.SetHidden(id, True)
                Next
                For Each id In list.Except(stillHere, StringComparer.OrdinalIgnoreCase)
                    fence.Items.RemoveAll(Function(x) String.Equals(x, id, StringComparison.OrdinalIgnoreCase))
                    _hiddenByApp.Remove(id)
                Next
            End If
            fence.Window?.ItemsChanged()
            SaveNow()
        End Sub

        ''' <summary>
        ''' Trascinamento da un contenitore di collegamenti: verso altri programmi o cartelle solo copia o collegamento
        ''' (mai spostamento: i file stanno altrove e non devono muoversi per sbaglio); l'elemento resta nel contenitore.
        ''' Verso un contenitore il rilascio lo gestisce Drop (riordino o spostamento del riferimento).
        ''' </summary>
        Private Sub BeginLinksDragOut(fence As Fence, items As IReadOnlyList(Of String))
            ' collegamenti: solo elementi raggiungibili; cartella: tutto (appena letto dalla cartella)
            Dim list = If(fence.IsFolder, items.ToList(), items.Where(Function(x) IsVerified(x)).ToList())
            If list.Count = 0 Then Return
            Dim hwnd = Owner(fence)
            ' con dei programmi (non sono file): dati riconosciuti solo dai contenitori, per riordinare o spostare fra contenitori
            Dim data As ComDataObject = If(list.Any(Function(x) LinkItems.IsProgram(x)),
                DirectCast(New DataObject(InternalDragFormat, True), ComDataObject),
                ShellItems.GetDataObject(hwnd, list))
            If data Is Nothing Then Return
            Dim ctx As New DragContext With {.Source = fence, .Items = list}
            ' elementi che stanno già sul desktop, rilasciati su un punto vuoto del desktop: niente da fare
            Dim source As New FenceDropSource(Me) With {.InterceptDesktop = list.All(Function(x) DesktopFolders.IsDesktopItem(x))}
            Dim sourcePtr = Marshal.GetComInterfaceForObject(source, GetType(IOleDropSource))
            _drag = ctx
            Try
                Dim effect As UInteger
                ShellNative.SHDoDragDrop(hwnd, data, sourcePtr, ShellNative.DROPEFFECT_COPY Or ShellNative.DROPEFFECT_LINK, effect)
            Catch ex As Exception
                Log.Error("Trascinamento da un contenitore di collegamenti", ex)
            Finally
                _drag = Nothing
                Marshal.Release(sourcePtr)
                If Marshal.IsComObject(data) Then Marshal.ReleaseComObject(data)
            End Try
            If ctx.Handled Then SaveNow()
        End Sub

        Private Const InternalDragFormat As String = "FenceAlternativeVB.Elementi"

        Private Shared Function GetPaths(data As ComDataObject) As String()
            Try
                Dim wrapper As New DataObject(data)
                Return If(TryCast(wrapper.GetData(DataFormats.FileDrop), String()), Array.Empty(Of String)())
            Catch
                Return Array.Empty(Of String)()
            End Try
        End Function

        Public Function QueryDrop(fence As Fence, data As ComDataObject, keyState As UInteger) As UInteger Implements IFenceHost.QueryDrop
            If fence.Frozen Then Return ShellNative.DROPEFFECT_NONE ' contenuto congelato: non si aggiunge né si riordina
            If fence.IsFolder Then Return ShellNative.DROPEFFECT_NONE ' cartella: sola visualizzazione
            If _drag IsNot Nothing Then
                Dim src = _drag.Source
                If Not fence.IsDesktop Then
                    ' verso un contenitore di collegamenti: riordino, spostamento del riferimento o riferimento a icone del desktop
                    ' (da un contenitore del desktop il file resta dov'è, quindi va bene anche se quello è congelato)
                    Return If(src.Frozen AndAlso src.IsLinks, ShellNative.DROPEFFECT_NONE, ShellNative.DROPEFFECT_LINK)
                End If
                If src.IsDesktop Then Return If(src.Frozen, ShellNative.DROPEFFECT_NONE, ShellNative.DROPEFFECT_MOVE)
                ' da un contenitore di collegamenti a uno del desktop: solo elementi che stanno già sul desktop
                Return If(_drag.Items.All(Function(x) DesktopFolders.IsDesktopItem(x)), ShellNative.DROPEFFECT_COPY, ShellNative.DROPEFFECT_NONE)
            End If
            Dim paths = GetPaths(data)
            If paths.Length = 0 Then Return ShellNative.DROPEFFECT_NONE
            If Not fence.IsDesktop Then Return ShellNative.DROPEFFECT_LINK ' collegamenti: si aggiunge solo un riferimento
            If paths.All(Function(p) DesktopFolders.IsDesktopItem(p)) Then Return ShellNative.DROPEFFECT_MOVE
            If (keyState And ShellNative.MK_CONTROL) <> 0UI Then Return ShellNative.DROPEFFECT_COPY
            If (keyState And ShellNative.MK_SHIFT) <> 0UI Then Return ShellNative.DROPEFFECT_MOVE
            Dim desktopRoot = Path.GetPathRoot(DesktopFolders.UserDesktop)
            Return If(paths.Where(Function(p) Not DesktopFolders.IsDesktopItem(p)) _
                           .All(Function(p) String.Equals(Path.GetPathRoot(p), desktopRoot, StringComparison.OrdinalIgnoreCase)),
                ShellNative.DROPEFFECT_MOVE, ShellNative.DROPEFFECT_COPY)
        End Function

        Public Sub Drop(fence As Fence, data As ComDataObject, keyState As UInteger, insertIndex As Integer) Implements IFenceHost.Drop
            If fence.Frozen OrElse fence.IsFolder Then Return
            If _drag IsNot Nothing AndAlso Not fence.IsDesktop Then
                DropOnLinks(fence, _drag.Source, _drag.Items, insertIndex)
                _drag.Handled = True
                Return
            End If
            If _drag IsNot Nothing AndAlso Not _drag.Source.IsDesktop Then
                ' da un contenitore di collegamenti a uno del desktop: entrano le icone del desktop, il riferimento resta
                AddToFence(fence, _drag.Items.Where(Function(x) DesktopFolders.IsDesktopItem(x)).ToList(), insertIndex)
                _drag.Handled = True
                Return
            End If
            If _drag IsNot Nothing Then
                ' da un contenitore (anche lo stesso): cambia solo l'appartenenza o l'ordine
                Dim ids = _drag.Items
                Dim index As Integer = insertIndex
                If _drag.Source Is fence Then
                    index -= fence.Items.Take(Math.Min(insertIndex, fence.Items.Count)).Count(Function(x) ids.Contains(x, StringComparer.OrdinalIgnoreCase))
                End If
                For Each f In _fences.Where(Function(x) x.IsDesktop)
                    If f.Items.RemoveAll(Function(x) ids.Contains(x, StringComparer.OrdinalIgnoreCase)) > 0 AndAlso f IsNot fence Then f.Window?.ItemsChanged()
                Next
                fence.Items.InsertRange(Math.Clamp(index, 0, fence.Items.Count), ids)
                fence.Window?.ItemsChanged()
                _drag.Handled = True
                SaveNow()
                Return
            End If

            Dim paths = GetPaths(data).ToList()
            If Not fence.IsDesktop Then
                AddLinks(fence, paths, insertIndex)
                Return
            End If
            Dim publicItems = paths.Where(Function(p) DesktopFolders.IsOnPublicDesktop(p)).ToList()
            If publicItems.Count > 0 AndAlso Not _publicAccess Then
                ' serve il permesso: lo chiede l'interfaccia, fuori dal trascinamento
                Dim idx As Integer = insertIndex
                _ui.Post(Sub(state) RaiseEvent PublicAccessRequested(fence, publicItems, idx), Nothing)
                paths.RemoveAll(Function(p) DesktopFolders.IsOnPublicDesktop(p))
            End If
            Dim onDesktop = paths.Where(Function(p) DesktopFolders.IsDesktopItem(p)).ToList()
            Dim external = paths.Where(Function(p) Not DesktopFolders.IsDesktopItem(p)).ToList()
            If external.Count > 0 Then
                Dim move As Boolean = QueryDrop(fence, data, keyState) = ShellNative.DROPEFFECT_MOVE
                onDesktop.AddRange(FileOps.BringToDesktop(Owner(fence), external, move))
            End If
            AddToFence(fence, onDesktop, insertIndex)
        End Sub

        ''' <summary>
        ''' Rende visibili le icone del desktop comune presenti nei contenitori, le toglie dai contenitori
        ''' e le sistema nei punti liberi vicino al contenitore da cui escono. Restituisce quante sono.
        ''' Va chiamato prima di togliere il permesso: serve proprio per togliere l'attributo "nascosto".
        ''' </summary>
        Public Function ReleasePublicItems() As Integer
            Dim count As Integer = 0
            For Each f In _fences.Where(Function(x) x.IsDesktop)
                Dim items = f.Items.Where(Function(x) DesktopFolders.IsOnPublicDesktop(x)).ToList()
                If items.Count = 0 Then Continue For
                For Each id In items
                    f.Items.RemoveAll(Function(x) String.Equals(x, id, StringComparison.OrdinalIgnoreCase))
                    Unhide(id)
                Next
                PlaceFree(items, f.Bounds)
                f.Window?.ItemsChanged()
                count += items.Count
            Next
            SaveNow()
            Return count
        End Function

        ''' <summary>Aggiunge elementi del desktop al contenitore (usato anche dopo la concessione del permesso).</summary>
        Public Sub AddItems(fence As Fence, paths As IReadOnlyList(Of String), index As Integer)
            If Not _fences.Contains(fence) OrElse fence.Frozen OrElse fence.IsFolder Then Return
            If fence.IsDesktop Then AddToFence(fence, paths, index) Else AddLinks(fence, paths, index)
        End Sub

        Private Sub AddToFence(fence As Fence, paths As IReadOnlyList(Of String), index As Integer)
            Dim added As New List(Of String)()
            For Each p In paths.Distinct(StringComparer.OrdinalIgnoreCase)
                If Not ShellItems.Exists(p) Then Continue For
                For Each f In _fences.Where(Function(x) x.IsDesktop)
                    If f.Items.RemoveAll(Function(x) String.Equals(x, p, StringComparison.OrdinalIgnoreCase)) > 0 AndAlso f IsNot fence Then f.Window?.ItemsChanged()
                Next
                If Not Hide(p) Then
                    RaiseEvent Notice(L.F("notice.accessDenied", Path.GetFileName(p)))
                    Continue For
                End If
                added.Add(p)
            Next
            index = Math.Clamp(index, 0, fence.Items.Count)
            fence.Items.InsertRange(index, added)
            fence.Window?.ItemsChanged()
            SaveNow()
        End Sub

        ' =====================================================================
        ' Contenitori di collegamenti
        ' =====================================================================

        ''' <summary>
        ''' Aggiunge riferimenti a file e cartelle di qualsiasi posizione: niente viene spostato o nascosto.
        ''' I collegamenti .lnk/.url vengono copiati nella cartella Collegamenti, così restano validi anche se
        ''' l'originale viene eliminato. Un elemento già presente nel contenitore viene solo spostato nel punto indicato.
        ''' </summary>
        ''' <returns>Elementi aggiunti (per i .lnk/.url, le copie).</returns>
        Private Function AddLinks(fence As Fence, paths As IEnumerable(Of String), index As Integer) As List(Of String)
            Dim added As New List(Of String)()
            For Each p In paths.Distinct(StringComparer.OrdinalIgnoreCase).ToList()
                Dim item = p
                If LinkItems.IsShortcutFile(p) Then
                    ' .lnk/.url: diventa una voce di collegamenti.json (il file originale non serve più)
                    item = ConvertShortcut(p)
                    If item Is Nothing Then
                        RaiseEvent Notice(L.F("links.convertFailed", Path.GetFileName(p)))
                        Continue For
                    End If
                End If
                If added.Contains(item, StringComparer.OrdinalIgnoreCase) Then Continue For
                Dim existing As Integer = fence.Items.FindIndex(Function(x) String.Equals(x, item, StringComparison.OrdinalIgnoreCase))
                If existing >= 0 Then
                    fence.Items.RemoveAt(existing)
                    If existing < index Then index -= 1
                End If
                added.Add(item)
            Next
            index = Math.Clamp(index, 0, fence.Items.Count)
            fence.Items.InsertRange(index, added)
            CheckLinks()
            fence.Window?.ItemsChanged()
            SaveNow()
            Return added
        End Function

        ''' <summary>Rilascio di elementi trascinati da un contenitore su un contenitore di collegamenti.</summary>
        Private Sub DropOnLinks(fence As Fence, source As Fence, ids As IReadOnlyList(Of String), insertIndex As Integer)
            If source Is fence Then
                ' riordino
                Dim index As Integer = insertIndex - fence.Items.Take(Math.Min(insertIndex, fence.Items.Count)) _
                                                     .Count(Function(x) ids.Contains(x, StringComparer.OrdinalIgnoreCase))
                fence.Items.RemoveAll(Function(x) ids.Contains(x, StringComparer.OrdinalIgnoreCase))
                fence.Items.InsertRange(Math.Clamp(index, 0, fence.Items.Count), ids)
                fence.Window?.ItemsChanged()
                SaveNow()
                Return
            End If
            If source.IsLinks Then
                ' da un altro contenitore di collegamenti: il riferimento si sposta
                source.Items.RemoveAll(Function(x) ids.Contains(x, StringComparer.OrdinalIgnoreCase))
                source.Window?.ItemsChanged()
            End If
            ' da un contenitore del desktop: il file resta nel suo contenitore, qui si aggiunge un riferimento
            AddLinks(fence, ids, insertIndex)
        End Sub

        ''' <summary>Percorso da verificare e da cui prendere l'icona: l'eseguibile per i programmi, l'elemento stesso per il resto.</summary>
        Private Function Target(item As String) As String
            If Not LinkItems.IsProgram(item) Then Return item
            Dim pl As ProgramLink = Nothing
            If Not _programs.TryGetValue(item, pl) OrElse LinkItems.IsAlwaysAvailable(pl) Then Return "" ' nessun file da verificare
            Return Environment.ExpandEnvironmentVariables(pl.Path)
        End Function

        ''' <summary>
        ''' Converte un collegamento (.lnk/.url) in una voce di collegamenti.json, con la sua icona (se ne ha una propria)
        ''' come icona personalizzata. Restituisce l'identificatore della voce, o null se il file non si legge.
        ''' </summary>
        Private Function ConvertShortcut(path As String) As String
            Dim r = ShellLinkReader.Read(path)
            If r?.Program Is Nothing Then Return Nothing
            Dim id = LinkItems.NewProgramId()
            _programs(id) = r.Program
            If r.Icon IsNot Nothing Then
                Try
                    Dim name = IconPicker.Store(r.Icon)
                    If name IsNot Nothing Then _customIcons(id) = name
                Finally
                    r.Icon.Dispose()
                End Try
            End If
            Log.Info($"Collegamento {path} convertito in voce {id}")
            Return id
        End Function

        ''' <summary>Nome e icona personalizzati di un elemento passano al nuovo identificatore (conversione delle copie).</summary>
        Private Sub MoveItemData(oldId As String, newId As String)
            Dim value As String = Nothing
            If _customNames.TryGetValue(oldId, value) Then
                _customNames.Remove(oldId)
                _customNames(newId) = value
            End If
            If _customIcons.TryGetValue(oldId, value) Then
                _customIcons.Remove(oldId)
                _customIcons(newId) = value ' quella scelta dall'utente prevale su quella del collegamento
            End If
        End Sub

        ''' <summary>Avvia un programma con i suoi parametri, la cartella di lavoro e il tipo di finestra scelti.</summary>
        Private Sub StartProgram(pl As ProgramLink)
            If Not String.IsNullOrEmpty(pl.ShortcutData) Then
                Try
                    LinkItems.LaunchStoredShortcut(pl)
                Catch ex As Exception
                    Log.Error($"Avvio del collegamento salvato {pl.Name}", ex)
                    RaiseEvent Notice(L.F("links.startFailed", pl.Name))
                End Try
                Return
            End If
            If LinkItems.IsUrl(pl.Path) Then
                Try
                    Process.Start(New ProcessStartInfo(pl.Path.Trim()) With {.UseShellExecute = True})?.Dispose()
                Catch ex As Exception
                    Log.Error($"Apertura dell'indirizzo {pl.Path}", ex)
                    RaiseEvent Notice(L.F("links.startFailed", pl.Path))
                End Try
                Return
            End If
            Dim exe = Environment.ExpandEnvironmentVariables(pl.Path)
            Try
                Dim dir = If(String.IsNullOrWhiteSpace(pl.WorkingDirectory), If(IO.Path.GetDirectoryName(exe), ""), Environment.ExpandEnvironmentVariables(pl.WorkingDirectory))
                Process.Start(New ProcessStartInfo(exe) With {
                    .Arguments = If(pl.Arguments, ""),
                    .UseShellExecute = True,
                    .WorkingDirectory = dir,
                    .WindowStyle = If(pl.WindowStyle = 1, ProcessWindowStyle.Minimized, If(pl.WindowStyle = 2, ProcessWindowStyle.Maximized, ProcessWindowStyle.Normal))
                })
            Catch ex As Exception
                Log.Error($"Avvio non riuscito: {exe} {pl.Arguments}", ex)
                RaiseEvent Notice(L.F("links.startFailed", IO.Path.GetFileName(exe)))
            End Try
        End Sub

        Public Function IsProgramItem(item As String) As Boolean Implements IFenceHost.IsProgramItem
            Return LinkItems.IsProgram(item)
        End Function

        ' =====================================================================
        ' Elenco dei collegamenti predefiniti (elenco.json)
        ' =====================================================================

        Public ReadOnly Property Catalog As LinkCatalog
            Get
                Return _catalog
            End Get
        End Property

        ''' <summary>Aggiunge in fondo al contenitore di collegamenti una copia di ogni elemento dell'elenco; restituisce quante.</summary>
        Public Function AddFromCatalog(fence As Fence, entries As IEnumerable(Of CatalogEntry)) As Integer
            If Not fence.IsLinks OrElse fence.Frozen OrElse Not _fences.Contains(fence) Then Return 0
            Dim n As Integer = 0
            For Each e In entries
                Dim id = LinkItems.NewProgramId()
                ApplyCatalogEntry(id, e)
                fence.Items.Add(id)
                n += 1
            Next
            If n = 0 Then Return 0
            CheckLinks()
            fence.Window?.ItemsChanged()
            SaveNow()
            Return n
        End Function

        ''' <summary>Copia nella voce i dati, il nome e l'icona dell'elemento dell'elenco (sostituendo quelli personalizzati).</summary>
        Private Sub ApplyCatalogEntry(id As String, e As CatalogEntry)
            Dim pl = e.Link.Clone()
            pl.SourceId = e.Id
            If String.IsNullOrWhiteSpace(pl.Name) Then pl.Name = LinkCatalog.DisplayName(e)
            _programs(id) = pl
            _customNames.Remove(id)
            _customIcons.Remove(id)
            If Not String.IsNullOrEmpty(e.IconPng) Then
                Using bmp = IconPicker.FromPngBase64(e.IconPng, 256)
                    Dim name = If(bmp Is Nothing, Nothing, IconPicker.Store(bmp))
                    If name IsNot Nothing Then _customIcons(id) = name
                End Using
            End If
            _linkState.Remove(id)
            ShellItems.InvalidateIcon(Target(id))
        End Sub

        ''' <summary>Voci copiate dall'elemento dell'elenco che stanno in contenitori non congelati.</summary>
        Private Function ItemsFromCatalog(entryId As String) As List(Of String)
            Return _programs.Where(Function(kv) String.Equals(kv.Value.SourceId, entryId, StringComparison.OrdinalIgnoreCase)) _
                            .Select(Function(kv) kv.Key) _
                            .Where(Function(id) _fences.Any(Function(f) f.IsLinks AndAlso Not f.Frozen AndAlso f.Items.Contains(id, StringComparer.OrdinalIgnoreCase))) _
                            .ToList()
        End Function

        ''' <summary>Quante voci dei contenitori (non congelati) vengono dall'elemento dell'elenco.</summary>
        Public Function CountFromCatalog(entryId As String) As Integer
            Return ItemsFromCatalog(entryId).Count
        End Function

        ''' <summary>Riallinea all'elemento dell'elenco tutte le voci copiate da esso; restituisce quante.</summary>
        Public Function UpdateFromCatalog(entryId As String) As Integer
            Dim e = _catalog.Find(entryId)
            If e Is Nothing Then Return 0
            Dim ids = ItemsFromCatalog(entryId)
            For Each id In ids
                ApplyCatalogEntry(id, e)
            Next
            If ids.Count = 0 Then Return 0
            CheckLinks()
            RenderFencesWith(ids)
            SaveNow()
            Return ids.Count
        End Function

        ' ---- Elenco di base (aggiornamento da rete) ----

        ''' <summary>Esito di un aggiornamento dell'elenco di base.</summary>
        Public NotInheritable Class CatalogUpdateResult
            Public Property Ok As Boolean
            Public Property Message As String = ""
            Public Property Merge As LinkCatalog.MergeResult
            ''' <summary>Copie nei contenitori (non congelati) degli elementi cambiati.</summary>
            Public Property Copies As Integer
            ''' <summary>Testo dell'esito per le Impostazioni (data e numero di elementi, oppure l'errore).</summary>
            Public Property Status As String = ""
        End Class

        ''' <summary>
        ''' Scarica l'elenco di base e lo unisce all'elenco locale. Automatico (avvio, timer): in caso di errore solo il
        ''' registro; se qualcosa è cambiato, un avviso. A mano: l'esito lo mostra chi chiama. Le copie nei contenitori
        ''' non vengono mai cambiate qui.
        ''' </summary>
        ''' <param name="source">Percorso da usare (null = quello delle Impostazioni).</param>
        Public Async Function UpdateCatalogAsync(source As String, manual As Boolean) As Task(Of CatalogUpdateResult)
            Dim r As New CatalogUpdateResult()
            source = If(source, Settings.CatalogSourcePath)?.Trim()
            If String.IsNullOrEmpty(source) Then
                r.Message = L.T("catalog.remoteNoSource")
                Return r
            End If
            If _catalogUpdating Then
                r.Message = L.T("catalog.remoteBusy")
                Return r
            End If
            _catalogUpdating = True
            _catalogLastAttempt = DateTime.Now
            Try
                Dim text = Await RemoteFile.ReadTextAsync(source, TimeSpan.FromSeconds(15))
                Dim data = Await Task.Run(Function() Storage.ParseCatalog(text))
                If _shutDown Then Return r
                r.Merge = _catalog.Merge(data, source)
                _catalog.Save()
                r.Copies = r.Merge.ChangedIds.Sum(Function(id) CountFromCatalog(id))
                r.Ok = True
                r.Status = L.F("catalog.remoteStatusOk", DateTime.Now.ToString("g"), r.Merge.Total)
                Log.Info($"Elenco di base aggiornato da {source}: {r.Merge.Total} elementi ({r.Merge.Added} nuovi, {r.Merge.Changed} cambiati, {r.Merge.Removed} tolti)")
                If Not manual AndAlso r.Merge.Added + r.Merge.Changed + r.Merge.Removed > 0 Then
                    Dim notice = L.F("catalog.remoteUpdated", r.Merge.Added, r.Merge.Changed, r.Merge.Removed)
                    If r.Copies > 0 Then notice &= " " & L.F("catalog.remoteCopiesHint", r.Copies)
                    RaiseEvent Notice(notice)
                End If
            Catch ex As Exception
                Log.Error($"Aggiornamento dell'elenco di base da {source}", ex)
                r.Message = ex.Message
                r.Status = L.F("catalog.remoteStatusError", DateTime.Now.ToString("g"), ex.Message)
            Finally
                _catalogUpdating = False
            End Try
            Settings.CatalogLastResult = r.Status
            If Not _shutDown Then SaveNow()
            Return r
        End Function

        ''' <summary>Aggiornamento automatico in background (senza attendere l'esito).</summary>
        Public Sub UpdateCatalogInBackground()
            If String.IsNullOrWhiteSpace(Settings.CatalogSourcePath) Then Return
            Dim ignored = UpdateCatalogAsync(Nothing, manual:=False)
        End Sub

        ''' <summary>Riallinea all'elenco le copie nei contenitori degli elementi indicati; restituisce quante.</summary>
        Public Function UpdateCopiesFromCatalog(entryIds As IEnumerable(Of String)) As Integer
            Dim n As Integer = 0
            For Each id In entryIds
                n += UpdateFromCatalog(id)
            Next
            Return n
        End Function

        ''' <summary>Fonte tolta dalle Impostazioni: via gli elementi dell'elenco di base (le copie nei contenitori restano).</summary>
        Public Sub ClearRemoteCatalog()
            If _catalog.RemoveRemote() = 0 Then Return
            _catalog.Save()
            Settings.CatalogLastResult = ""
        End Sub

        ''' <summary>Ogni 15 minuti: aggiornamento automatico se è passato l'intervallo scelto.</summary>
        Private Sub CatalogTimerTick()
            Dim hours = Settings.CatalogUpdateHours
            If hours <= 0 OrElse String.IsNullOrWhiteSpace(Settings.CatalogSourcePath) Then Return
            If DateTime.Now - _catalogLastAttempt < TimeSpan.FromHours(hours) Then Return
            UpdateCatalogInBackground()
        End Sub

        Public Function CanUpdateFromCatalog(items As IReadOnlyList(Of String)) As Boolean Implements IFenceHost.CanUpdateFromCatalog
            Return items.Any(Function(x) SourceEntry(x) IsNot Nothing)
        End Function

        Private Function SourceEntry(item As String) As CatalogEntry
            Dim pl As ProgramLink = Nothing
            If Not LinkItems.IsProgram(item) OrElse Not _programs.TryGetValue(item, pl) Then Return Nothing
            Return _catalog.Find(pl.SourceId)
        End Function

        ''' <summary>"Aggiorna dall'elenco" dal menu degli elementi selezionati.</summary>
        Public Sub UpdateItemsFromCatalog(fence As Fence, items As IReadOnlyList(Of String)) Implements IFenceHost.UpdateItemsFromCatalog
            If fence.Frozen Then Return
            Dim done As New List(Of String)()
            For Each id In items
                Dim e = SourceEntry(id)
                If e Is Nothing Then Continue For
                ApplyCatalogEntry(id, e)
                done.Add(id)
            Next
            If done.Count = 0 Then Return
            CheckLinks()
            RenderFencesWith(done)
            SaveNow()
        End Sub

        ''' <summary>
        ''' "Aggiungi all'elenco": ogni elemento selezionato diventa un elemento dell'elenco, con il nome e l'icona
        ''' mostrati. Le voci (programmi, collegamenti) restano legate al nuovo elemento per "Aggiorna dall'elenco".
        ''' </summary>
        Public Sub AddItemsToCatalog(fence As Fence, items As IReadOnlyList(Of String)) Implements IFenceHost.AddItemsToCatalog
            If Not fence.IsLinks Then Return
            Dim n As Integer = 0
            For Each item In items
                Dim pl As ProgramLink = Nothing
                Dim isProgram = LinkItems.IsProgram(item)
                If isProgram AndAlso Not _programs.TryGetValue(item, pl) Then Continue For ' voce mancante
                Dim e As New CatalogEntry With {
                    .Link = If(isProgram, pl.Clone(), New ProgramLink With {.Path = item})
                }
                e.Link.Name = DisplayName(item)
                Dim iconName As String = Nothing
                If _customIcons.TryGetValue(item, iconName) Then
                    Dim bmp = IconPicker.Get(iconName, 256) ' della cache: non va liberata
                    If bmp IsNot Nothing Then e.IconPng = If(IconPicker.ToPngBase64(bmp), "")
                End If
                Dim added = _catalog.Add(e)
                If isProgram AndAlso Not fence.Frozen Then pl.SourceId = added.Id
                n += 1
            Next
            If n = 0 Then Return
            _catalog.Save()
            SaveNow()
            RaiseEvent Notice(L.F("catalog.addedNotice", n))
        End Sub

        Public Sub EditProgram(fence As Fence, item As String) Implements IFenceHost.EditProgram
            If LinkItems.IsProgram(item) AndAlso Not fence.Frozen Then _ui.Post(Sub(state) RaiseEvent ProgramEditRequested(fence, item), Nothing)
        End Sub

        ''' <summary>Dati di un programma (copia), o null.</summary>
        Public Function GetProgram(item As String) As ProgramLink
            Dim pl As ProgramLink = Nothing
            Return If(_programs.TryGetValue(item, pl), pl.Clone(), Nothing)
        End Function

        ''' <summary>Aggiunge un programma in fondo al contenitore di collegamenti e ne restituisce l'identificatore.</summary>
        Public Function AddProgram(fence As Fence, program As ProgramLink) As String
            If Not fence.IsLinks OrElse fence.Frozen OrElse Not _fences.Contains(fence) Then Return Nothing
            Dim id = LinkItems.NewProgramId()
            _programs(id) = program.Clone()
            fence.Items.Add(id)
            CheckLinks()
            fence.Window?.ItemsChanged()
            SaveNow()
            Return id
        End Function

        ''' <summary>Cambia i dati di un programma ("Modifica collegamento…"); il nome scelto qui sostituisce quello di "Rinomina".</summary>
        Public Sub UpdateProgram(item As String, program As ProgramLink)
            Dim old As ProgramLink = Nothing
            If Not _programs.TryGetValue(item, old) Then Return
            Dim updated = program.Clone()
            updated.SourceId = old.SourceId ' resta legata all'elemento dell'elenco ("Aggiorna dall'elenco")
            _programs(item) = updated
            _customNames.Remove(item)
            _linkState.Remove(item) ' da verificare di nuovo (l'eseguibile può essere cambiato)
            CheckLinks()
            RenderFencesWith({item})
            SaveNow()
        End Sub

        ''' <summary>
        ''' Aggiunge al contenitore di collegamenti un riferimento a un file (come trascinandolo).
        ''' Restituisce l'elemento aggiunto (per un .lnk/.url la copia), o null.
        ''' </summary>
        Public Function AddFileLink(fence As Fence, path As String) As String
            If Not fence.IsLinks OrElse fence.Frozen OrElse Not _fences.Contains(fence) Then Return Nothing
            Return AddLinks(fence, {path}, fence.Items.Count).FirstOrDefault()
        End Function

        ''' <summary>Elemento di un contenitore di collegamenti verificato e raggiungibile.</summary>
        Private Function IsVerified(item As String) As Boolean
            Dim ok As Boolean
            Return _linkState.TryGetValue(item, ok) AndAlso ok
        End Function

        ''' <summary>Elemento di un contenitore di collegamenti verificato e non raggiungibile.</summary>
        Private Function IsUnavailable(item As String) As Boolean
            Dim ok As Boolean
            Return _linkState.TryGetValue(item, ok) AndAlso Not ok
        End Function

        Public Function IsItemUnavailable(fence As Fence, item As String) As Boolean Implements IFenceHost.IsItemUnavailable
            Return fence.IsLinks AndAlso IsUnavailable(item)
        End Function

        Public Function IsItemReachable(fence As Fence, item As String) As Boolean Implements IFenceHost.IsItemReachable
            ' i programmi non sono file: niente menu di Windows né copia
            Return Not fence.IsLinks OrElse (IsVerified(item) AndAlso Not LinkItems.IsProgram(item))
        End Function

        ''' <summary>
        ''' Icona da mostrare: quella personalizzata se c'è, altrimenti quella di Windows. Per gli elementi dei collegamenti
        ''' non (ancora) verificati, l'icona generica del tipo di file, che non richiede di accedere al file.
        ''' </summary>
        Public Function ItemIcon(fence As Fence, item As String, sizePx As Integer) As Bitmap Implements IFenceHost.ItemIcon
            Dim custom = CustomIcon(item, sizePx)
            If custom IsNot Nothing Then Return custom
            Dim pl As ProgramLink = Nothing
            If fence.IsLinks AndAlso LinkItems.IsProgram(item) AndAlso _programs.TryGetValue(item, pl) AndAlso LinkItems.IsAlwaysAvailable(pl) Then
                ' senza un file da cui prenderla: l'icona generica dei collegamenti Internet o dei collegamenti
                Return ShellItems.GetIcon(If(String.IsNullOrEmpty(pl.ShortcutData), "collegamento.url", "collegamento.lnk"), sizePx, generic:=True)
            End If
            Dim path = If(fence.IsLinks, Target(item), item)
            If path.Length = 0 Then Return Nothing
            Return ShellItems.GetIcon(path, sizePx, generic:=fence.IsLinks AndAlso Not IsVerified(item))
        End Function

        Private Function SetLinkState(path As String, available As Boolean) As Boolean
            Dim old As Boolean
            If _linkState.TryGetValue(path, old) AndAlso old = available Then Return False
            _linkState(path) = available
            If available Then ShellItems.InvalidateIcon(Target(path)) ' nome e icona letti di nuovo
            Return True
        End Function

        Private Sub RenderLinkFences()
            For Each f In _fences
                If f.IsLinks Then f.Window?.Render()
            Next
        End Sub

        ''' <summary>
        ''' Verifica quali elementi dei contenitori di collegamenti sono raggiungibili: subito quelli locali, in
        ''' background quelli di rete (che possono bloccare per molti secondi). Chiamata all'avvio, a ogni
        ''' aggiunta e ogni 30 secondi. Aggiorna anche le copie salvate con un'altra cartella dati.
        ''' </summary>
        Private Sub CheckLinks()
            Dim changed As Boolean = False
            Dim remapped As Boolean = False
            For Each f In _fences.Where(Function(x) x.IsLinks)
                Dim fenceChanged As Boolean = False
                For i As Integer = 0 To f.Items.Count - 1
                    Dim mapped = LinkItems.Remap(f.Items(i))
                    ' copie dei collegamenti salvate fino alla 0.7 nella cartella Collegamenti: diventano voci
                    If LinkItems.IsShortcutFile(mapped) AndAlso LinkItems.IsStoredCopy(mapped) AndAlso File.Exists(mapped) Then
                        Dim converted = ConvertShortcut(mapped)
                        If converted IsNot Nothing Then
                            MoveItemData(f.Items(i), converted)
                            mapped = converted
                        End If
                    End If
                    If String.Equals(mapped, f.Items(i), StringComparison.OrdinalIgnoreCase) Then Continue For
                    f.Items(i) = mapped
                    fenceChanged = True
                Next
                If fenceChanged Then
                    f.Window?.ItemsChanged()
                    remapped = True
                End If
            Next

            Dim paths = _fences.Where(Function(x) x.IsLinks).SelectMany(Function(x) x.Items).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
            For Each k In _linkState.Keys.Where(Function(x) Not paths.Contains(x, StringComparer.OrdinalIgnoreCase)).ToList()
                _linkState.Remove(k)
            Next
            Dim remote As New List(Of (Item As String, Path As String))()
            For Each p In paths
                Dim pl As ProgramLink = Nothing
                If LinkItems.IsProgram(p) AndAlso _programs.TryGetValue(p, pl) AndAlso LinkItems.IsAlwaysAvailable(pl) Then
                    If SetLinkState(p, True) Then changed = True
                    Continue For
                End If
                Dim t = Target(p)
                If LinkItems.IsNetworkPath(t) Then
                    remote.Add((p, t))
                ElseIf SetLinkState(p, t.Length > 0 AndAlso ShellItems.Exists(t)) Then
                    changed = True
                End If
            Next
            If changed OrElse remapped Then RenderLinkFences()
            If remapped Then ScheduleSave()

            If remote.Count = 0 OrElse _linkCheckRunning Then Return
            _linkCheckRunning = True
            Task.Run(Function() remote.Select(Function(r) (Path:=r.Item, Ok:=ShellItems.Exists(r.Path))).ToList()) _
                .ContinueWith(Sub(t)
                                  _ui.Post(Sub(state)
                                               _linkCheckRunning = False
                                               If t.IsFaulted OrElse _shutDown Then Return
                                               Dim any As Boolean = False
                                               For Each r In t.Result
                                                   If IsLinkItem(r.Path) AndAlso SetLinkState(r.Path, r.Ok) Then any = True
                                               Next
                                               If any Then RenderLinkFences()
                                           End Sub, Nothing)
                              End Sub, TaskScheduler.Default)
        End Sub

        ' =====================================================================
        ' Contenitori Cartella (sola visualizzazione)
        ' =====================================================================

        Private Function FolderViewOf(f As Fence) As FolderView
            Dim v As FolderView = Nothing
            If Not _folders.TryGetValue(f, v) Then
                v = New FolderView()
                _folders(f) = v
            End If
            Return v
        End Function

        Private Sub RefreshAllFolders()
            For Each f In _fences.Where(Function(x) x.IsFolder).ToList()
                RefreshFolder(f)
            Next
        End Sub

        ''' <summary>
        ''' Rilegge la cartella in background (può essere di rete) e aggiorna il contenitore; prepara anche
        ''' l'osservazione delle modifiche. Chiamata alla creazione, all'avvio, quando la cartella cambia e ogni 30 secondi.
        ''' </summary>
        Private Sub RefreshFolder(f As Fence)
            If Not f.IsFolder OrElse Not _fences.Contains(f) OrElse _shutDown Then Return
            Dim v = FolderViewOf(f)
            If v.Loading Then
                v.Pending = True
                Return
            End If
            v.Loading = True
            Dim folder = Environment.ExpandEnvironmentVariables(f.FolderPath)
            Dim filter = f.FolderFilter, sort = f.FolderSort
            Dim needWatcher As Boolean = v.Watcher Is Nothing OrElse Not String.Equals(v.WatchedPath, folder, StringComparison.OrdinalIgnoreCase)
            Task.Run(Function()
                         Dim r = FolderItems.Read(folder, filter, sort)
                         Dim w As FileSystemWatcher = Nothing
                         If Not r.Unreachable AndAlso needWatcher Then w = CreateFolderWatcher(f, folder)
                         Return (Result:=r, Watcher:=w)
                     End Function) _
                .ContinueWith(Sub(t) _ui.Post(Sub(state) FolderRead(f, folder, needWatcher, t), Nothing), TaskScheduler.Default)
        End Sub

        Private Sub FolderRead(f As Fence, folder As String, needWatcher As Boolean, t As Task(Of (Result As FolderReadResult, Watcher As FileSystemWatcher)))
            Dim v = FolderViewOf(f)
            v.Loading = False
            Dim r = If(t.IsFaulted, New FolderReadResult With {.Unreachable = True}, t.Result.Result)
            Dim w = If(t.IsFaulted, Nothing, t.Result.Watcher)
            If Not _fences.Contains(f) OrElse _shutDown Then
                w?.Dispose()
                _folders.Remove(f)
                Return
            End If
            If needWatcher AndAlso w IsNot Nothing Then
                v.Watcher?.Dispose()
                v.Watcher = w
                v.WatchedPath = folder
            ElseIf w IsNot Nothing Then
                w.Dispose()
            End If
            If r.Unreachable Then
                ' non raggiungibile: si riprova al prossimo controllo, con una nuova osservazione
                v.Watcher?.Dispose()
                v.Watcher = Nothing
                v.WatchedPath = Nothing
            End If
            Dim titleChanged As Boolean = v.Unreachable <> r.Unreachable OrElse v.Total <> r.Total OrElse Not v.Loaded
            v.Unreachable = r.Unreachable
            v.Total = r.Total
            v.Loaded = True
            Dim previous As New HashSet(Of String)(v.All, StringComparer.OrdinalIgnoreCase)
            For Each p In r.Items
                If Not previous.Contains(p) Then ShellItems.InvalidateIcon(p) ' file nuovo o rinominato: icona e nome letti di nuovo
            Next
            v.All = r.Items
            v.Infos = r.Infos
            ApplyFolderItems(f, v, titleChanged)
            If v.Pending Then
                v.Pending = False
                RefreshFolder(f)
            End If
        End Sub

        ''' <summary>
        ''' Elementi mostrati: quelli letti dalla cartella che corrispondono alla ricerca (nome mostrato o nome del file
        ''' che contiene il testo, senza distinguere maiuscole e minuscole), fino al numero massimo del contenitore.
        ''' </summary>
        Private Sub ApplyFolderItems(f As Fence, v As FolderView, forceRender As Boolean)
            Dim search = If(f.SearchText, "").Trim()
            Dim matches As IEnumerable(Of String) = v.All
            If search.Length > 0 Then
                matches = v.All.Where(Function(p)
                                          Dim custom As String = Nothing
                                          If _customNames.TryGetValue(p, custom) AndAlso custom.IndexOf(search, StringComparison.CurrentCultureIgnoreCase) >= 0 Then Return True
                                          Return LinkItems.FallbackName(p).IndexOf(search, StringComparison.CurrentCultureIgnoreCase) >= 0
                                      End Function)
            End If
            Dim list = matches.ToList()
            Dim changedCount As Boolean = v.Matches <> list.Count
            v.Matches = list.Count
            Dim shown = list.Take(f.FolderMaxItems).ToList()
            If Not f.Items.SequenceEqual(shown, StringComparer.OrdinalIgnoreCase) Then
                f.Items.Clear()
                f.Items.AddRange(shown)
                f.Window?.ItemsChanged()
            ElseIf forceRender OrElse changedCount Then
                f.Window?.Render()
            End If
        End Sub

        ''' <summary>Imposta il testo cercato in un contenitore Cartella e aggiorna subito gli elementi mostrati (senza rileggere la cartella).</summary>
        Public Sub SetSearch(f As Fence, text As String)
            If Not f.IsFolder OrElse Not _fences.Contains(f) Then Return
            text = If(text, "")
            If String.Equals(f.SearchText, text, StringComparison.Ordinal) Then Return
            f.SearchText = text
            ApplyFolderItems(f, FolderViewOf(f), forceRender:=True)
        End Sub

        Public Sub RequestSearch(fence As Fence, initialText As String) Implements IFenceHost.RequestSearch
            If fence.IsFolder Then _ui.Post(Sub(state) RaiseEvent SearchRequested(fence, initialText), Nothing)
        End Sub

        ''' <summary>Osservazione della cartella (nel thread della lettura): ogni modifica fa rileggere il contenitore.</summary>
        Private Function CreateFolderWatcher(f As Fence, folder As String) As FileSystemWatcher
            Try
                Dim w As New FileSystemWatcher(folder) With {
                    .IncludeSubdirectories = False,
                    .NotifyFilter = NotifyFilters.FileName Or NotifyFilters.DirectoryName Or NotifyFilters.LastWrite Or NotifyFilters.Attributes
                }
                Dim changed As FileSystemEventHandler = Sub(s, e) _ui.Post(Sub(state) MarkFolderDirty(f), Nothing)
                AddHandler w.Created, changed
                AddHandler w.Deleted, changed
                AddHandler w.Changed, changed
                AddHandler w.Renamed, Sub(s, e) _ui.Post(Sub(state) MarkFolderDirty(f), Nothing)
                AddHandler w.Error, Sub(s, e) _ui.Post(Sub(state)
                                                           Log.Info($"Osservazione della cartella {folder} interrotta: {e.GetException()?.Message}")
                                                           Dim v As FolderView = Nothing
                                                           If _folders.TryGetValue(f, v) Then
                                                               v.Watcher?.Dispose()
                                                               v.Watcher = Nothing
                                                               v.WatchedPath = Nothing
                                                           End If
                                                           MarkFolderDirty(f)
                                                       End Sub, Nothing)
                w.EnableRaisingEvents = True
                Return w
            Catch ex As Exception
                ' senza osservazione la cartella si aggiorna comunque ogni 30 secondi
                Log.Info($"Osservazione della cartella {folder} non avviata: {ex.Message}")
                Return Nothing
            End Try
        End Function

        Private Sub MarkFolderDirty(f As Fence)
            If Not _fences.Contains(f) Then Return
            _folderDirty.Add(f)
            _folderTimer.Stop()
            _folderTimer.Start()
        End Sub

        Private Sub StopFolder(f As Fence)
            Dim v As FolderView = Nothing
            If _folders.TryGetValue(f, v) Then
                v.Watcher?.Dispose()
                _folders.Remove(f)
            End If
            _folderDirty.Remove(f)
        End Sub

        Private Sub StopAllFolders()
            For Each v In _folders.Values
                v.Watcher?.Dispose()
            Next
            _folders.Clear()
            _folderDirty.Clear()
        End Sub

        ''' <summary>
        ''' Cambia cartella, ordinamento (0–6), filtro e (se indicato) numero massimo di elementi
        ''' di un contenitore Cartella e la rilegge.
        ''' </summary>
        Public Sub SetFolderOptions(f As Fence, folderPath As String, sort As Integer, filter As String, Optional maxItems As Integer = 0)
            If Not f.IsFolder Then Return
            folderPath = If(folderPath, "").Trim()
            sort = Math.Clamp(sort, 0, FolderItems.MaxSort)
            filter = If(filter, "").Trim()
            Dim max As Integer = If(maxItems > 0, FolderItems.ClampMaxItems(maxItems), f.FolderMaxItems)
            If String.Equals(f.FolderPath, folderPath, StringComparison.OrdinalIgnoreCase) AndAlso f.FolderSort = sort AndAlso f.FolderFilter = filter _
                AndAlso f.FolderMaxItems = max Then Return
            f.FolderPath = folderPath
            f.FolderSort = sort
            f.FolderFilter = filter
            f.FolderMaxItems = max
            ScheduleSave()
            RefreshFolder(f)
        End Sub

        ''' <summary>Ordina per data di ultima modifica (dalla più recente o dalla meno recente): solo i contenitori Cartella.</summary>
        Public Sub SortFenceByModified(f As Fence, newestFirst As Boolean)
            If f.IsFolder Then SetFolderOptions(f, f.FolderPath, If(newestFirst, 5, 6), f.FolderFilter)
        End Sub

        ''' <summary>Visualizzazione di un contenitore Cartella: 0 = icone, 1 = dettagli.</summary>
        Public Sub SetFolderView(f As Fence, view As Integer)
            If Not f.IsFolder Then Return
            view = Math.Clamp(view, 0, 1)
            If f.FolderView = view Then Return
            f.FolderView = view
            f.Reconstrain() ' larghezza e altezza adattate dipendono dalla vista
            f.Window?.SyncBounds()
            f.Window?.ItemsChanged()
            ScheduleSave()
        End Sub

        ''' <summary>
        ''' Vista Dettagli, clic sull'intestazione di una colonna (0 = nome, 1 = data di modifica, 2 = tipo): ordina per
        ''' quella colonna; un secondo clic sulla stessa colonna inverte l'ordine (il tipo ha un solo ordine).
        ''' </summary>
        Public Sub SortFolderByColumn(f As Fence, column As Integer) Implements IFenceHost.SortFolderByColumn
            If Not f.IsFolder Then Return
            Dim sort As Integer
            Select Case column
                Case 0 : sort = If(f.FolderSort = 0, 4, 0)
                Case 1 : sort = If(f.FolderSort = 5, 6, 5)
                Case 2 : sort = 3
                Case Else : Return
            End Select
            SetFolderOptions(f, f.FolderPath, sort, f.FolderFilter)
        End Sub

        ''' <summary>Vista Dettagli: data di modifica, dimensione e tipo di un elemento (null se non noti).</summary>
        Public Function FolderItemInfo(f As Fence, item As String) As FolderEntryInfo Implements IFenceHost.FolderItemInfo
            Dim v As FolderView = Nothing
            Dim info As FolderEntryInfo = Nothing
            If f.IsFolder AndAlso _folders.TryGetValue(f, v) AndAlso v.Infos.TryGetValue(item, info) Then Return info
            Return Nothing
        End Function

        ''' <summary>Ordina per nome dalla Z alla A: solo i contenitori Cartella.</summary>
        Public Sub SortFenceByNameDescending(f As Fence)
            If f.IsFolder Then SetFolderOptions(f, f.FolderPath, 4, f.FolderFilter)
        End Sub

        ''' <summary>Ordina per tipo (estensione): solo i contenitori Cartella.</summary>
        Public Sub SortFenceByType(f As Fence)
            If f.IsFolder Then SetFolderOptions(f, f.FolderPath, 3, f.FolderFilter)
        End Sub

        ''' <summary>Testo al posto delle icone quando il contenitore è vuoto.</summary>
        Public Function EmptyHint(fence As Fence) As String Implements IFenceHost.EmptyHint
            If fence.IsDesktop Then Return L.T("fence.dropHint")
            If fence.IsLinks Then Return L.T("fence.dropHintLinks")
            Dim v As FolderView = Nothing
            If Not _folders.TryGetValue(fence, v) OrElse Not v.Loaded Then Return L.T("folder.loading")
            If v.Unreachable Then Return L.F("folder.unreachable", fence.FolderPath)
            If Not String.IsNullOrWhiteSpace(fence.SearchText) Then Return L.F("search.none", fence.SearchText.Trim())
            Return L.T(If(String.IsNullOrWhiteSpace(fence.FolderFilter), "folder.empty", "folder.emptyFiltered"))
        End Function

        ''' <summary>
        ''' Aggiunta al titolo di una cartella: con una ricerca il numero di elementi trovati, "(12 trovati)";
        ''' con più elementi di quelli mostrati, "(500 di 1234)".
        ''' </summary>
        Public Function TitleSuffix(fence As Fence) As String Implements IFenceHost.TitleSuffix
            Dim v As FolderView = Nothing
            If Not fence.IsFolder OrElse Not _folders.TryGetValue(fence, v) OrElse Not v.Loaded Then Return ""
            If Not String.IsNullOrWhiteSpace(fence.SearchText) Then
                Return " " & If(v.Matches > fence.Items.Count, L.F("folder.partial", fence.Items.Count, v.Matches), L.F("search.found", v.Matches))
            End If
            If v.Total <= fence.Items.Count Then Return ""
            Return " " & L.F("folder.partial", fence.Items.Count, v.Total)
        End Function

        ''' <summary>All'avvio: cancella le copie dei collegamenti che non usa più nessuno (disposizione corrente e istantanee).</summary>
        Private Sub CleanupLinkCopies()
            Dim used As New List(Of String)()
            AddLinkItems(used, _state.Current)
            For Each snap In Storage.LoadAllSnapshots()
                AddLinkItems(used, snap.Layout)
            Next
            LinkItems.Cleanup(used)
        End Sub

        Private Shared Sub AddLinkItems(used As List(Of String), layout As LayoutData)
            For Each fd In layout.Fences
                If fd.Kind = FenceKind.Links Then used.AddRange(fd.Items)
            Next
        End Sub

        ' ---- Nomi mostrati ----

        Public Function DisplayName(item As String) As String Implements IFenceHost.DisplayName
            Dim name As String = Nothing
            If _customNames.TryGetValue(item, name) Then Return name
            Return OriginalName(item)
        End Function

        ''' <summary>
        ''' Nome senza "Rinomina": quello scelto per un programma (o il nome dell'eseguibile), quello dal percorso per gli
        ''' elementi dei collegamenti non (ancora) raggiungibili (senza accedere al file), altrimenti quello di Windows.
        ''' </summary>
        Public Function OriginalName(item As String) As String
            If LinkItems.IsProgram(item) Then
                Dim pl As ProgramLink = Nothing
                If Not _programs.TryGetValue(item, pl) Then Return L.T("links.missingEntry")
                Return If(String.IsNullOrWhiteSpace(pl.Name), LinkItems.FallbackName(Environment.ExpandEnvironmentVariables(pl.Path)), pl.Name)
            End If
            If Not IsVerified(item) AndAlso IsLinkItem(item) Then Return LinkItems.FallbackName(item)
            Return ShellItems.DisplayName(item)
        End Function

        Public Function HasCustomName(item As String) As Boolean Implements IFenceHost.HasCustomName
            Return _customNames.ContainsKey(item)
        End Function

        ''' <summary>
        ''' Imposta il nome mostrato nel contenitore (il file non viene rinominato).
        ''' Un nome vuoto o uguale a quello di Windows torna al nome originale.
        ''' </summary>
        Public Sub SetCustomName(fence As Fence, item As String, name As String)
            If fence.Frozen Then Return
            name = name?.Trim()
            Dim original = OriginalName(item)
            If String.IsNullOrEmpty(name) OrElse String.Equals(name, original) Then
                _customNames.Remove(item)
            Else
                _customNames(item) = name
            End If
            RenderFencesWith({item})
            SaveNow()
        End Sub

        Public Sub ResetCustomNames(fence As Fence, items As IReadOnlyList(Of String)) Implements IFenceHost.ResetCustomNames
            If fence.Frozen Then Return
            Dim changed As Boolean = False
            For Each id In items
                changed = changed Or _customNames.Remove(id)
            Next
            If Not changed Then Return
            RenderFencesWith(items)
            SaveNow()
        End Sub

        ' ---- Icone personalizzate ----

        Public Function CustomIcon(item As String, sizePx As Integer) As Bitmap Implements IFenceHost.CustomIcon
            Dim name As String = Nothing
            Return If(_customIcons.TryGetValue(item, name), IconPicker.Get(name, sizePx), Nothing)
        End Function

        Public Function HasCustomIcon(item As String) As Boolean Implements IFenceHost.HasCustomIcon
            Return _customIcons.ContainsKey(item)
        End Function

        Public Sub RequestCustomIcon(fence As Fence, items As IReadOnlyList(Of String), action As CustomIconAction) Implements IFenceHost.RequestCustomIcon
            If fence.Frozen OrElse items.Count = 0 Then Return
            Dim list = items.ToList()
            _ui.Post(Sub(state) RaiseEvent CustomIconRequested(fence, list, action), Nothing)
        End Sub

        ''' <summary>Applica la stessa immagine a tutti gli elementi indicati (solo nei contenitori: i file non cambiano).</summary>
        Public Sub SetCustomIcon(fence As Fence, items As IReadOnlyList(Of String), image As Bitmap)
            If fence.Frozen Then Return
            Dim name = IconPicker.Store(image)
            If name Is Nothing Then
                RaiseEvent Notice(L.T("icon.saveFailed"))
                Return
            End If
            For Each id In items
                _customIcons(id) = name
            Next
            RenderFencesWith(items)
            SaveNow()
        End Sub

        ''' <summary>Torna all'icona di Windows. L'immagine resta in archivio finché la usa qualche istantanea.</summary>
        Public Sub ResetCustomIcon(fence As Fence, items As IReadOnlyList(Of String))
            If fence.Frozen Then Return
            Dim changed As Boolean = False
            For Each id In items
                changed = changed Or _customIcons.Remove(id)
            Next
            If Not changed Then Return
            RenderFencesWith(items)
            SaveNow()
        End Sub

        Private Sub RenderFencesWith(items As IReadOnlyList(Of String))
            For Each f In _fences
                If f.Items.Any(Function(x) items.Contains(x, StringComparer.OrdinalIgnoreCase)) Then f.Window?.Render()
            Next
        End Sub

        ''' <summary>All'avvio: cancella le immagini della cartella Icone che non usa più nessuno.</summary>
        Private Sub CleanupCustomIcons()
            Dim used As New List(Of String)(_state.Current.CustomIcons.Values)
            For Each snap In Storage.LoadAllSnapshots()
                used.AddRange(snap.Layout.CustomIcons.Values)
            Next
            IconPicker.Cleanup(used)
        End Sub

        Public Sub ShowFenceMenu(fence As Fence, screen As Point) Implements IFenceHost.ShowFenceMenu
            _ui.Post(Sub(state) RaiseEvent FenceMenuRequested(fence, screen), Nothing)
        End Sub

        Public Sub RenameFence(fence As Fence) Implements IFenceHost.RenameFence
            _ui.Post(Sub(state) RaiseEvent FenceRenameRequested(fence), Nothing)
        End Sub

        Public Sub MoveSizeStarted(fence As Fence) Implements IFenceHost.MoveSizeStarted
            _interacting = True
        End Sub

        Public Sub MoveSizeEnded(fence As Fence, bounds As Rectangle) Implements IFenceHost.MoveSizeEnded
            fence.CommitBounds(bounds)
            fence.Window?.SyncBounds()
            _interacting = False
            ScheduleSave()
            Poll() ' sposta subito le icone rimaste coperte
        End Sub

        ' =====================================================================
        ' Operazioni richieste dal menu
        ' =====================================================================

        ''' <summary>Ultimo clic destro degli ultimi due minuti (se il rilevamento del mouse è attivo), o null.</summary>
        Public ReadOnly Property RecentRightClick As Point?
            Get
                Dim rc = _hook.LastRightClick
                If rc.HasValue AndAlso Environment.TickCount64 - rc.Value.Tick < 120_000 Then Return rc.Value.Point
                Return Nothing
            End Get
        End Property

        ''' <param name="at">Punto dello schermo (angolo in alto a sinistra) o null per il centro del monitor principale.</param>
        ''' <param name="kind">Tipo del nuovo contenitore (icone del desktop o collegamenti).</param>
        ''' <param name="folderPath">Contenitori Cartella: cartella da mostrare.</param>
        ''' <param name="size">Dimensione (pixel dello schermo), per un contenitore disegnato col mouse; null = quella predefinita.</param>
        Public Function CreateFence(Optional at As Point? = Nothing, Optional kind As FenceKind = FenceKind.Desktop, Optional folderPath As String = Nothing,
                                    Optional size As Size? = Nothing) As Fence
            If Not IsConnected Then Return Nothing
            Dim scr = If(at.HasValue, Screen.FromPoint(at.Value), If(Screen.PrimaryScreen, Screen.AllScreens(0)))
            Dim wa = scr.WorkingArea
            Dim dpi As Integer = If(at.HasValue, DpiAt(at.Value.X, at.Value.Y), DpiAt(wa.Left + wa.Width \ 2, wa.Top + wa.Height \ 2))
            Dim w As Integer = If(size.HasValue, size.Value.Width, 340 * dpi \ 96), h As Integer = If(size.HasValue, size.Value.Height, 240 * dpi \ 96)
            Dim offset As Integer = (_fences.Count Mod 8) * 32
            Dim abs = MonitorHelper.ClampTo(If(at.HasValue,
                New Rectangle(at.Value.X, at.Value.Y, w, h),
                New Rectangle(wa.X + (wa.Width - w) \ 2 + offset, wa.Y + (wa.Height - h) \ 2 + offset, w, h)), wa)
            Dim relative = MonitorHelper.ToRelative(abs)
            Dim rel = relative.Relative
            Dim f As New Fence(New FenceData With {
                .Kind = kind,
                .FolderPath = If(folderPath, ""),
                .FolderMaxItems = FolderItems.ClampMaxItems(Settings.DefaultFolderMaxItems),
                .Title = If(kind = FenceKind.Folder, FolderTitle(folderPath),
                            L.F(If(kind = FenceKind.Links, "fence.defaultLinksTitle", "fence.defaultTitle"), _fences.Count + 1)),
                .Monitor = relative.Monitor,
                .Bounds = New RectData With {.X = rel.X, .Y = rel.Y, .Width = rel.Width, .Height = rel.Height},
                .ColorArgb = Settings.DefaultColorArgb,
                .Opacity = Settings.DefaultOpacity,
                .TitleColorArgb = Settings.DefaultTitleColorArgb,
                .LabelColorArgb = Settings.DefaultLabelColorArgb,
                .FitWidth = Settings.DefaultFitWidth,
                .FitHeight = Settings.DefaultFitHeight,
                .LabelFontSize = Settings.DefaultLabelFontSize,
                .TitleFontFamily = Settings.DefaultTitleFontFamily,
                .TitleFontSize = Settings.DefaultTitleFontSize,
                .TitleFontStyle = Settings.DefaultTitleFontStyle,
                .LabelFontFamily = Settings.DefaultLabelFontFamily,
                .LabelFontStyle = Settings.DefaultLabelFontStyle
            }, Color.FromArgb(Settings.DefaultColorArgb))
            _fences.Add(f)
            CreateWindow(f)
            SaveNow()
            Poll()
            RefreshFolder(f)
            RaiseEvent StateChanged()
            Return f
        End Function

        ''' <summary>Titolo predefinito di un contenitore Cartella: il nome della cartella (o il percorso, per la radice di un disco).</summary>
        Private Shared Function FolderTitle(folderPath As String) As String
            Dim p = If(folderPath, "").TrimEnd("\"c)
            Dim name = IO.Path.GetFileName(p)
            Return If(String.IsNullOrEmpty(name), If(folderPath, ""), name)
        End Function

        ''' <summary>Elimina il contenitore: i suoi file tornano visibili sul desktop, nell'area che occupava.</summary>
        Public Sub DeleteFence(f As Fence)
            If Not f.IsDesktop Then
                ' collegamenti: spariscono solo i riferimenti (le copie inutilizzate vengono cancellate al prossimo avvio);
                ' cartella: si smette di osservarla
                StopFolder(f)
                f.Items.Clear()
                f.Dispose()
                _fences.Remove(f)
                CheckLinks()
                SaveNow()
                RaiseEvent StateChanged()
                Return
            End If
            Dim items = f.Items.ToList()
            For Each id In items
                Unhide(id)
            Next
            f.Items.Clear()
            f.Dispose()
            _fences.Remove(f)
            PlaceInArea(items, f.Bounds)
            SaveNow()
            RaiseEvent StateChanged()
        End Sub

        ''' <summary>Lingua cambiata: ridisegna i contenitori (es. il suggerimento "Trascina qui le icone").</summary>
        Public Sub RefreshTexts()
            For Each f In _fences
                f.Window?.Render()
            Next
        End Sub

        Public Sub UpdateFenceAppearance(f As Fence)
            f.Window?.Render()
            ScheduleSave()
        End Sub

        Public Sub SortFenceByName(f As Fence)
            If f.IsFolder Then
                SetFolderOptions(f, f.FolderPath, 0, f.FolderFilter)
                Return
            End If
            If f.Frozen Then Return
            f.Items.Sort(Function(a, b) String.Compare(DisplayName(a), DisplayName(b), StringComparison.CurrentCultureIgnoreCase))
            f.Window?.ItemsChanged()
            ScheduleSave()
        End Sub

        ''' <summary>Ordina le icone per data di creazione del file (a parità di data, per nome).</summary>
        Public Sub SortFenceByCreation(f As Fence, newestFirst As Boolean)
            If f.IsFolder Then
                SetFolderOptions(f, f.FolderPath, If(newestFirst, 1, 2), f.FolderFilter)
                Return
            End If
            If f.Frozen Then Return
            Dim dates As New Dictionary(Of String, DateTime)(StringComparer.OrdinalIgnoreCase)
            For Each id In f.Items
                dates(id) = If(f.IsDesktop OrElse IsVerified(id), CreationTime(If(f.IsDesktop, id, Target(id))), DateTime.MinValue)
            Next
            f.Items.Sort(Function(a, b)
                             Dim c As Integer = DateTime.Compare(dates(a), dates(b))
                             If newestFirst Then c = -c
                             Return If(c <> 0, c, String.Compare(DisplayName(a), DisplayName(b), StringComparison.CurrentCultureIgnoreCase))
                         End Function)
            f.Window?.ItemsChanged()
            ScheduleSave()
        End Sub

        Private Shared Function CreationTime(path As String) As DateTime
            Try
                ' se la data di creazione è palesemente errata si usa quella di ultima modifica
                If Directory.Exists(path) Then Return FolderItems.EffectiveCreation(Directory.GetCreationTime(path), Directory.GetLastWriteTime(path))
                Return FolderItems.EffectiveCreation(File.GetCreationTime(path), File.GetLastWriteTime(path))
            Catch
                Return DateTime.MinValue
            End Try
        End Function

        ''' <summary>Opzioni che cambiano le misure del contenitore: larghezza e altezza adattate, caratteri di titolo e nomi.</summary>
        Public Sub SetFenceLayout(f As Fence, fitWidth As Boolean, fitHeight As Boolean, titleFont As FontSpec, labelFont As FontSpec)
            Dim t As New FontSpec(titleFont.Family, Fence.ClampTitleFontSize(titleFont.Size), titleFont.Style)
            Dim l As New FontSpec(labelFont.Family, Fence.ClampFontSize(labelFont.Size), labelFont.Style)
            If f.FitWidth = fitWidth AndAlso f.FitHeight = fitHeight AndAlso f.TitleFont.Equals(t) AndAlso f.LabelFont.Equals(l) Then Return
            f.FitWidth = fitWidth
            f.FitHeight = fitHeight
            f.TitleFont = t
            f.LabelFont = l
            f.Reconstrain()
            f.Window?.SyncBounds()
            f.Window?.Render()
            ScheduleSave()
            Poll() ' sposta le icone rimaste coperte
        End Sub

        ''' <summary>Altezza adattata: ridimensiona il contenitore al suo contenuto (rimandato: arriva durante il disegno).</summary>
        Public Sub RequestRefit(f As Fence) Implements IFenceHost.RequestRefit
            _ui.Post(Sub(state)
                         If Not _fences.Contains(f) Then Return
                         f.Reconstrain()
                         f.Window?.SyncBounds()
                         f.Window?.RefitDone()
                         f.Window?.Render()
                         ScheduleSave()
                     End Sub, Nothing)
        End Sub

        Public Sub SetLocked(locked As Boolean)
            Settings.Locked = locked
            For Each f In _fences
                f.Window?.Render()
            Next
            ScheduleSave()
        End Sub

        ''' <summary>
        ''' Cambia la griglia dei contenitori (passo a 96 DPI, 0 = disattivata; dimensioni a multipli o no)
        ''' e riallinea subito tutti i contenitori.
        ''' </summary>
        Public Sub SetGrid(size As Integer, snapSize As Boolean)
            size = Math.Clamp(size, 0, 200)
            If size = Settings.GridSize AndAlso snapSize = Settings.GridSnapSize Then Return
            Settings.GridSize = size
            Settings.GridSnapSize = snapSize
            Fence.GridSize = size
            Fence.GridSnapSize = snapSize
            Log.Info($"Griglia dei contenitori: {If(size = 0, "disattivata", size & " px")}{If(snapSize AndAlso size > 0, ", dimensioni a multipli", "")}")
            For Each f In _fences
                f.ReanchorToMonitor()
                f.Window?.SyncBounds()
            Next
            ScheduleSave()
            Poll() ' sposta le icone rimaste coperte
        End Sub

        Public Sub SetDoubleClickToHide(enabled As Boolean)
            Settings.DoubleClickToHide = enabled
            _hook.DoubleClickEnabled = enabled
            ScheduleSave()
        End Sub

        ''' <summary>Crea un contenitore disegnando un rettangolo col tasto destro sul desktop (attiva o no).</summary>
        Public Sub SetDrawToCreateFence(enabled As Boolean)
            Settings.DrawToCreateFence = enabled
            _hook.DrawEnabled = enabled
            ScheduleSave()
        End Sub

        ''' <summary>Il tasto destro premuto qui può iniziare il rettangolo di un nuovo contenitore: punto vuoto del desktop, programma pronto.</summary>
        Private Function CanStartDraw(p As Point) As Boolean
            Return _ready AndAlso Not _interacting AndAlso _drag Is Nothing AndAlso _shell.IsConnected AndAlso IsEmptyDesktopPoint(p)
        End Function

        Public Sub ToggleHidden()
            SetHidden(Not _hidden)
        End Sub

        ''' <summary>Nasconde/mostra icone e contenitori con la funzione di Windows "Mostra icone del desktop".</summary>
        Private Sub SetHidden(hidden As Boolean)
            _hidden = hidden
            Dim lv = _shell.ListViewHwnd
            If lv <> IntPtr.Zero AndAlso _shell.DefViewHwnd <> IntPtr.Zero AndAlso IsWindowVisible(lv) = hidden Then
                Dim result As IntPtr
                SendMessageTimeout(_shell.DefViewHwnd, &H111UI, New IntPtr(&H7402), IntPtr.Zero,
                    SMTO_NORMAL Or SMTO_ABORTIFHUNG, 2000UI, result) ' WM_COMMAND
            End If
            For Each f In _fences
                f.Window?.SetVisible(Not hidden OrElse f.AlwaysVisible)
            Next
            If hidden AndAlso _fences.Any(Function(f) f.AlwaysVisible) AndAlso _shell.DefViewHwnd <> IntPtr.Zero AndAlso Not IsWindowVisible(_shell.DefViewHwnd) Then
                Log.Info("Attenzione: con le icone nascoste anche SHELLDLL_DefView risulta nascosta; i contenitori sempre visibili potrebbero non vedersi")
            End If
            RaiseEvent StateChanged()
        End Sub

        ''' <summary>
        ''' Congela/scongela il contenuto. Congelando si bloccano anche posizione e dimensione (ricordando
        ''' com'erano); scongelando tornano com'erano prima, se nel frattempo non sono stati cambiati a mano.
        ''' </summary>
        Public Sub SetFrozen(f As Fence, value As Boolean)
            If f.Frozen = value Then Return
            f.Frozen = value
            If value Then
                f.LockPositionBeforeFreeze = f.LockPosition
                f.LockSizeBeforeFreeze = f.LockSize
                f.LockPosition = True
                f.LockSize = True
            Else
                If f.LockPositionBeforeFreeze.HasValue Then f.LockPosition = f.LockPositionBeforeFreeze.Value
                If f.LockSizeBeforeFreeze.HasValue Then f.LockSize = f.LockSizeBeforeFreeze.Value
                f.LockPositionBeforeFreeze = Nothing
                f.LockSizeBeforeFreeze = Nothing
            End If
            f.Window?.Render()
            ScheduleSave()
        End Sub

        ''' <summary>Blocca/sblocca la posizione del contenitore. Una scelta manuale non viene annullata dallo scongelamento.</summary>
        Public Sub SetLockPosition(f As Fence, value As Boolean)
            f.LockPosition = value
            f.LockPositionBeforeFreeze = Nothing
            ScheduleSave()
        End Sub

        ''' <summary>Blocca/sblocca la dimensione del contenitore. Una scelta manuale non viene annullata dallo scongelamento.</summary>
        Public Sub SetLockSize(f As Fence, value As Boolean)
            f.LockSize = value
            f.LockSizeBeforeFreeze = Nothing
            ScheduleSave()
        End Sub

        ''' <summary>Imposta se il contenitore resta visibile con "Nascondi icone e contenitori".</summary>
        Public Sub SetAlwaysVisible(f As Fence, value As Boolean)
            f.AlwaysVisible = value
            f.Window?.SetVisible(Not _hidden OrElse value)
            f.Window?.Render()
            ScheduleSave()
        End Sub

        Private Sub OnDoubleClick(p As Point)
            If Not Settings.DoubleClickToHide OrElse Not IsConnected Then Return
            Dim hwnd = WindowFromPoint(New WinPoint(p.X, p.Y))
            If hwnd = IntPtr.Zero Then Return
            If _hidden Then
                Select Case GetClassName(hwnd)
                    Case "SHELLDLL_DefView", "WorkerW", "Progman", "SysListView32"
                        SetHidden(False)
                End Select
                Return
            End If
            If hwnd <> _shell.ListViewHwnd Then Return ' non sul desktop (per esempio su un contenitore)
            For Each pos In _visible.Values
                If New Rectangle(pos, _spacing).Contains(p) Then Return ' su un'icona: la apre Windows
            Next
            SetHidden(True)
        End Sub

        ' =====================================================================
        ' Istantanee e salvataggio
        ' =====================================================================

        Public Function CaptureLayout() As LayoutData
            Dim layout As New LayoutData()
            For Each f In _fences
                layout.Fences.Add(f.ToData())
            Next
            For Each kv In _looseRel
                layout.Icons(kv.Key) = New IconPosition With {.Monitor = kv.Value.Monitor, .X = kv.Value.X, .Y = kv.Value.Y}
            Next
            For Each kv In _customIcons
                layout.CustomIcons(kv.Key) = kv.Value
            Next
            For Each kv In _customNames
                layout.CustomNames(kv.Key) = kv.Value
            Next
            ' solo i programmi ancora presenti in qualche contenitore
            For Each f In _fences.Where(Function(x) x.IsLinks)
                For Each id In f.Items
                    Dim pl As ProgramLink = Nothing
                    If LinkItems.IsProgram(id) AndAlso _programs.TryGetValue(id, pl) Then layout.Programs(id) = pl.Clone()
                Next
            Next
            Return layout
        End Function

        Public Function CreateSnapshot(name As String) As Snapshot
            Return New Snapshot With {
                .Name = name,
                .Created = DateTime.Now,
                .Monitors = MonitorHelper.Describe(),
                .Layout = CaptureLayout()
            }
        End Function

        Public Function RestoreSnapshot(s As Snapshot) As Boolean
            Log.Info($"Ripristino istantanea ""{s.Name}""")
            _interacting = False
            Dim ok As Boolean = FullRebuild(s.Layout, restoreLoose:=True)
            If Not ok Then RequestRecovery(Function() FullRebuild(s.Layout, restoreLoose:=True), delayed:=True)
            RaiseEvent StateChanged()
            Return ok
        End Function

        ''' <summary>
        ''' Se la disposizione è cambiata rispetto all'ultimo salvataggio, fa ripartire l'attesa
        ''' del salvataggio automatico: scatterà solo quando le modifiche si fermano.
        ''' </summary>
        Private Sub NoteLayoutChange(layout As LayoutData)
            Dim fp = Storage.Fingerprint(layout)
            If _lastSavedFingerprint Is Nothing Then ' primo salvataggio dopo l'avvio
                _lastSavedFingerprint = fp
                Return
            End If
            If String.Equals(fp, _lastSavedFingerprint) Then Return
            _lastSavedFingerprint = fp
            If Not _ready Then Return
            _autoSnapshotTimer.Stop()
            _autoSnapshotTimer.Interval = Math.Clamp(Settings.AutoSnapshotDelaySeconds, 5, 3600) * 1000
            _autoSnapshotTimer.Start()
        End Sub

        ''' <summary>Crea il salvataggio automatico, se la disposizione è diversa dall'ultimo.</summary>
        Private Sub CreateAutoSnapshot()
            If SavingDisabled Then Return
            Try
                If Not _ready AndAlso _fences.Count = 0 Then Return
                Dim layout = CaptureLayout()
                Dim fp = Storage.Fingerprint(layout)
                If String.Equals(fp, _lastAutoFingerprint) Then Return
                Dim now = DateTime.Now
                Dim s As New Snapshot With {
                    .Name = L.F("snapshot.autoName", now),
                    .Created = now,
                    .Monitors = MonitorHelper.Describe(),
                    .Layout = layout
                }
                Using image = DesktopCapture.Capture()
                    Storage.SaveAutoSnapshot(s, Settings.AutoSnapshotKeep, image)
                End Using
                _lastAutoFingerprint = fp
                Log.Info($"Salvataggio automatico creato: {s.FilePath}")
            Catch ex As Exception
                Log.Error("Salvataggio automatico", ex)
            End Try
        End Sub

        ''' <summary>Impostazioni dei salvataggi automatici cambiate: applica il nuovo limite.</summary>
        Public Sub ApplyAutoSnapshotSettings()
            Settings.AutoSnapshotDelaySeconds = Math.Clamp(Settings.AutoSnapshotDelaySeconds, 5, 3600)
            Settings.AutoSnapshotKeep = Math.Clamp(Settings.AutoSnapshotKeep, 1, 200)
            Try
                Storage.PruneAutoSnapshots(Settings.AutoSnapshotKeep)
            Catch ex As Exception
                Log.Error("Pulizia dei salvataggi automatici", ex)
            End Try
        End Sub

        Public Sub ScheduleSave()
            _saveTimer.Stop()
            _saveTimer.Start()
        End Sub

        ''' <summary>
        ''' Niente più salvataggi (stato e salvataggi automatici): usato prima di un riavvio che deve
        ''' leggere dati diversi da quelli in memoria (cartella dati con dati già presenti).
        ''' </summary>
        Public Property SavingDisabled As Boolean

        Public Sub SaveNow()
            If SavingDisabled Then Return
            Try
                If _ready OrElse _fences.Count > 0 Then
                    _state.Current = CaptureLayout()
                    NoteLayoutChange(_state.Current)
                End If
                _state.HiddenByApp = _hiddenByApp.ToList()
                Storage.SaveState(_state)
            Catch ex As Exception
                Log.Error("Salvataggio non riuscito", ex)
            End Try
        End Sub

        ' =====================================================================
        ' Chiusura
        ' =====================================================================

        ''' <summary>
        ''' Rende di nuovo visibili tutti i file nascosti dal programma e li dispone nell'area di ogni contenitore,
        ''' così il desktop resta ordinato anche a programma chiuso. L'appartenenza ai contenitori resta salvata.
        ''' </summary>
        Private Sub RevealAllForExit(Optional waitForPlacement As Boolean = True)
            For Each f In _fences.Where(Function(x) x.IsDesktop)
                Dim items = f.Items.Where(Function(id) _hiddenByApp.Contains(id) AndAlso ShellItems.Exists(id)).ToList()
                For Each id In items
                    Unhide(id)
                Next
                PlaceInArea(items, f.Bounds)
            Next
            For Each id In _hiddenByApp.ToList()
                Unhide(id) ' eventuali residui
            Next

            If Not _shell.IsConnected OrElse Not waitForPlacement Then
                _pending.Clear()
                Return
            End If
            ' attesa che Esplora risorse mostri le icone, poi le sposta (al massimo qualche secondo)
            Dim untilTime = Environment.TickCount64 + 5000
            While _pending.Count > 0 AndAlso Environment.TickCount64 < untilTime
                Thread.Sleep(250)
                Try
                    Dim targets As New List(Of (Id As String, Screen As Point))()
                    For Each it In _shell.GetItems()
                        Dim p As (Target As Point, Until As Long) = Nothing
                        If _pending.TryGetValue(it.Id, p) Then targets.Add((it.Id, p.Target))
                    Next
                    SafeSetPositions(targets)
                    For Each t In targets
                        _pending.Remove(t.Id)
                    Next
                Catch ex As Exception
                    Log.Error("Riposizionamento in chiusura", ex)
                    Exit While
                End Try
            End While
            _pending.Clear()
        End Sub

        Private Shared Function ToIconPosition(abs As Point) As IconPosition
            Dim relative = MonitorHelper.ToRelative(abs)
            Return New IconPosition With {.Monitor = relative.Monitor, .X = relative.Relative.X, .Y = relative.Relative.Y}
        End Function

        Private Shared Function ScreenSignature() As String
            Return $"{GetSystemMetrics(76)},{GetSystemMetrics(77)},{GetSystemMetrics(78)},{GetSystemMetrics(79)},{GetSystemMetrics(80)}"
        End Function

        ''' <summary>
        ''' Chiusura rapida per lo spegnimento o la disconnessione di Windows: rende visibili i file
        ''' e ripristina "Elementi nascosti" senza attendere il riposizionamento delle icone.
        ''' </summary>
        Public Sub ShutdownForSessionEnd()
            If _shutDown Then Return
            _shutDown = True
            _pollTimer.Stop()
            _placeTimer.Stop()
            _recoverTimer.Stop()
            _saveTimer.Stop()
            _ready = False
            Try
                RevealAllForExit(waitForPlacement:=False)
                RestoreShowHiddenOnExit()
            Catch ex As Exception
                Log.Error("Chiusura per fine sessione", ex)
            End Try
            SaveNow()
            Log.Info("Chiusura per fine sessione di Windows")
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            If _shutDown Then Return
            _shutDown = True
            If _autoSnapshotTimer.Enabled Then
                _autoSnapshotTimer.Stop()
                CreateAutoSnapshot()
            End If
            _autoSnapshotTimer.Dispose()
            _newFilesTimer.Stop()
            _linkTimer.Stop()
            _catalogTimer.Stop()
            _folderTimer.Stop()
            StopAllFolders()
            _pollTimer.Stop()
            _placeTimer.Stop()
            _recoverTimer.Stop()
            _saveTimer.Stop()
            _hook.Dispose()
            For Each w In _watchers
                w.Dispose()
            Next
            _watchers.Clear()
            _ready = False
            Try
                If _hidden AndAlso _shell.IsConnected Then SetHidden(False) ' non lasciare il desktop senza icone
                RevealAllForExit()
                RestoreShowHiddenOnExit()
            Catch ex As Exception
                Log.Error("Chiusura", ex)
            End Try
            SaveNow()
            For Each f In _fences
                f.Dispose()
            Next
            _fences.Clear()
            _shell.Dispose()
            _pollTimer.Dispose()
            _placeTimer.Dispose()
            _saveTimer.Dispose()
            _recoverTimer.Dispose()
            _linkTimer.Dispose()
            _catalogTimer.Dispose()
            _folderTimer.Dispose()
        End Sub

    End Class

End Namespace
