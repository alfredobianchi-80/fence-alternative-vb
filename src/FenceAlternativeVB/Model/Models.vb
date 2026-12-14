Imports System
Imports System.Collections.Generic

' Dati salvati su disco in JSON. Tutte le posizioni sono relative all'angolo del monitor indicato.

Namespace Model

    Public NotInheritable Class AppSettings
        ''' <summary>Lingua dell'interfaccia: "" = quella di Windows (se disponibile), altrimenti un codice come "it" o "en".</summary>
        Public Property Language As String = ""

        ''' <summary>Doppio clic su un punto vuoto del desktop: nasconde/mostra icone e contenitori.</summary>
        Public Property DoubleClickToHide As Boolean = True

        ''' <summary>Tasto destro premuto e trascinato su un punto vuoto del desktop: disegna un nuovo contenitore.</summary>
        Public Property DrawToCreateFence As Boolean = True

        ''' <summary>All'avvio rimette anche le icone fuori dai contenitori dove erano.</summary>
        Public Property RestoreLooseIconsAtStartup As Boolean = True

        ''' <summary>Contenitori bloccati: non si possono spostare né ridimensionare.</summary>
        Public Property Locked As Boolean

        Public Property DefaultColorArgb As Integer = &HFF2B3A55

        ''' <summary>Colori predefiniti del testo del titolo e dei nomi delle icone per i nuovi contenitori.</summary>
        Public Property DefaultTitleColorArgb As Integer = &HFFFFFFFF
        Public Property DefaultLabelColorArgb As Integer = &HFFFFFFFF
        Public Property DefaultOpacity As Double = 0.35

        ''' <summary>
        ''' Griglia su cui si allinea l'angolo in alto a sinistra dei contenitori, in pixel a 96 DPI
        ''' (scalata con il DPI del monitor; 0 = disattivata, massimo 200). I punti partono dall'angolo del monitor.
        ''' </summary>
        Public Property GridSize As Integer = 20

        ''' <summary>Anche larghezza e altezza dei contenitori a multipli della griglia.</summary>
        Public Property GridSnapSize As Boolean

        ''' <summary>Larghezza adattata alle icone per i nuovi contenitori.</summary>
        Public Property DefaultFitWidth As Boolean

        ''' <summary>Altezza adattata alle icone per i nuovi contenitori.</summary>
        Public Property DefaultFitHeight As Boolean

        ''' <summary>Dimensione del testo dei nomi delle icone per i nuovi contenitori, in punti (7–16).</summary>
        Public Property DefaultLabelFontSize As Double = 9.0

        ''' <summary>Carattere predefinito dei nuovi contenitori: titolo (tipo, dimensione in punti, stile) e nomi (tipo e stile; la dimensione è DefaultLabelFontSize).</summary>
        Public Property DefaultTitleFontFamily As String = FontSpec.DefaultFamily
        Public Property DefaultTitleFontSize As Double = FontSpec.DefaultTitleSize
        Public Property DefaultTitleFontStyle As Integer = FontSpec.DefaultTitleStyle
        Public Property DefaultLabelFontFamily As String = FontSpec.DefaultFamily
        Public Property DefaultLabelFontStyle As Integer

        ''' <summary>Numero massimo di elementi mostrati per i nuovi contenitori Cartella (10–2000).</summary>
        Public Property DefaultFolderMaxItems As Integer = 500

        ''' <summary>
        ''' Elenco collegamenti di base: file da cui aggiornare l'elenco (http://, https://, \\server\…, percorso locale);
        ''' vuoto = nessuno.
        ''' </summary>
        Public Property CatalogSourcePath As String = ""

        ''' <summary>Aggiorna l'elenco di base all'avvio del programma.</summary>
        Public Property CatalogUpdateAtStartup As Boolean = True

        ''' <summary>Ore fra un aggiornamento automatico e l'altro (0 = solo all'avvio o a mano).</summary>
        Public Property CatalogUpdateHours As Integer = 24

        ''' <summary>Esito dell'ultimo aggiornamento dell'elenco di base (testo mostrato nelle Impostazioni).</summary>
        Public Property CatalogLastResult As String = ""

        ''' <summary>
        ''' Istantanea di base ("Ripristina istantanea di base"): nome del file nella cartella Istantanee
        ''' (solo istantanee con nome); vuoto = nessuna.
        ''' </summary>
        Public Property BaseSnapshotFile As String = ""

        ''' <summary>Secondi senza modifiche dopo i quali viene creato un salvataggio automatico (5–3600).</summary>
        Public Property AutoSnapshotDelaySeconds As Integer = 30

        ''' <summary>Numero di salvataggi automatici da conservare (1–200); i più vecchi vengono cancellati.</summary>
        Public Property AutoSnapshotKeep As Integer = 20

        ''' <summary>Messaggio sulle impostazioni del desktop già mostrato.</summary>
        Public Property FirstRunNoticeShown As Boolean

        ''' <summary>
        ''' All'avvio, se in Esplora file è attivo "Elementi nascosti":
        ''' 0 = chiedi, 1 = disattivalo senza chiedere, 2 = non modificarlo.
        ''' </summary>
        Public Property ShowHiddenAtStartup As Integer

        ''' <summary>Riattiva "Elementi nascosti" alla chiusura, se l'aveva disattivato il programma.</summary>
        Public Property RestoreShowHiddenOnExit As Boolean = True

        ''' <summary>Icona accanto all'orologio sempre visibile (riapplicata a ogni avvio).</summary>
        Public Property TrayIconAlwaysVisible As Boolean

        ''' <summary>Voce "Fence Alternative VB" nel menu del clic destro sul desktop.</summary>
        Public Property DesktopMenuEnabled As Boolean = True

        ''' <summary>Avviso sulla sincronizzazione del desktop con OneDrive già mostrato.</summary>
        Public Property OneDriveNoticeShown As Boolean

        ''' <summary>Finestra "Gestisci istantanee": dimensioni (pixel a 96 DPI; 0 = quelle predefinite).</summary>
        Public Property SnapshotsWindowWidth As Integer
        Public Property SnapshotsWindowHeight As Integer

        ''' <summary>Finestra "Gestisci istantanee": larghezza dell'elenco (pixel a 96 DPI; 0 = quella predefinita).</summary>
        Public Property SnapshotsListWidth As Integer

        ''' <summary>Finestra "Gestisci istantanee": filtro dell'elenco (0 = tutte, 1 = solo automatiche, 2 = solo manuali).</summary>
        Public Property SnapshotsFilter As Integer
    End Class

    Public NotInheritable Class RectData
        Public Property X As Integer
        Public Property Y As Integer
        Public Property Width As Integer
        Public Property Height As Integer
    End Class

    ''' <summary>Tipo di contenitore. Il valore è salvato come numero: i contenitori salvati prima della 0.5 valgono Desktop.</summary>
    Public Enum FenceKind
        ''' <summary>Icone del desktop: i file stanno sul desktop e vengono nascosti mentre sono nel contenitore.</summary>
        Desktop = 0
        ''' <summary>Collegamenti: riferimenti a file e cartelle di qualsiasi posizione; niente viene spostato o nascosto.</summary>
        Links = 1
        ''' <summary>Cartella: mostra il contenuto di una cartella (locale o di rete), in sola visualizzazione.</summary>
        Folder = 2
    End Enum

    Public NotInheritable Class FenceData
        Public Property Id As Guid = Guid.NewGuid()

        ''' <summary>Tipo di contenitore (fisso dalla creazione).</summary>
        Public Property Kind As FenceKind = FenceKind.Desktop

        ''' <summary>Contenitori Cartella: cartella mostrata (gli elementi non vengono salvati: si leggono dalla cartella).</summary>
        Public Property FolderPath As String = ""

        ''' <summary>Contenitori Cartella: ordinamento (0 = nome, 1 = creazione dal più recente, 2 = creazione dal meno recente, 3 = tipo,
        ''' 4 = nome decrescente, 5 = modifica dal più recente, 6 = modifica dal meno recente).</summary>
        Public Property FolderSort As Integer

        ''' <summary>Contenitori Cartella: filtro sui nomi (es. "*.pdf; *.docx"; vuoto = tutto).</summary>
        Public Property FolderFilter As String = ""

        ''' <summary>Contenitori Cartella: numero massimo di elementi mostrati (10–2000; 0 = 500, per quelli creati prima).</summary>
        Public Property FolderMaxItems As Integer

        ''' <summary>Solo contenitori Cartella: visualizzazione (0 = icone, 1 = dettagli).</summary>
        Public Property FolderView As Integer

        Public Property Title As String = "Nuovo contenitore"
        Public Property Monitor As String = ""
        Public Property Bounds As RectData = New RectData()
        Public Property ColorArgb As Integer
        Public Property Opacity As Double = 0.35

        ''' <summary>Colore del testo del titolo (0 = bianco, predefinito).</summary>
        Public Property TitleColorArgb As Integer

        ''' <summary>Colore dei nomi delle icone (0 = bianco, predefinito).</summary>
        Public Property LabelColorArgb As Integer

        ''' <summary>Resta visibile quando si usa "Nascondi icone e contenitori".</summary>
        Public Property AlwaysVisible As Boolean

        ''' <summary>
        ''' Contenuto congelato: non si possono aggiungere, togliere, riordinare, rinominare o eliminare
        ''' icone dal contenitore (posizione e dimensione restano modificabili).
        ''' </summary>
        Public Property Frozen As Boolean

        ''' <summary>Posizione bloccata: il contenitore non si può trascinare.</summary>
        Public Property LockPosition As Boolean

        ''' <summary>Dimensione bloccata: il contenitore non si può ridimensionare dai bordi.</summary>
        Public Property LockSize As Boolean

        ''' <summary>
        ''' Stato dei due blocchi prima del congelamento (null = da non ripristinare): allo scongelamento
        ''' tornano com'erano, salvo che l'utente li abbia cambiati a mano nel frattempo.
        ''' </summary>
        Public Property LockPositionBeforeFreeze As Boolean?
        Public Property LockSizeBeforeFreeze As Boolean?

        ''' <summary>Riceve i nuovi file che compaiono sul desktop (al massimo un contenitore).</summary>
        Public Property ReceivesNewFiles As Boolean

        ''' <summary>Larghezza adattata alle icone: sempre un numero intero di colonne, nessuno spazio a destra dell'ultima.</summary>
        Public Property FitWidth As Boolean

        ''' <summary>Altezza adattata alle righe di icone (nessuno spazio vuoto sotto l'ultima riga).</summary>
        Public Property FitHeight As Boolean

        ''' <summary>Dimensione del testo dei nomi delle icone, in punti (7–16; i contenitori salvati prima valgono 9).</summary>
        Public Property LabelFontSize As Double = 9.0

        ''' <summary>
        ''' Carattere del titolo (tipo, dimensione in punti 7–20, stile: 1 grassetto, 2 corsivo, 4 sottolineato, 8 barrato)
        ''' e dei nomi (tipo e stile). I valori iniziali sono l'aspetto delle versioni precedenti: Segoe UI 9,5 grassetto / normale.
        ''' </summary>
        Public Property TitleFontFamily As String = FontSpec.DefaultFamily
        Public Property TitleFontSize As Double = FontSpec.DefaultTitleSize
        Public Property TitleFontStyle As Integer = FontSpec.DefaultTitleStyle
        Public Property LabelFontFamily As String = FontSpec.DefaultFamily
        Public Property LabelFontStyle As Integer

        ''' <summary>
        ''' Elementi contenuti (percorso completo), nell'ordine in cui sono mostrati: file del desktop per i contenitori
        ''' Desktop, file e cartelle di qualsiasi posizione (o copie dei collegamenti nella cartella Collegamenti) per i Links.
        ''' </summary>
        Public Property Items As List(Of String) = New List(Of String)()
    End Class

    ''' <summary>
    ''' Programma di un contenitore di collegamenti: eseguibile con parametri, salvato nello stato e nelle istantanee
    ''' (non come file .lnk). Nell'elenco degli elementi del contenitore compare con un identificatore "programma:…".
    ''' </summary>
    Public NotInheritable Class ProgramLink
        ''' <summary>Percorso dell'eseguibile (anche con variabili d'ambiente, es. %ProgramFiles%).</summary>
        Public Property Path As String = ""
        Public Property Arguments As String = ""

        ''' <summary>Cartella di lavoro (vuota = quella dell'eseguibile).</summary>
        Public Property WorkingDirectory As String = ""

        ''' <summary>Finestra all'avvio: 0 = normale, 1 = ridotta a icona, 2 = ingrandita.</summary>
        Public Property WindowStyle As Integer

        ''' <summary>Nome mostrato nel contenitore (vuoto = nome dell'eseguibile).</summary>
        Public Property Name As String = ""

        ''' <summary>
        ''' Collegamento di Windows (.lnk) salvato intero, in base64, quando non punta a un percorso (app dello Store,
        ''' collegamenti di Windows Installer, Pannello di controllo): all'avvio viene ricreato per un momento in una
        ''' cartella temporanea e aperto. Vuoto per le voci normali (Path è il programma, il file o l'indirizzo Internet).
        ''' </summary>
        Public Property ShortcutData As String = ""

        ''' <summary>
        ''' Elemento dell'elenco collegamenti (elenco.json) da cui la voce è stata copiata, o vuoto.
        ''' Serve a "Aggiorna dall'elenco": la voce resta una copia indipendente finché non la si riallinea.
        ''' </summary>
        Public Property SourceId As String = ""

        Public Function Clone() As ProgramLink
            Return DirectCast(MemberwiseClone(), ProgramLink)
        End Function
    End Class

    ''' <summary>Elemento dell'elenco collegamenti (elenco.json), da cui si aggiungono voci ai contenitori di collegamenti.</summary>
    Public NotInheritable Class CatalogEntry
        Public Property Id As String = ""
        ''' <summary>Categoria (un livello, facoltativa).</summary>
        Public Property Category As String = ""
        Public Property Description As String = ""
        ''' <summary>Provenienza: vuota = elemento creato qui (in futuro: l'elenco remoto da cui arriva).</summary>
        Public Property Origin As String = ""
        ''' <summary>Dati del collegamento (Name è il nome mostrato).</summary>
        Public Property Link As ProgramLink = New ProgramLink()
        ''' <summary>Icona in PNG, in base64 (vuota = quella del programma o del file).</summary>
        Public Property IconPng As String = ""

        Public Function Clone() As CatalogEntry
            Dim c = DirectCast(MemberwiseClone(), CatalogEntry)
            c.Link = If(Link, New ProgramLink()).Clone()
            Return c
        End Function
    End Class

    ''' <summary>File elenco.json: l'elenco dei collegamenti predefiniti.</summary>
    Public NotInheritable Class CatalogFileData
        Public Property Version As Integer = 1
        Public Property Entries As List(Of CatalogEntry) = New List(Of CatalogEntry)()
    End Class

    ''' <summary>Carattere di un testo dei contenitori: tipo, dimensione in punti e stile (valori di System.Drawing.FontStyle).</summary>
    Public NotInheritable Class FontSpec
        Public Const DefaultFamily As String = "Segoe UI"
        Public Const DefaultTitleSize As Double = 9.5
        Public Const DefaultTitleStyle As Integer = 1 ' grassetto

        Public Property Family As String = DefaultFamily
        Public Property Size As Double = 9.0
        Public Property Style As Integer

        Public Sub New()
        End Sub

        Public Sub New(family As String, size As Double, style As Integer)
            Me.Family = If(String.IsNullOrWhiteSpace(family), DefaultFamily, family)
            Me.Size = size
            Me.Style = style And &HF
        End Sub

        Public Function Clone() As FontSpec
            Return New FontSpec(Family, Size, Style)
        End Function

        Public Overrides Function Equals(obj As Object) As Boolean
            Dim o = TryCast(obj, FontSpec)
            Return o IsNot Nothing AndAlso String.Equals(o.Family, Family, StringComparison.OrdinalIgnoreCase) AndAlso o.Size = Size AndAlso o.Style = Style
        End Function

        Public Overrides Function GetHashCode() As Integer
            Return StringComparer.OrdinalIgnoreCase.GetHashCode(Family) Xor Size.GetHashCode() Xor Style
        End Function
    End Class

    Public NotInheritable Class IconPosition
        Public Property Monitor As String = ""
        Public Property X As Integer
        Public Property Y As Integer
    End Class

    Public NotInheritable Class LayoutData
        Public Property Fences As List(Of FenceData) = New List(Of FenceData)()

        ''' <summary>Posizione di ogni icona (chiave: percorso completo).</summary>
        Public Property Icons As Dictionary(Of String, IconPosition) = New Dictionary(Of String, IconPosition)(StringComparer.OrdinalIgnoreCase)

        ''' <summary>
        ''' Icone personalizzate mostrate nei contenitori (chiave: percorso completo del file; valore: nome
        ''' del file immagine nella cartella Icone). Il file vero non viene modificato.
        ''' </summary>
        Public Property CustomIcons As Dictionary(Of String, String) = New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

        ''' <summary>
        ''' Nomi mostrati nei contenitori al posto del nome del file (chiave: percorso completo).
        ''' "Rinomina" cambia solo questo: il file vero mantiene il suo nome.
        ''' </summary>
        Public Property CustomNames As Dictionary(Of String, String) = New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

        ''' <summary>Programmi dei contenitori di collegamenti (chiave: identificatore "programma:…" usato negli elementi).</summary>
        Public Property Programs As Dictionary(Of String, ProgramLink) = New Dictionary(Of String, ProgramLink)(StringComparer.OrdinalIgnoreCase)
    End Class

    Public NotInheritable Class AppState
        Public Property Version As Integer = 1
        Public Property Settings As AppSettings = New AppSettings()
        Public Property Current As LayoutData = New LayoutData()

        ''' <summary>
        ''' File a cui il programma ha messo l'attributo "nascosto". Solo questi vengono resi di nuovo visibili:
        ''' i file che l'utente aveva nascosto per conto suo non vengono mai toccati.
        ''' </summary>
        Public Property HiddenByApp As List(Of String) = New List(Of String)()

        ''' <summary>
        ''' "Elementi nascosti" è stato disattivato dal programma: va riattivato alla chiusura (se richiesto),
        ''' anche dopo una chiusura improvvisa.
        ''' </summary>
        Public Property ShowHiddenDisabledByApp As Boolean
    End Class

    ''' <summary>File impostazioni.json: la configurazione del programma.</summary>
    Public NotInheritable Class SettingsFileData
        Public Property Version As Integer = 2
        Public Property Settings As AppSettings = New AppSettings()
    End Class

    ''' <summary>
    ''' File contenitori.json: contenitori, posizioni delle icone libere, nomi e icone personalizzati,
    ''' file nascosti dal programma. Le voci dei collegamenti stanno in collegamenti.json.
    ''' </summary>
    Public NotInheritable Class FencesFileData
        Public Property Version As Integer = 2
        Public Property Current As LayoutData = New LayoutData()
        Public Property HiddenByApp As List(Of String) = New List(Of String)()
        Public Property ShowHiddenDisabledByApp As Boolean
    End Class

    ''' <summary>File collegamenti.json: voci dei contenitori di collegamenti (chiave: identificatore "programma:…").</summary>
    Public NotInheritable Class LinksFileData
        Public Property Version As Integer = 2
        Public Property Links As Dictionary(Of String, ProgramLink) = New Dictionary(Of String, ProgramLink)(StringComparer.OrdinalIgnoreCase)
    End Class

    ''' <summary>Risposta alla domanda su "Elementi nascosti" all'avvio.</summary>
    ''' <remarks>In C# era un record; VB non ha i record, quindi è una classe immutabile.</remarks>
    Public NotInheritable Class ShowHiddenChoice
        Public Sub New(disable As Boolean, restoreOnExit As Boolean, remember As Boolean)
            Me.Disable = disable
            Me.RestoreOnExit = restoreOnExit
            Me.Remember = remember
        End Sub

        Public ReadOnly Property Disable As Boolean
        Public ReadOnly Property RestoreOnExit As Boolean
        Public ReadOnly Property Remember As Boolean
    End Class

    Public NotInheritable Class Snapshot
        Public Property Version As Integer = 1
        Public Property Name As String = ""
        Public Property Created As DateTime = DateTime.Now
        Public Property Monitors As String = ""
        Public Property Layout As LayoutData = New LayoutData()

        ''' <summary>Salvataggio automatico (sta nella cartella Istantanee\Automatiche; non salvato nel file).</summary>
        <System.Text.Json.Serialization.JsonIgnore>
        Public Property IsAutomatic As Boolean

        ''' <summary>File da cui è stata letta (non salvato).</summary>
        <System.Text.Json.Serialization.JsonIgnore>
        Public Property FilePath As String

        ''' <summary>Immagine del desktop salvata con l'istantanea: stesso nome del file, estensione .jpg (non salvato).</summary>
        <System.Text.Json.Serialization.JsonIgnore>
        Public ReadOnly Property ImagePath As String
            Get
                Return If(FilePath Is Nothing, Nothing, System.IO.Path.ChangeExtension(FilePath, ".jpg"))
            End Get
        End Property
    End Class

End Namespace
