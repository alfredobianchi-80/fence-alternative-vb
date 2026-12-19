# DECISIONI

Registro delle modifiche e delle decisioni del progetto **Fence Alternative VB** (versione VB.NET; la storia precedente viene dalla versione C#). È la fonte di verità del progetto.
Le voci nuove vanno in cima. Le voci più vecchie (dal 15/11 a "Contenuto congelato e icone personalizzate" del 16/11)
sono in [DECISIONI-archivio.md](DECISIONI-archivio.md); il riepilogo qui sotto riassume tutte le decisioni ancora in vigore.

---

## Riepilogo delle decisioni in vigore (aggiornato al 2026-12-14)

- **Tecnologia:** VB.NET con .NET 8 e WinForms, x64, PerMonitorV2 (convertito dalla versione C# il 16/11/2026; lo sviluppo continua solo in VB). `Option Strict On`, aritmetica intera senza controllo di overflow come in C#. Il programma vive nell'area di notifica; può girare una sola copia (mutex) e non parte se è aperta la versione C#.
- **Approccio B** (l'approccio A, icone vere spostate, è abbandonato): i contenitori disegnano da sé icone e nomi dei file; gli originali sono nascosti con l'attributo "nascosto" (solo quelli nascosti dal programma, elenco `HiddenByApp`). Alla chiusura tornano visibili nell'area del proprio contenitore, all'avvio vengono nascosti di nuovo; chiusura rapida allo spegnimento di Windows.
- **Finestre dei contenitori:** figlie di `SHELLDLL_DefView`, con trasparenza per pixel; restano visibili con "Nascondi" se hanno la puntina.
- **Icone libere:** all'avvio si disattivano "Disponi automaticamente" e "Allinea alla griglia" e non vengono riattivati alla chiusura (richiesta n. 5 annullata).
- **Desktop comune:** permesso "Scrittura attributi" concesso una volta con la conferma di amministratore; si può togliere (le icone tornano sul desktop).
- **"Elementi nascosti" di Esplora file:** controllo all'avvio con un'unica domanda (disattivare, riattivare alla chiusura, ricordare); se riattivato durante l'uso, solo una notifica.
- **Griglia dei contenitori:** l'angolo in alto a sinistra di ogni contenitore è sempre su un punto della griglia (impostazione `GridSize`, predefinita 20 pixel a 96 DPI e scalata con il DPI del monitor; 0 = disattivata; punti a partire dall'angolo del monitor). Si allinea mentre lo si trascina, alla creazione, all'avvio, nei ripristini e al cambio dei monitor. Opzione `GridSnapSize` (spenta): anche larghezza e altezza a multipli della griglia.
- **Versione:** 0.11.6 (dal 15/12/2026).
- **Tipi di contenitore** (`FenceKind`, scelto alla creazione e non modificabile): **Icone del desktop** (approccio B, come sopra) e **Collegamenti**: riferimenti a file e cartelle di qualsiasi posizione, senza nascondere, spostare o copiare nulla; i `.lnk`/`.url` trascinati dentro diventano voci di `collegamenti.json` (dal 13/12; i `.lnk` senza percorso salvati interi in base64; le vecchie copie nella cartella `Collegamenti` convertite, quelle inutilizzate cancellate all'avvio tenendo conto delle istantanee); come i programmi non si trascinano fuori. Canc e "Togli dal contenitore" tolgono solo il riferimento; dal menu di Windows spariscono Elimina, Rinomina e Taglia; il trascinamento fuori è solo copia o collegamento e l'elemento resta. Lo stesso elemento può stare in più contenitori di collegamenti. Gli elementi non raggiungibili restano (icona sbiadita), verificati ogni 30 s; i percorsi di rete in background. Niente "Ricevi i nuovi file" per i collegamenti. Con **Nuovo collegamento…** si aggiungono anche **programmi** (eseguibile, parametri, cartella di lavoro, finestra; salvati in `collegamenti.json`, identificatore `programma:<guid>` negli elementi) e **file** (riferimento al percorso), con nome e icona personalizzabili; il percorso può essere un indirizzo Internet; gli elementi senza voce restano come "(Collegamento mancante)"; i programmi si cambiano con **Modifica collegamento…**. **Elenco collegamenti** (`elenco.json`, dal 14/12): elementi predefiniti con categoria, descrizione e icona nel file, gestiti nella finestra "Elenco collegamenti"; "Nuovo collegamento da elenco…" ne aggiunge copie che ricordano l'origine (`SourceId`) e si riallineano con "Aggiorna dall'elenco" o dopo la modifica dell'elemento; "Aggiungi all'elenco" dal menu degli elementi; l'elenco non fa parte delle istantanee. **Elenco di base** (dal 14/12, 0.10.0): file `http(s)://`, di rete o locale indicato nelle Impostazioni (stesso formato di `elenco.json`, preparato con "Esporta…"), letto all'avvio, a intervalli o con "Aggiorna ora"; i suoi elementi (con `Origin`) sono in sola lettura e aggiunti/sostituiti/tolti a ogni aggiornamento; gli elementi personali non vengono toccati; le copie nei contenitori non cambiano da sole. Terzo tipo **Cartella**: mostra il contenuto di una cartella locale o di rete in **sola visualizzazione** (si apre e si copia; niente eliminazione, rinomina dei file, trascinamento dentro, incolla); lettura in background con `FileSystemWatcher` e nuova lettura ogni 30 s; file nascosti e di sistema esclusi, filtro facoltativo, cartelle prima dei file, ordinamento per nome (anche decrescente), data di creazione (quella di modifica se la creazione è prima del 1980 o nel futuro), data di modifica o tipo; vista Icone o Dettagli (dalla 0.11: nome, data di modifica, tipo, dimensione, intestazioni cliccabili); ricerca con la lente nel titolo (finestra "Cerca", filtro mentre si scrive, non salvata); massimo di elementi mostrati per contenitore (10–2000, predefinito nelle Impostazioni: 500); il desktop non è ammesso; elementi non salvati (solo cartella, ordinamento, filtro). Nel codice i punti legati al desktop controllano `Fence.IsDesktop` (scelto al posto di una gerarchia di classi).
- **Opzioni per contenitore** (finestra "Configura contenitore…"): titolo; colori di sfondo, titolo e nomi; opacità; carattere del titolo (tipo, 7–20 punti, grassetto/corsivo/sottolineato/barrato; la barra si alza con il carattere) e dei nomi delle icone (tipo, 7–16 punti, stile), scelti con la finestra "Carattere" di Windows, predefiniti nelle Impostazioni; larghezza adattata alle icone (numero intero di colonne); altezza adattata alle righe di icone (dalla 0.11, fino all'altezza dello schermo; margine sotto l'ultima riga di 2 pixel); resta visibile con "Nascondi" (puntina); riceve i nuovi file del desktop (vassoio, un solo contenitore); congela il contenuto (lucchetto; attiva anche i blocchi di posizione e dimensione, ripristinati allo scongelamento); blocca posizione / blocca dimensione. Icone sempre allineate a sinistra, scorrimento verticale interno. Nella finestra: etichette accanto ai pulsanti dei colori, opacità anche con un clic (15/25/35/50/65/80/100 %), due pulsanti di ripristino (solo colori; tutti i valori dell'aspetto: colori, opacità, dimensione del testo, larghezza adattata) presi dai valori predefiniti delle Impostazioni.
- **Menu del contenitore:** Configura contenitore…, Ordina (per nome, per data di creazione dal più recente o dal meno recente), Congela il contenuto, Blocca posizione, Blocca dimensione, Impostazioni del programma…, Nuovo contenitore ▸ (Icone del desktop, Collegamenti, Cartella…), Elimina contenitore. Il titolo si cambia anche con il doppio clic sulla barra del titolo.
- **Nuovo contenitore disegnato:** tasto destro premuto e trascinato su un punto vuoto del desktop → rettangolo, poi menu del tipo; il clic destro senza trascinamento viene rimandato a Windows (menu del desktop invariato). Si spegne nelle Impostazioni (Generale).
- **Contenitori sempre dentro lo schermo:** mai fuori dall'area di lavoro del monitor (senza la barra delle applicazioni), anche mentre si trascinano o ridimensionano; trascinandoli si passa al monitor sotto il mouse.
- **Per singola icona in un contenitore:** icona personalizzata e nome mostrato ("Rinomina" non rinomina il file), solo visualizzati, legati al file e salvati nelle istantanee.
- **Finestre e menu:** modificabili con l'editor grafico di Visual Studio (un file `.vb` + `.Designer.vb` per finestra; Impostazioni generali in 4 schede: Generale, Contenitori, Istantanee, Avanzate; i due menu dell'icona in `TrayMenus`, finestra mai mostrata). Nell'editor i testi sono di prova: quelli veri li mette `ApplyTexts()` dai file di lingua.
- **Lingue:** italiano incluso nell'exe; inglese e altre lingue come file JSON nella cartella `Lingue` (accanto all'exe o nella cartella dati).
- **Dati:** in `%AppData%\FenceAlternativeVB`, oppure in `Dati` accanto all'exe (modalità portatile, riconosciuta dalla presenza della cartella); `impostazioni.json`, `contenitori.json`, `collegamenti.json`, `elenco.json` (dal 13/12, ognuno riscritto solo se cambia; il vecchio `stato.json` diviso al primo avvio e conservato come `stato-0.7.json`; niente ritorno alla 0.7), `Istantanee`, `Icone`, `Collegamenti` (solo copie delle versioni precedenti), `Lingue`, `registro.log`.
- **Istantanee:** con un nome, automatiche dopo un periodo senza modifiche (30 s, ne restano 20), copia automatica prima di ogni ripristino; ognuna con l'immagine del desktop in `.jpg`, mostrata in "Gestisci istantanee" (comandi in alto, filtro Tutte / Solo automatiche / Solo manuali, divisore trascinabile tra elenco e anteprima, anteprima a piena risoluzione adattata alla finestra; dimensioni, divisore e filtro ricordati in `impostazioni.json`).
- **Integrazione con Windows:** avvio con Windows (`HKCU\…\Run`); icona sempre visibile accanto all'orologio (`IsPromoted`, Windows 11); voce "Fence Alternative VB" nel menu del clic destro sul desktop (comandi passati alla copia aperta con `WM_COPYDATA`); icona del programma `app.ico`.
- **Nomi della versione VB:** `FenceAlternativeVB.exe`, dati in `%AppData%\FenceAlternativeVB`, voce `FenceAlternativeVB` in `HKCU\…\Run` e in `DesktopBackground\Shell`, mutex `Local\FenceAlternativeVB.SingleInstance`, finestra dei messaggi `FenceAlternativeVB.Messages`, nome mostrato "Fence Alternative VB".
- **Git:** repository locale nella cartella del progetto (ramo `main`, esclusi `bin/`, `obj/`, `.vs/`, `*.user`, `release/`, `Dati/`); un commit per ogni modifica approvata; **mai push** verso un server.
- **Richieste sospese:** n. 3, riduzione del contenitore alla sola barra del titolo.
- **Richieste in attesa:** elencate nella sezione qui sotto (raccolte il 9/12, l'11/12 e il 13/12; realizzate le n. 2, 3, 5, 6, 8, 9, 15, 16, 17, 18, 19 e 20); da analizzare solo su richiesta esplicita.

---

## Richieste in attesa (da analizzare solo su richiesta esplicita)

Elenco raccolto il 2026-12-09. Le richieste sono riportate così come sono state fatte: non sono state ancora analizzate né pianificate e vanno riprese solo quando l'utente lo chiede.

1. **Modalità alternativa di gestione delle icone:** una modalità che non imposti come nascosti i collegamenti messi nei contenitori. Prevedere un'opzione per passare dalla modalità attuale a quella alternativa e viceversa. Quale sia la modalità alternativa migliore è da definire più avanti.
2. **Tipi di contenitore:**
   - un contenitore che mostra il contenuto di una cartella (locale o di rete);
   - un contenitore in cui inserire collegamenti a file o cartelle, senza che servano collegamenti sul desktop. **→ Realizzato nella 0.5.0 (contenitore di collegamenti, 10/12).** La prima parte (contenuto di una cartella) **→ realizzata nella 0.6.0 (contenitore Cartella, 10/12).**
3. **Istantanea "corrente":**
   - poter scegliere un'istantanea come "corrente";
   - una voce "Ripristina istantanea di base" in tutti i menu contestuali, che ripristina subito quell'istantanea dopo aver creato un backup della situazione attuale.
   **→ Realizzata nella 0.11.5 (14/12) come "istantanea di base".**
4. **Desktop remoto (RDP), da valutare:**
   - posizione di contenitori e icone sullo schermo principale della sessione RDP;
   - gestione dei contenitori che di solito stanno sul secondo schermo, assente in RDP.
5. **Carattere:** tipo e dimensione del carattere, per singolo contenitore, sia per il titolo sia per i nomi delle icone. **→ Realizzata nella 0.7.0 (11/12), con anche grassetto, corsivo, sottolineato.**
6. **Nuovo contenitore disegnato col mouse:** creare un contenitore disegnando un rettangolo sul desktop tenendo premuto il tasto destro. **→ Realizzata l'11/12 (versione 0.7.0).**
7. **Funzione "Privacy":**
   - una modalità che maschera icona e nome dei collegamenti e ne impedisce l'apertura;
   - per uscirne serve una password prestabilita oppure l'autenticazione di Windows (richiesta e verifica della password dell'utente). Il modo di uscita si sceglie nelle Impostazioni del programma;
   - da valutare: modi di uscita diversi per ciascun contenitore;
   - un'icona sulla barra del titolo del contenitore quando la modalità è attiva;
   - per ogni contenitore, l'impostazione "Includi in Gestione Privacy".

Aggiunte l'11/12/2026 (stesse regole: riportate come richieste, da analizzare e discutere più avanti):

8. **Elenco di elementi predefiniti per i contenitori di collegamenti:**
   - salvato dentro il programma, in un file di configurazione a parte;
   - finestre per gestire queste anagrafiche;
   - nel contenitore, una voce "Nuovo collegamento da elenco…" per scegliere uno di questi elementi.
   **→ Realizzata nella 0.9.0 (14/12): `elenco.json`, finestra "Elenco collegamenti", copie con "Aggiorna dall'elenco".**
9. **Aggiornamento dell'elenco di base** (punto 8) da un percorso HTTP o SMB indicato nelle Impostazioni. **→ Realizzata nella 0.10.0 (14/12).**
10. **Ricerca degli aggiornamenti del programma:**
    - legge un file da un percorso HTTP o SMB indicato nelle Impostazioni;
    - il file contiene l'elenco delle versioni del programma, ciascuna con il percorso del file ZIP della versione aggiornata.
11. **Finestra "Informazioni":** aggiungere il link al repository GitHub.
12. **Finestra "Informazioni", licenza:** mostrare il tipo di licenza d'uso e poter leggere il testo completo delle condizioni d'uso.
13. **Salvataggio delle impostazioni del programma** a ogni loro modifica.
14. **Backup delle sole impostazioni,** da lanciare a mano.
15. **Contenitore di collegamenti, file `.lnk` trascinati:** creare una nuova voce in `stato.json` invece di copiare il collegamento nella cartella `Collegamenti` dei dati. *Attenzione: cambia la decisione del 10/12 (copia dei `.lnk` in `Collegamenti`); da riconsiderare nell'analisi.* **→ Realizzata nella 0.8.0 (13/12): voce in `collegamenti.json`.**
16. **Dati in file separati** (aggiunta il 13/12): dividere in tre file distinti
    - la configurazione del programma (impostazioni generali);
    - le impostazioni e i dati dei contenitori;
    - i dati dei collegamenti creati nei contenitori di collegamenti.
    *Collegata ai punti 13, 14 e 15: da analizzare insieme.* **→ Realizzata nella 0.8.0 (13/12): `impostazioni.json`, `contenitori.json`, `collegamenti.json`; i punti 13 e 14 restano da fare.**

Aggiunte il 14/12/2026 (stesse regole: riportate come richieste, da analizzare e discutere più avanti):

17. **Margine inferiore del contenitore:** ridurre al minimo lo spazio tra il basso dei collegamenti e il bordo del contenitore. **→ Realizzata nella 0.11.0 (14/12).**
18. **"Nuovo collegamento da elenco…":**
    - un'opzione "Mostra solo disponibili", selezionata di default quando la finestra è aperta da qui, che mostra nell'elenco solo gli elementi effettivamente esistenti (limitatamente ai percorsi locali o di rete SMB);
    - mostrare la descrizione prima del percorso.
    **→ Realizzata nella 0.11.0 (14/12).**
19. **"Gestisci elenco…" (finestra "Elenco collegamenti"):** aggiungere un pulsante per ordinare in ordine alfabetico le voci della categoria selezionata. **→ Realizzata nella 0.11.0 (14/12).**
20. **Contenitori di tipo Cartella:**
    - diverse modalità di visualizzazione: icone (quella attuale) e dettaglio;
    - nuovi ordinamenti: data di ultima modifica, crescente e decrescente;
    - controllo sulla data di creazione dei file: se è palesemente errata, considerare quella di ultima modifica.
    **→ Realizzata nella 0.11.0 (14/12).**

---

## Bug da risolvere (da analizzare solo su richiesta esplicita)

Elenco aperto il 2026-12-19. I bug sono riportati così come sono stati segnalati: non sono stati ancora analizzati e vanno ripresi solo quando l'utente lo chiede.

- **B1. "Configura contenitore" bloccata:** in alcuni casi, con la finestra "Configura contenitore" aperta e interagendo nel frattempo con i contenitori, la finestra si blocca: non si chiude né con "OK"/"Annulla" né con la X in alto e resta a schermo. L'unica soluzione è chiudere il programma.
- **B2. Personalizzazioni che restano dopo la rimozione:** in un contenitore "Icone del desktop", se si rimuove un elemento con icona o nome personalizzati e poi lo si aggiunge di nuovo, l'elemento ritorna con la vecchia icona e il vecchio nome personalizzati.

---

## 2026-12-14 — Versione 0.10.0: elenco collegamenti di base aggiornato da HTTP/SMB

### Cosa è stato fatto
- **Versione 0.10.0** (commit a parte).
- **Lettura remota** (`Util/RemoteFile.vb`, riusabile per il punto 10): `http(s)://` con `HttpClient` (proxy di sistema e
  credenziali di Windows), percorsi di rete o locali con lettura in background; tempo massimo 15 secondi.
- **Formato:** lo stesso di `elenco.json`. `Storage.ParseCatalog` rifiuta un file non JSON o senza `Entries` (un file sbagliato
  non svuota l'elenco locale); `Storage.ExportCatalog` per "Esporta…".
- **Unione** (`LinkCatalog.Merge`): elementi riconosciuti dall'identificatore; `Origin` = percorso della fonte; nuovi aggiunti,
  cambiati sostituiti (confronto del contenuto), non più presenti tolti (anche quelli di una fonte precedente); gli elementi
  personali (senza `Origin`) non vengono toccati e un elemento remoto con lo stesso identificatore di uno personale viene ignorato.
  Ordine: prima gli elementi di base, poi quelli personali.
- **Sola lettura:** nella finestra dell'elenco colonna "Origine" (Elenco di base / Personale); per gli elementi di base Modifica
  mostra un messaggio, Elimina e Su/Giù disattivati; Duplica crea sempre una copia personale.
- **Esporta…**: gli elementi selezionati oppure, senza selezione, quelli personali (se non ce ne sono, tutti), senza `Origin`.
- **Quando:** all'avvio (opzione, predefinita sì), poi ogni 1/4/8/24 ore o 7 giorni (predefinito 24; "mai" = solo all'avvio o a
  mano; controllo ogni 15 minuti), con "Aggiorna ora" nelle Impostazioni (usa il percorso scritto, anche prima di OK) e nella
  finestra dell'elenco; cambiando il percorso nelle Impostazioni si aggiorna subito; togliendolo, gli elementi di base vengono
  tolti (le copie nei contenitori restano).
- **Copie nei contenitori mai cambiate da sole:** aggiornamento automatico → avviso con il numero di elementi nuovi/cambiati/tolti
  e delle copie interessate; "Aggiorna ora" → esito e domanda se riallineare le copie (contenitori non congelati).
- **Errori:** nel registro; esito ("Ultimo aggiornamento: data – N elementi" oppure "Ultimo tentativo: data – errore") salvato in
  `AppSettings.CatalogLastResult` e mostrato nelle Impostazioni; nessun messaggio per gli aggiornamenti automatici.
- **Impostazioni → Contenitori:** sezione "Elenco collegamenti" con il pulsante della finestra, il percorso, l'avviso per
  `http://`, "Aggiorna all'avvio", l'intervallo, "Aggiorna ora" e l'esito.
- Nuove impostazioni: `CatalogSourcePath`, `CatalogUpdateAtStartup`, `CatalogUpdateHours`, `CatalogLastResult`.

### Perché
- Richiesta in attesa n. 9, analizzata il 14/12; l'utente ha approvato tutte le proposte: elementi di base in sola lettura
  (scartati sovrascrittura delle modifiche e conservazione delle modifiche locali), elementi tolti anche localmente, nessun
  aggiornamento automatico delle copie nei contenitori (anche per sicurezza: un file remoto alterato non deve cambiare in silenzio
  i programmi lanciati), `http://` permesso con avviso e nessun programma eseguito durante l'aggiornamento, una sola fonte,
  "Esporta…", sezione nella scheda Contenitori, versione 0.10.0.

### File coinvolti
- `FenceAlternativeVB.vbproj`, `UI/AboutForm.vb`, `UI/AboutForm.Designer.vb` (versione)
- `Util/RemoteFile.vb` (nuovo), `Model/Models.vb`, `Model/Storage.vb`, `Fences/LinkCatalog.vb`, `Fences/FenceManager.vb`
- `UI/CatalogListView.vb`, `UI/CatalogForm.vb` + `.Designer.vb`, `UI/CatalogPickForm.vb`, `UI/SettingsForm.vb` + `.Designer.vb`,
  `UI/TrayApp.vb`
- `Localization/it.json`, `Lingue/en.json`, `README.md`, `README.en.md`, `DECISIONI.md`

### Questioni aperte
- Da provare su Windows: fonte `https://`, `http://` (avviso), cartella di rete raggiungibile e non raggiungibile (timeout),
  file non valido, aggiornamento all'avvio e periodico, "Aggiorna ora" con e senza copie da riallineare, sola lettura,
  Duplica, Esporta, cambio e rimozione del percorso, aspetto della scheda Contenitori.
- "Aggiorna ora" nelle Impostazioni usa il percorso scritto anche se poi si annulla: gli elementi scaricati restano finché il
  prossimo aggiornamento non riallinea l'elenco alla fonte salvata.
- Una sola fonte; firma del file rinviata.
- Punto 14 (backup delle impostazioni): decidere se includere gli elementi di base o solo quelli personali.
- **Correzione (14/12):** Visual Studio segnalava `vbLf` non dichiarato in `UI/TrayApp.vb` (il progetto non importa
  `Microsoft.VisualBasic`; la compilazione di prova qui aggiungeva per errore gli Imports globali). Sostituito con
  `Environment.NewLine`, come in `Util/Log.vb` (scartati `Imports Microsoft.VisualBasic`, contrario alla scelta del progetto, e
  le righe vuote nel testo della lingua). La compilazione di prova ora usa gli stessi Imports del progetto.
- Documento di presentazione da aggiornare (0.8–0.10). **→ Fatto il 14/12.**

---

## 2026-12-15 — Documento di presentazione aggiornato alla versione 0.11.6

### Cosa è stato fatto
- `Documentazione/Fence Alternative VB - Presentazione.docx` aggiornato alla 0.11.6 (17 pagine, prima 16), solo italiano e per
  l'utente finale: copertina; altezza adattata alle icone; elenco collegamenti ("Ordina A→Z", colonne, "Mostra solo
  disponibili"); contenitori Cartella (vista Dettagli, ordinamento per data di modifica, data di creazione errata, menu con
  "Visualizza"); ordinamento; istantanee (copia prima del ripristino fra le automatiche, "Apri cartella", istantanea di base);
  menu del desktop; tabelle delle Impostazioni (scheda Contenitori) e di "Configura contenitore" (Visualizzazione, altezza
  adattata, ordinamenti).
- Schermate nuove o rifatte dall'utente: `menu-programma.png`, `istantanee.png`, `elenco-collegamenti.png`,
  `nuovo-da-elenco.png`, `cartella-dettagli.png` (nuova), `configura-cartella.png` (nuova), `menu-contenitore-cartella.png`
  (nuova, al posto di `menu-ordina-cartella.png` nel documento).

### Perché
- Richiesta dell'utente del 15/12, piano approvato ("procedi come consigliato. schermate aggiornate").

### File coinvolti
- `Documentazione/Fence Alternative VB - Presentazione.docx`, `Documentazione/schermate/*.png` (7 file), `DECISIONI.md`

### Questioni aperte
- `impostazioni-contenitori.png` è stata sostituita per errore con la finestra "Configura contenitore – Cartella" (uguale a
  `configura-cartella.png`): nel documento resta la schermata precedente della scheda Contenitori (senza "Altezza adattata" e
  senza la sezione "Elenco collegamenti", descritte nella tabella) e la modifica del file non è stata inclusa nel commit. Da
  rifare: Impostazioni → scheda Contenitori.
- Nella finestra "Configura contenitore" la casella Ordina è stretta e il testo "Per data di modifica (dal più recente)" si
  vede tagliato (visto nella schermata): da allargare.

---

## 2026-12-14 — Versione 0.11.5: istantanea di base (richiesta n. 3)

### Cosa è stato fatto
- **Istantanea di base:** in "Gestisci istantanee" nuovo pulsante **"Imposta come base"** (dopo "Ripristina"; sull'istantanea
  di base diventa **"Togli come base"**), attivo solo per le istantanee con nome. L'istantanea di base è segnata con "★"
  accanto al nome e con il segno di spunta nel sottomenu Ripristina. Si salva in `impostazioni.json`
  (`AppSettings.BaseSnapshotFile`: nome del file nella cartella Istantanee; rinominare l'istantanea non cambia il file).
  Eliminandola la scelta si azzera; se il file non esiste più, la scelta si azzera al primo uso.
- **"Ripristina istantanea di base"** nel menu del programma (sotto "Ripristina istantanea"), nel menu del contenitore (tutti i
  tipi, dopo "Impostazioni del programma…") e nel sottomenu "Fence Alternative VB" del desktop (nuovo comando
  `ripristina-istantanea-base`). Nei primi due è disattivata senza istantanea di base; dal desktop compare un messaggio che spiega
  come sceglierla.
- Al clic: copia "prima del ripristino" (fra i salvataggi automatici, come dalla 0.11.2), ripristino immediato **senza
  conferma**, poi un avviso con il nome dell'istantanea e dove si trova la disposizione precedente.
- Versione **0.11.5** (indicata dall'utente). README (italiano e inglese), lingue.

### Perché
- Richiesta in attesa n. 3, analizzata il 14/12. Scelte dell'utente: nessuna scorciatoia da tastiera; per il resto come
  consigliato: nome "istantanea di base" (scartati "corrente", che si confonde con la disposizione attuale, e "preferita"),
  nessuna conferma (c'è la copia prima del ripristino), voce nei tre menu indicati (escluse le icone e il menu del rettangolo
  disegnato), solo istantanee con nome (le automatiche vengono cancellate dalla pulizia o sovrascritte).

### File coinvolti
- `Model/Models.vb`, `Model/Storage.vb` (`FindBaseSnapshot`), `UI/SnapshotsForm.vb` + `.Designer.vb`,
  `UI/TrayMenus.vb` + `.Designer.vb`, `UI/TrayApp.vb`, `Util/CommandRelay.vb`, `Util/DesktopContextMenu.vb`
- `Localization/it.json`, `Lingue/en.json`, `FenceAlternativeVB.vbproj`, `UI/AboutForm.vb`, `UI/AboutForm.Designer.vb`,
  `README.md`, `README.en.md`, `DECISIONI.md`

### Questioni aperte
- Da provare su Windows: scelta e rimozione della base, stella e segno di spunta, ripristino dai tre menu (desktop: menu
  classico su Windows 11), istantanea di base eliminata, messaggio senza base.
- Il sottomenu del desktop mostra sempre la voce, anche senza istantanea di base (il registro non si aggiorna a ogni scelta).
- La versione salta da 0.11.3 a 0.11.5 (scelta dell'utente).
- **Correzione 0.11.6 (15/12):** dal menu del clic destro sul desktop "Ripristina istantanea di base" mostrava "già in
  esecuzione" senza ripristinare: il nuovo comando mancava nell'elenco dei comandi accettati (`CommandRelay.All`), quindi la
  seconda copia del programma non lo riconosceva e lo trattava come un avvio normale. Aggiunto, con un commento accanto
  all'elenco ("ogni comando del menu del desktop va aggiunto anche qui"). File: `Util/CommandRelay.vb`, versione 0.11.6.

---

## 2026-12-14 — Prove su Windows delle versioni 0.11.2 e 0.11.3

### Cosa è stato fatto
- L'utente ha provato su Windows la copia "prima del ripristino" fra i salvataggi automatici (tipo, filtro "Solo automatiche",
  sottomenu Ripristina ▸ Salvataggi automatici, una sola copia esclusa dalla pulizia, spostamento della copia vecchia) e il
  pulsante "Apri cartella" in "Gestisci istantanee", con e senza selezione: **tutto funziona**.

### Perché
- Le voci della 0.11.2 e della 0.11.3 avevano come questione aperta la prova su Windows: chiuse.

### File coinvolti
- Nessun file di codice.

### Questioni aperte
- Documento di presentazione e schermate da aggiornare alla 0.11.

---

## 2026-12-14 — Versione 0.11.3: "Apri cartella" in "Gestisci istantanee"

### Cosa è stato fatto
- Nuovo pulsante **"Apri cartella"** nella riga dei comandi di "Gestisci istantanee", dopo "Importa…": con un'istantanea
  selezionata apre Esplora file sulla sua cartella (`Istantanee` o `Istantanee\Automatiche`) con il file selezionato
  (`explorer.exe /select,…`); senza selezione apre la cartella `Istantanee` (creata se manca).
- Testi in italiano e inglese (`snapshots.openFolder`). Versione 0.11.3.

### Perché
- Richiesta dell'utente del 14/12; scelte consigliate approvate: file selezionato nella sua cartella (scartato "sempre la
  cartella Istantanee"), pulsante dopo "Importa…" (operazioni sui file).

### File coinvolti
- `UI/SnapshotsForm.vb`, `UI/SnapshotsForm.Designer.vb` (fine riga CRLF mantenuti), `Localization/it.json`, `Lingue/en.json`,
  `FenceAlternativeVB.vbproj`, `UI/AboutForm.vb`, `UI/AboutForm.Designer.vb`, `DECISIONI.md`

### Questioni aperte
- Da provare su Windows, insieme alla 0.11.2.

---

## 2026-12-14 — Versione 0.11.2: copia "prima del ripristino" fra i salvataggi automatici

### Cosa è stato fatto
- La copia di sicurezza salvata prima di ogni ripristino ("Automatica – prima del ripristino") era scritta nella cartella delle
  istantanee manuali (`Istantanee\_automatica-prima-del-ripristino.json`): il tipo, ricavato dalla cartella, risultava
  "Manuale" in "Gestisci istantanee" (fuori dal filtro "Solo automatiche") e la copia compariva fra le istantanee con nome nel
  menu Ripristina.
- Ora è salvata fra i salvataggi automatici, sempre nello stesso file `Istantanee\Automatiche\prima-del-ripristino.json`
  (con la sua immagine), sovrascritto a ogni ripristino (`Storage.SaveBeforeRestoreSnapshot`). È **esclusa dalla pulizia** dei
  salvataggi automatici (non conta fra i 20 conservati) e non è usata come "ultimo salvataggio automatico" per evitare i doppioni.
- **Passaggio dalla 0.11.1** all'avvio (`Storage.MigrateBeforeRestoreSnapshot`): la copia nella cartella delle manuali (file
  `.json` e `.jpg`) viene spostata fra le automatiche; se c'è già una copia nuova più recente, quella vecchia viene cancellata.
- Versione 0.11.2.

### Perché
- Segnalazione dell'utente (la copia "prima del ripristino" restava "Manuale", verificato su Windows). Scelte dell'utente:
  soluzione B (salvarla fra le automatiche; scartata A, riconoscerla dal nome lasciandola fra le manuali, che richiedeva regole
  speciali sia nella finestra sia nel menu) e una sola copia sovrascritta (scartata una copia per ogni ripristino soggetta alla
  pulizia).
- L'anteprima nera segnalata insieme non si è ripresentata (verifica dell'utente del 14/12).

### File coinvolti
- `Model/Storage.vb`, `UI/TrayApp.vb`, `Fences/FenceManager.vb`, `FenceAlternativeVB.vbproj`, `UI/AboutForm.vb`,
  `UI/AboutForm.Designer.vb`, `DECISIONI.md`

### Questioni aperte
- Da provare su Windows: ripristino di un'istantanea, poi "Gestisci istantanee" con filtro "Solo automatiche" e menu
  Ripristina ▸ Salvataggi automatici; passaggio della copia vecchia all'avvio.

---

## 2026-12-14 — Prove su Windows delle versioni 0.10.0–0.11.1

### Cosa è stato fatto
- L'utente ha provato su Windows le funzioni delle versioni 0.10.0 (elenco di base dalla rete: fonti https/http/rete, anche
  irraggiungibili, file non valido, aggiornamento all'avvio e periodico, "Aggiorna ora", sola lettura, Duplica, Esporta, cambio e
  rimozione del percorso), 0.10.1 (menu del programma riorganizzato, finestra Impostazioni più alta, compilazione senza
  `My.Settings`) e 0.11.0/0.11.1 (margini e altezza adattata, "Mostra solo disponibili", "Ordina A→Z", vista Dettagli con colonne
  misurate sul carattere, ordinamenti per data di modifica, date di creazione errate): **tutto funziona**.

### Perché
- Le voci dal 14/12 sulle versioni 0.10.0–0.11.1 avevano come questione aperta la prova su Windows: chiuse. Restano i limiti noti
  elencati nelle singole voci.

### File coinvolti
- Nessun file di codice.

### Questioni aperte
- Documento di presentazione e schermate da aggiornare alla 0.11.

---

## 2026-12-14 — Versione 0.11.0: richieste 17–20 (altezza adattata, elenco, vista Dettagli)

### Cosa è stato fatto
- **Versione 0.11.0** (commit a parte).
- **17 — Margine inferiore:** margine sotto l'ultima riga da 6 a 2 pixel (a 96 DPI) e spazio dopo i nomi nella cella da 4 a 0
  (`Fence.CellHeightAt`, `ContentTopGap`/`ContentBottomGap`). Nuova opzione **"Altezza adattata alle icone"** per contenitore
  (`FenceData.FitHeight`, predefinita `AppSettings.DefaultFitHeight`, spenta) in "Configura contenitore" e in Impostazioni →
  Contenitori: l'altezza è quella delle righe necessarie (almeno una), al massimo l'area di lavoro dello schermo (poi si scorre).
  Applicata in `Fence.Constrain` come la larghezza adattata; quando il contenuto cambia, `FenceWindow.Render` chiede al gestore
  il ridimensionamento (`IFenceHost.RequestRefit`, eseguito subito dopo il disegno). Finestra Impostazioni alzata di 25 pixel.
- **18 — "Nuovo collegamento da elenco…":** casella **"Mostra solo disponibili"**, selezionata a ogni apertura della scelta e
  non selezionata in "Gestisci elenco…" (non ricordata). Verifica in background (`Fences/CatalogAvailability.vb`) dei soli
  percorsi locali e di rete (variabili espanse); percorsi con la stessa radice (disco o `\\server\condivisione`) verificati in
  sequenza, 3 secondi al massimo ciascuno: se uno non risponde, gli altri della stessa radice sono non disponibili senza
  attendere. Indirizzi Internet e `.lnk` salvati interi sempre visibili. Durante la verifica si vedono tutti; poi una scritta
  indica quanti sono nascosti; la verifica si ripete quando l'elenco cambia. Colonne in entrambe le finestre: **Nome ·
  Descrizione · Percorso · Origine**.
- **19 — "Gestisci elenco…":** pulsante **"Ordina A→Z"**: ordine alfabetico (nome mostrato, senza distinzione di maiuscole) degli
  elementi personali della categoria del primo elemento personale selezionato, negli stessi posti dell'elenco; gli elementi
  dell'elenco di base non si spostano (`LinkCatalog.SortCategory`).
- **20 — Contenitori Cartella:**
  - **vista Dettagli** (`FenceData.FolderView`: 0 icone, 1 dettagli), dal menu **Visualizza ▸ Icone / Dettagli** e da
    "Configura contenitore": riga di intestazioni e una riga per elemento (icona piccola, nome, data di modifica, tipo come in
    Esplora file, dimensione in KB/MB/GB); colonne che spariscono se il contenitore è stretto (prima il tipo, poi la dimensione,
    poi la data); clic sull'intestazione per ordinare (Nome e Data modifica invertono l'ordine al secondo clic, Tipo ha un solo
    ordine, Dimensione non ordina); selezione, apertura, trascinamento fuori, ricerca e scorrimento come nella vista a icone.
    La larghezza adattata non si applica nella vista Dettagli;
  - **ordinamenti per data di modifica** (dal più recente = 5, dal meno recente = 6) nel menu Ordina e in "Configura contenitore";
  - **data di creazione palesemente errata** (prima del 1980 o più di un giorno nel futuro) sostituita da quella di ultima
    modifica (`FolderItems.EffectiveCreation`), nei contenitori Cartella e nell'"Ordina per data di creazione" degli altri
    contenitori. La creazione successiva alla modifica (file copiati) resta valida.
- README (italiano e inglese) e lingue.

### Perché
- Richieste in attesa n. 17–20, analizzate il 14/12; l'utente ha approvato tutte le proposte ("procedi come suggerito"): per la
  17 le soluzioni A (margini) e B (altezza adattata), scartata C (celle di altezza variabile); per la 20 la regola "prima del
  1980 o nel futuro" (scartata "creazione dopo modifica", normale per i file copiati), colonne Nome/Data/Tipo/Dimensione con
  intestazioni cliccabili, vista Dettagli solo per i contenitori Cartella; per la 18 la casella anche in "Gestisci elenco…"
  (non selezionata) e la descrizione prima del percorso in entrambe le finestre; versione 0.11.0.
- Un solo commit per le quattro richieste: toccano gli stessi file (gestore, lingue, finestre dell'elenco).

### File coinvolti
- `FenceAlternativeVB.vbproj`, `UI/AboutForm.vb`, `UI/AboutForm.Designer.vb` (versione)
- `Model/Models.vb`, `Fences/Fence.vb`, `Fences/FenceWindow.vb`, `Fences/FenceManager.vb`, `Fences/IFenceHost.vb`,
  `Fences/FolderItems.vb`, `Fences/LinkCatalog.vb`, `Fences/CatalogAvailability.vb` (nuovo), `Shell/ShellItems.vb`
  (`TypeName`), `Native/ShellInterop.vb`
- `UI/CatalogForm.vb` + `.Designer.vb`, `UI/CatalogPickForm.vb` + `.Designer.vb`, `UI/CatalogListView.vb`,
  `UI/FenceSettingsForm.vb` + `.Designer.vb`, `UI/SettingsForm.vb` + `.Designer.vb`, `UI/TrayMenus.vb` + `.Designer.vb`,
  `UI/TrayApp.vb`
- `Localization/it.json`, `Lingue/en.json`, `README.md`, `README.en.md`, `DECISIONI.md`

### Questioni aperte
- **Correzione 0.11.1 (14/12):** nella vista Dettagli le colonne avevano larghezze fisse (data 112, tipo 110, dimensione 72
  pixel a 96 DPI): con il carattere dei nomi a 12 punti la data di modifica perdeva l'ora. Ora le larghezze sono misurate con il
  carattere del contenitore (data di prova nel formato breve del PC, senza secondi; "999,9 MB"; tipo di un file `.txt`;
  intestazioni con la freccia; nome di almeno circa 12 caratteri), ricalcolate solo quando cambiano carattere, DPI o lingua.
  Con caratteri grandi le colonne spariscono prima invece di troncare il testo. File: `Fences/FenceWindow.vb`, versione 0.11.1.
- Da provare su Windows: margini e altezza adattata (aggiunta e rimozione di elementi, contenitori Cartella con molti file,
  cambio di monitor e DPI), "Mostra solo disponibili" con percorsi di rete raggiungibili e non, "Ordina A→Z", vista Dettagli
  (colonne, intestazioni, selezione, trascinamento fuori, ricerca, altezza adattata), nuovi ordinamenti, date di creazione errate.
- La colonna Dimensione non ordina; il tipo ha solo l'ordine crescente.
- Con l'altezza adattata il bordo inferiore non si trascina (come la larghezza adattata per i bordi laterali).
- Schermate e documento di presentazione da aggiornare (anche `menu-programma.png` e `impostazioni-contenitori.png`, già in sospeso).

---

## 2026-12-14 — Versione 0.10.1: menu del programma riorganizzato, Impostazioni più alte; pulizia

### Cosa è stato fatto
- **Modifiche dell'utente** (commit `7209f1f`, fatte con l'editor grafico di Visual Studio), analizzate il 14/12:
  - **versione 0.10.1**;
  - **menu del programma** riorganizzato con tre separatori in più (`sepMain4`–`6`): contenitori · istantanee · Elenco
    collegamenti · Impostazioni · avvio, icona, lingua, desktop comune · cartella dei dati e Informazioni · Esci;
  - **finestra Impostazioni** più alta (altezza interna da 493 a 608 pixel a 96 DPI): la sezione "Elenco collegamenti" della
    scheda Contenitori si vede senza scorrere;
  - il resto è la riscrittura dei file da parte dell'editor (senza `Me.`, posizioni ricalcolate, valori predefiniti omessi, fine
    riga CRLF) e nuovi file `.resx` vuoti per `CatalogForm`, `FenceSettingsForm`, `LinkItemForm`: nessun cambiamento di
    funzionamento.
  - Il documento di presentazione è stato salvato di nuovo con Word (commit `1faa836`): testo e immagini identici.
- **Tolti** `My Project/Settings.settings` e `My Project/Settings.Designer.vb` (classe `My.Settings` creata da Visual Studio,
  vuota e non usata) e i due blocchi che li collegavano nel `.vbproj`.
- **Versione allineata a 0.10.1** anche nel commento del `.vbproj`, in quello di `AboutForm.vb` e nel testo di prova di
  `AboutForm.Designer.vb` (la finestra Informazioni legge comunque la versione dal programma).
- **Fine riga:** restano come li lascia l'editor (CRLF nei file riscritti da Visual Studio, LF negli altri); nessuna regola
  `.gitattributes`. Nelle modifiche successive ogni file mantiene i fine riga che ha.

### Perché
- Analisi delle modifiche manuali chiesta dall'utente; approvate le proposte 1 (togliere `My.Settings`), 2 (allineare la
  0.10.1 e registrarla) e 4 (fine riga invariati).
- `My.Settings` contraddiceva la decisione del 13/12 (impostazioni in `impostazioni.json`) e aggiungeva una dipendenza da
  `System.Configuration` non necessaria. `My Project/Application.myapp`, presente dallo stato iniziale, resta (non usato con
  `MyType Empty`).

### File coinvolti
- `src/FenceAlternativeVB/FenceAlternativeVB.vbproj`, `UI/AboutForm.vb`, `UI/AboutForm.Designer.vb`
- tolti: `My Project/Settings.settings`, `My Project/Settings.Designer.vb`
- `DECISIONI.md`

### Questioni aperte
- Proposta 3 non ancora fatta: rifare `menu-programma.png` (ordine nuovo del menu) e `impostazioni-contenitori.png` (ora con
  la sezione "Elenco collegamenti" visibile) e rigenerare il documento di presentazione.
- Finestra Impostazioni a dimensione fissa: su schermi piccoli con ridimensionamento alto potrebbe non entrare tutta (le
  schede scorrono).

---

## 2026-12-14 — Documento di presentazione aggiornato alla versione 0.10.0

### Cosa è stato fatto
- `Documentazione/Fence Alternative VB - Presentazione.docx` aggiornato alla 0.10.0 (16 pagine, prima 13), sempre solo in italiano
  e per l'utente finale:
  - copertina "versione 0.10.0";
  - contenitori di collegamenti: `.lnk`/`.url` convertiti in voci modificabili, collegamenti speciali salvati interi, nessun
    trascinamento fuori di programmi e voci, "(Collegamento mancante)", indirizzi Internet come percorso;
  - nuova sezione "Elenco collegamenti": finestra dell'elenco, categorie, "Nuovo collegamento da elenco…", copie e "Aggiorna
    dall'elenco", "Aggiungi all'elenco", sottosezione "Elenco di base, aggiornato dalla rete" (aggiornamento, sola lettura,
    Duplica, Esporta…);
  - Impostazioni, scheda Contenitori: righe della sezione "Elenco collegamenti";
  - finestra "Nuovo collegamento": percorso anche Internet, campi Categoria e Descrizione;
  - "Dove sono i dati": tabella dei file (`impostazioni.json`, `contenitori.json`, `collegamenti.json`, `elenco.json`, cartelle)
    e passaggio da `stato.json` a `stato-0.7.json`.
- Schermate nuove o rifatte dall'utente in `Documentazione/schermate`: `menu-contenitore.png`, `menu-programma.png`,
  `elenco-collegamenti.png`, `elemento-elenco.png`, `nuovo-da-elenco.png`, `menu-elemento-collegamento.png`.

### Perché
- Richiesta dell'utente del 14/12, piano approvato con le schermate ("schermate aggiornate. procedi").

### File coinvolti
- `Documentazione/Fence Alternative VB - Presentazione.docx`, `Documentazione/schermate/*.png` (6 file), `DECISIONI.md`

### Questioni aperte
- `impostazioni-contenitori.png` non è stata rifatta: mostra ancora la scheda senza la sezione "Elenco collegamenti" (le nuove
  opzioni sono descritte nella tabella). Da sostituire quando possibile.

---

## 2026-12-14 — Prove su Windows delle versioni 0.8 e 0.9

### Cosa è stato fatto
- L'utente ha provato su Windows le funzioni della 0.8 (dati in tre file con passaggio dalla 0.7, `.lnk`/`.url` convertiti in voci,
  voci mancanti) e della 0.9 (elenco dei collegamenti, "Nuovo collegamento da elenco…", "Aggiorna dall'elenco", "Aggiungi
  all'elenco"): **tutto funziona**.
- **Confermato dall'utente:** l'aggiornamento dall'elenco sostituisce anche nome e icona personalizzati delle copie, solo nei
  contenitori non congelati.

### Perché
- Le voci del 13/12 e del 14/12 avevano come questione aperta la prova su Windows e la conferma di questo comportamento: chiuse.

### File coinvolti
- Nessun file di codice.

### Questioni aperte
- Restano il documento di presentazione da aggiornare (0.8 e 0.9) e il punto 9 (uso di `Origin` per gli elementi remoti).

---

## 2026-12-14 — Versione 0.9.0: elenco dei collegamenti predefiniti

### Cosa è stato fatto
- **Versione 0.9.0** (commit a parte).
- **Nuovo file `elenco.json`** nella cartella dati (`CatalogFileData`): per ogni elemento (`CatalogEntry`) identificatore,
  categoria (un livello, facoltativa), descrizione, `Origin` (vuoto = creato qui; per il punto 9), dati del collegamento
  (`ProgramLink`) e icona PNG in base64 dentro il file (vuota = icona del programma o del file). Classe `Fences/LinkCatalog.vb`
  (caricamento, salvataggio, aggiunta, modifica, eliminazione, ordine, icone in cache). Non fa parte delle istantanee.
- **Finestra "Elenco collegamenti"** (`UI/CatalogForm`, modificabile con l'editor grafico), dal menu dell'icona e dal pulsante
  in Impostazioni → Contenitori: elenco con icone raggruppato per categoria (in fondo "Senza categoria"), ricerca su nome,
  percorso, parametri, descrizione e categoria; Nuovo, Modifica, Duplica, Elimina (con conferma), Su/Giù (all'interno della
  categoria), Canc, Invio, Ctrl+A; trascinando `.lnk`/`.url` (letti con `ShellLinkReader`), programmi o file si creano elementi
  (categoria dell'elemento selezionato). Ogni modifica viene salvata subito. La finestra "Nuovo/Modifica collegamento" è riusata,
  con in più i campi Categoria (con le categorie già usate) e Descrizione.
- **"Nuovo collegamento da elenco…"** nel menu dei contenitori di collegamenti (non congelati): finestra `UI/CatalogPickForm` con
  ricerca, categorie, selezione multipla, doppio clic, "Gestisci elenco…"; con l'elenco vuoto propone di aprire la gestione.
- **Copia con origine (scelta 1.c):** ogni elemento aggiunto diventa una voce di `collegamenti.json` indipendente, con
  `ProgramLink.SourceId` = identificatore dell'elemento dell'elenco. Nome e icona dell'elenco vengono copiati (l'icona come icona
  personalizzata). **"Aggiorna dall'elenco"** nel menu degli elementi (se almeno uno viene da un elemento che esiste ancora)
  riallinea dati, nome e icona, sostituendo nome e icona personalizzati. Dopo la modifica di un elemento dell'elenco il programma
  chiede se aggiornare subito le copie nei contenitori non congelati. "Modifica collegamento…" su una copia mantiene il legame.
- **"Aggiungi all'elenco"** nel menu degli elementi dei contenitori di collegamenti: copia nell'elenco programmi, collegamenti e
  riferimenti a file con il nome e l'icona mostrati; i programmi restano legati al nuovo elemento.
- `DataFolder.HasData` riconosce anche `elenco.json`. README (italiano e inglese), lingue.

### Perché
- Richiesta in attesa n. 8, analizzata il 13/12. Scelte dell'utente: 1.c (copia con origine; scartate la copia semplice, che non
  si può riallineare, e il riferimento, che rompe gli elementi tolti dall'elenco e lega le istantanee all'elenco); per il resto
  come suggerito: un solo elenco modificabile con campo di provenienza, file nella cartella dati, categorie a un livello, finestra
  di scelta con ricerca e selezione multipla, "Aggiungi all'elenco", elenco escluso dalle istantanee (da includere nel backup del
  punto 14), versione 0.9.0.
- Icona dentro il file: il file basta da solo e si potrà distribuire con il punto 9.

### File coinvolti
- `FenceAlternativeVB.vbproj`, `UI/AboutForm.vb`, `UI/AboutForm.Designer.vb` (versione)
- `Model/Models.vb` (`CatalogEntry`, `CatalogFileData`, `ProgramLink.SourceId`), `Model/Storage.vb` (`LoadCatalog`, `SaveCatalog`),
  `Util/Log.vb` (`AppPaths.CatalogFile`), `Util/DataFolder.vb`, `Shell/IconPicker.vb` (`ToPngBase64`, `FromPngBase64`)
- `Fences/LinkCatalog.vb` (nuovo), `Fences/FenceManager.vb`, `Fences/IFenceHost.vb`, `Fences/FenceWindow.vb`
- `UI/CatalogListView.vb`, `UI/CatalogForm.vb` + `.Designer.vb`, `UI/CatalogPickForm.vb` + `.Designer.vb` (nuovi)
- `UI/LinkItemForm.vb` + `.Designer.vb`, `UI/TrayMenus.vb` + `.Designer.vb`, `UI/SettingsForm.vb` + `.Designer.vb`, `UI/TrayApp.vb`
- `Localization/it.json`, `Lingue/en.json`, `README.md`, `README.en.md`, `DECISIONI.md`

### Questioni aperte
- Da provare su Windows: gestione dell'elenco, trascinamento di file nella finestra, scelta multipla, "Aggiorna dall'elenco",
  domanda dopo la modifica, "Aggiungi all'elenco", aspetto delle finestre ad alti DPI (altezza di "Nuovo/Modifica collegamento"
  con i due campi in più).
- Le copie nei contenitori congelati non vengono aggiornate dalla domanda dopo la modifica (si aggiornano dopo lo scongelamento
  con "Aggiorna dall'elenco").
- Punto 9 (aggiornamento dell'elenco da HTTP/SMB): usare `Origin` per distinguere gli elementi remoti.
- Documento di presentazione da aggiornare (0.8 e 0.9).

---

## 2026-12-13 — Versione 0.8.0: dati in tre file, collegamenti .lnk/.url convertiti in voci

### Cosa è stato fatto
- **Versione 0.8.0** (commit a parte).
- **Dati in tre file** (richiesta n. 16) nella cartella dati, al posto di `stato.json`:
  - `impostazioni.json`: `AppSettings` (comprese le preferenze dell'interfaccia, es. dimensioni di "Gestisci istantanee");
  - `contenitori.json`: contenitori, posizioni delle icone libere, nomi e icone personalizzati, `HiddenByApp`, `ShowHiddenDisabledByApp`;
  - `collegamenti.json`: le voci dei contenitori di collegamenti (`ProgramLink`, chiave `programma:<guid>`).
  In memoria resta un unico `AppState`. `Storage.SaveState` riscrive solo i file il cui contenuto è cambiato (confronto col testo
  letto o scritto l'ultima volta), nell'ordine collegamenti → contenitori → impostazioni; nuova `Storage.LoadSettings` per la lingua
  all'avvio (`Program.vb`). Dopo un cambio di cartella dati i file vengono riscritti (`ResetWriteCache`).
- **Passaggio dalla 0.7:** se non ci sono i nuovi file ma c'è `stato.json`, al primo avvio viene diviso nei tre file e rinominato
  `stato-0.7.json` (con data e ora se il nome esiste già). `DataFolder.HasData` riconosce anche i nuovi file.
- **Voci mancanti:** gli elementi `programma:` senza voce in `collegamenti.json` non vengono più tolti dai contenitori: restano,
  mostrati come "(Collegamento mancante)" e non disponibili.
- **Collegamenti `.lnk`/`.url` convertiti in voci** (richiesta n. 15), trascinandoli in un contenitore di collegamenti o scegliendoli
  come file in "Nuovo collegamento…": nuovo `Shell/ShellLinkReader.vb`:
  - `.lnk` letto con `IShellLinkW`: destinazione (senza espandere le variabili d'ambiente), parametri, cartella di lavoro, finestra
    (normale / ridotta / ingrandita), nome dal file; se il collegamento ha un'icona propria (`IconLocation`) diventa icona personalizzata;
  - `.lnk` non convertibile (nessun percorso: app dello Store, Pannello di controllo; oppure collegamento di Windows Installer,
    `SLDF_HAS_DARWINID`): salvato intero in base64 (`ProgramLink.ShortcutData`), con l'icona che gli dà Windows; all'apertura viene
    ricreato in `%TEMP%\FenceAlternativeVB-collegamenti` e aperto, poi cancellato dopo un minuto (i rimasti all'avvio). In
    "Modifica collegamento…" si cambiano solo nome e icona;
  - `.url`: l'indirizzo diventa il percorso della voce; icona da `IconFile` se è un file locale, altrimenti quella del file `.url`.
  - Le voci con indirizzo Internet (anche scritte a mano in "Nuovo collegamento…") e quelle salvate intere sono sempre disponibili
    (nessun file da verificare); senza icona personalizzata usano l'icona generica dei collegamenti.
- **Copie esistenti nella cartella `Collegamenti`:** convertite in voci (con nome e icona personalizzati spostati sulla nuova voce)
  al primo controllo dei collegamenti, quindi all'avvio e quando si apre un'istantanea; le copie non più usate né dalla disposizione
  né dalle istantanee vengono cancellate all'avvio (come prima). `LinkItems.StoreCopy` tolta.
- **Trascinamento:** le voci convertite sono `programma:` come i programmi, quindi non si trascinano fuori dal contenitore (desktop,
  cartelle, altri programmi); restano riordino e spostamento fra contenitori di collegamenti. *Confermato dall'utente il 13/12: bloccato
  solo il trascinamento verso l'esterno, lo spostamento all'interno resta possibile.*
- README (italiano e inglese): contenitori di collegamenti e sezione Dati.

### Perché
- Richieste n. 15 e 16, analizzate insieme il 13/12. Scelte dell'utente: `.lnk` non convertibili salvati interi in base64 (opzione b);
  trascinamento fuori bloccato; preferenze dell'interfaccia in `impostazioni.json` per ora; nomi dei file, nessun ritorno alla 0.7
  (documentato, resta `stato-0.7.json`) e il resto come consigliato; versione 0.8.0.
- **Cambia la decisione del 10/12** (copia dei `.lnk`/`.url` nella cartella `Collegamenti`): la voce è modificabile, non dipende
  da un file e viaggia con le istantanee. Scartati: tenere la copia del `.lnk` accanto alla voce (due fonti da allineare); escludere i
  `.lnk` non convertibili (non si potrebbero più aggiungere app dello Store).
- Scritture separate: un cambio di impostazioni non riscrive i contenitori e viceversa; base per le richieste n. 13 e 14.

### File coinvolti
- `src/FenceAlternativeVB/FenceAlternativeVB.vbproj`, `UI/AboutForm.vb`, `UI/AboutForm.Designer.vb` (versione)
- `Model/Storage.vb`, `Model/Models.vb` (`SettingsFileData`, `FencesFileData`, `LinksFileData`, `ProgramLink.ShortcutData`)
- `Util/Log.vb` (`AppPaths`: `SettingsFile`, `FencesFile`, `LinksFile`, `LegacyStateBackupFile`), `Util/DataFolder.vb`, `Program.vb`
- `Shell/ShellLinkReader.vb` (nuovo), `Shell/ShellItems.vb` (`GetIcon` senza sovrapposizioni), `Shell/IconPicker.vb` (`ExtractFrom`)
- `Fences/LinkItems.vb`, `Fences/FenceManager.vb`, `UI/LinkItemForm.vb`
- `Localization/it.json`, `Lingue/en.json`, `README.md`, `README.en.md`, `DECISIONI.md`

### Questioni aperte
- Da provare su Windows: passaggio da una cartella dati 0.7 (con copie in `Collegamenti` e istantanee), trascinamento di `.lnk` di
  programmi, di app dello Store e del Pannello di controllo, di `.url`; apertura e modifica delle voci; cambio della cartella dati.
- Il controllo dei `.lnk` su percorsi di rete avviene nel thread dell'interfaccia (solo al momento della conversione).
- Le istantanee salvate prima della 0.8 contengono ancora i percorsi delle copie: vengono convertite solo quando si aprono.
- Documento di presentazione da aggiornare alla 0.8.0.
- Richieste n. 13 e 14 (salvataggio a ogni modifica, backup delle sole impostazioni) ora più semplici con `impostazioni.json` a parte.

---

## 2026-12-11 — Prove su Windows delle versioni 0.5–0.7

### Cosa è stato fatto
- L'utente ha provato su Windows le funzioni realizzate dalla 0.5 alla 0.7 (contenitori di collegamenti e "Nuovo collegamento…", contenitori Cartella con ricerca, ordinamento e numero di elementi, carattere personalizzabile, contenitore disegnato col tasto destro, finestre rigenerate): **tutto funziona**.

### Perché
- Le voci dal 10/12 all'11/12 avevano come questione aperta la prova su Windows (qui si compilava solo con un ambiente ridotto). Quelle questioni sono chiuse; restano aperti i limiti noti elencati nelle singole voci.

### File coinvolti
- Nessun file di codice.

### Questioni aperte
- Nessuna nuova.

---

## 2026-12-11 — Documento di presentazione aggiornato alla versione 0.7.0

### Cosa è stato fatto
- `Documentazione/Fence Alternative VB - Presentazione.docx` riscritto per la versione 0.7.0 (13 pagine): tre tipi di contenitore, contenitore disegnato col tasto destro, contenitori di collegamenti con "Nuovo collegamento…", contenitori Cartella (sola visualizzazione, ordinamento, filtro, numero di elementi, ricerca), carattere personalizzabile; tabelle delle Impostazioni (Generale, Contenitori) e di "Configura contenitore" aggiornate; nuova tabella della finestra "Nuovo collegamento"; dati (copie dei collegamenti, programmi nello stato).
- Schermate nuove o rifatte dall'utente in `Documentazione/schermate/`: `desktop`, `menu-contenitore`, `menu-ordina-cartella`, `impostazioni-generale`, `impostazioni-contenitori`, `configura-contenitore`, `nuovo-collegamento`, `cerca`, `disegna-contenitore`. Restano quelle ancora valide (menu del programma, schede Istantanee e Avanzate, "Gestisci istantanee").

### Perché
- Richiesta dell'utente dell'11/12. Stesso file sovrascritto (la versione precedente resta nella storia di git); schermate fatte dall'utente (il controllo del computer non può autorizzare il programma né usare il clic destro sul desktop).

### File coinvolti
- `Documentazione/Fence Alternative VB - Presentazione.docx`, `Documentazione/schermate/*.png`

### Questioni aperte
- Il documento va aggiornato di nuovo quando cambiano funzioni o finestre.

---

## 2026-12-11 — Nuovo contenitore disegnato col tasto destro sul desktop

### Cosa è stato fatto
- Tenendo premuto il tasto destro su un punto vuoto del desktop e trascinando si disegna un rettangolo (semitrasparente, nel colore predefinito dei contenitori; Esc annulla). Al rilascio un piccolo menu chiede il tipo (**Nuovo contenitore di icone del desktop / di collegamenti / di una cartella…**, **Annulla**) e il contenitore nasce in quel rettangolo (con i vincoli di sempre: dentro lo schermo, griglia, dimensione minima).
- Un clic destro senza trascinamento (sotto la soglia di trascinamento di Windows) apre il menu del desktop come sempre: la pressione del tasto destro sui punti vuoti viene trattenuta dall'intercettazione del mouse e, se il mouse non si è mosso, il clic viene rimandato a Windows con `SendInput` (gli eventi rimandati sono riconosciuti dal flag `LLMHF_INJECTED` e passano).
- `Desktop/DoubleClickHook.vb` gestisce ora entrambi i gesti (`DoubleClickEnabled`, `DrawEnabled`; l'intercettazione è attiva se serve almeno uno dei due); nuovo `Desktop/DrawRectangleOverlay.vb`; `SendInput`/`GetAsyncKeyState` in `Native/Win32.vb`; `CreateFence` accetta la dimensione; menu `DrawMenu` in `TrayMenus`.
- Impostazioni, scheda Generale: casella **Crea un contenitore disegnando un rettangolo col tasto destro sul desktop** (`AppSettings.DrawToCreateFence`, attiva).
- Versione invariata (0.7.0), come chiesto.

### Perché
- Richiesta in attesa n. 6, ripresa dall'utente l'11/12. Scelte: menu del tipo al rilascio, funzione attiva con casella per spegnerla, rettangolo troppo piccolo ingrandito alla dimensione minima, versione 0.7.0.
- Clic trattenuto e rimandato: Esplora file apre il menu al rilascio del tasto destro e con il tasto premuto disegna un suo rettangolo di selezione; lasciargli la pressione e togliergli solo il rilascio lo lascerebbe in uno stato incoerente.

### File coinvolti
- `Desktop/DoubleClickHook.vb`, `Desktop/DrawRectangleOverlay.vb` (nuovo), `Native/Win32.vb`
- `Model/Models.vb`, `Fences/FenceManager.vb`
- `UI/TrayMenus.Designer.vb`, `UI/TrayMenus.vb`, `UI/TrayApp.vb`, `UI/SettingsForm.vb`, `UI/SettingsForm.Designer.vb`
- `Localization/it.json`, `Lingue/en.json`, `README.md`, `README.en.md`

### Questioni aperte
- Da provare su Windows: clic destro normale sul desktop (menu, anche con Maiusc), trascinamento su più monitor e con DPI diversi, Esc durante il disegno.
- Se il clic destro rimandato desse problemi con qualche programma, si spegne la funzione nelle Impostazioni.

---

## 2026-12-11 — Versione 0.7.0: nome decrescente e ricerca nei contenitori Cartella, carattere personalizzabile

### Cosa è stato fatto
- **Versione 0.7.0.**
- **Contenitori Cartella, ordinamento "Per nome (decrescente)":** valore 4 di `FolderSort` (dalla Z alla A, cartelle sempre prima dei file), nel menu **Ordina** (con il segno di spunta) e nell'elenco di "Configura contenitore" (ordine dell'elenco: nome, nome decrescente, data recente, data meno recente, tipo).
- **Carattere personalizzabile (tutti i contenitori):** tipo, dimensione e stile (grassetto, corsivo, sottolineato, barrato) del titolo (7–20 pt) e dei nomi delle icone (7–16 pt), scelti con la finestra "Carattere" di Windows dai pulsanti **Carattere del titolo** e **Carattere dei nomi delle icone**, che mostrano la descrizione scritta con il carattere scelto. In "Configura contenitore" sostituiscono il campo della sola dimensione e sono ripristinati da "Ripristina valori predefiniti"; nelle Impostazioni (scheda Contenitori) sono i predefiniti dei nuovi contenitori. Nuova classe `FontSpec`; campi `TitleFontFamily/Size/Style` e `LabelFontFamily/Style` in `FenceData` e i corrispondenti predefiniti in `AppSettings` (la dimensione dei nomi resta `LabelFontSize`/`DefaultLabelFontSize`). La barra del titolo si alza con il carattere (minimo 28 pixel a 96 DPI); un tipo non installato viene sostituito da Segoe UI. Nuova classe `UI/FontChooser`.
- **Contenitori Cartella, ricerca:** lente a destra nel titolo (cliccabile anche con i blocchi; piena quando una ricerca è attiva) che apre la finestra **Cerca** (`UI/SearchForm`): mentre si scrive il contenitore mostra solo i nomi che contengono il testo (nome mostrato o nome del file, senza distinguere maiuscole e minuscole). **Chiudi**/Invio lascia la ricerca attiva, **Cancella ricerca** la toglie, **Annulla**/Esc torna alla ricerca di prima. Scrivere un carattere su un contenitore Cartella selezionato apre la finestra con quel carattere. Il titolo mostra "(N trovati)"; la ricerca vale su tutta la cartella (la lettura ora conserva tutti gli elementi che passano il filtro) e il numero massimo di elementi si applica dopo. La ricerca non viene salvata.
- README e documentazione in DECISIONI aggiornati; `FenceAlternativeVB.vbproj.user` (locale) con `SearchForm`.

### Perché
- Richieste dell'utente dell'11/12 (la terza riprende la richiesta in attesa n. 5). Scelte dell'utente: ricerca con **lente che apre una finestra** (scartati il campo disegnato nel titolo e una casella sovrapposta); per il resto come consigliato: un tasto premuto apre la ricerca, ricerca non salvata, ricerca e nome decrescente solo per i contenitori Cartella, finestra "Carattere" di Windows (scartati controlli dedicati), titolo 7–20 pt con barra più alta, versione 0.7.0.
- Una casella di testo vera non si può mettere nel titolo: i contenitori sono finestre a trasparenza per pixel disegnate da un'immagine, in cui i controlli di Windows non compaiono.
- I campi del carattere hanno come valori iniziali l'aspetto delle versioni precedenti, così contenitori, impostazioni e istantanee già salvati non cambiano.

### File coinvolti
- `FenceAlternativeVB.vbproj`, `UI/AboutForm.vb`, `UI/AboutForm.Designer.vb` (versione)
- `Model/Models.vb`, `Fences/Fence.vb`, `Fences/FolderItems.vb`, `Fences/FenceManager.vb`, `Fences/IFenceHost.vb`, `Fences/FenceWindow.vb`, `Native/Win32.vb`
- `UI/FontChooser.vb`, `UI/SearchForm.vb`, `UI/SearchForm.Designer.vb` (nuovi), `UI/FenceSettingsForm.*`, `UI/SettingsForm.*`, `UI/TrayMenus.*`, `UI/TrayApp.vb`
- `Localization/it.json`, `Lingue/en.json`, `README.md`, `README.en.md`

### Questioni aperte
- Da provare su Windows: le finestre rigenerate (Impostazioni, Configura contenitore), la finestra "Carattere", caratteri grandi nel titolo, la ricerca con molti file e con cartelle di rete.
- L'altezza delle righe dei nomi è calcolata dalla dimensione del carattere (non dal tipo): con tipi molto alti il testo potrebbe essere un po' stretto.
- Ricerca e nome decrescente solo nei contenitori Cartella; estendibili agli altri tipi se servirà.

---

## 2026-12-10 — Numero di elementi dei contenitori Cartella configurabile

### Cosa è stato fatto
- Il numero massimo di elementi mostrati da un contenitore Cartella (prima fisso a 500) si imposta:
  - per ogni contenitore, in **Configura contenitore → Cartella → Elementi mostrati**; cambiandolo la cartella viene riletta;
  - come valore predefinito dei nuovi contenitori Cartella, in **Impostazioni → Contenitori → Elementi mostrati nei contenitori Cartella**.
- Valori da 10 a 2000, a passi di 10; predefinito 500. I contenitori Cartella creati prima (senza il campo) valgono 500.
- Nuove proprietà `AppSettings.DefaultFolderMaxItems`, `FenceData.FolderMaxItems`, `Fence.FolderMaxItems`; in `FolderItems` le costanti `DefaultMaxItems`, `MinMaxItems`, `MaxMaxItems` e `ClampMaxItems`.

### Perché
- Richiesta dell'utente del 10/12, con le scelte consigliate: il valore delle Impostazioni viene copiato nel contenitore alla creazione (come colori, opacità, testo e larghezza adattata), quindi cambiarlo non tocca i contenitori esistenti; massimo 2000 perché oltre il contenitore diventa lento da disegnare e da scorrere.
- Scartata l'opzione "usa il valore del programma" per ogni contenitore: comportamento diverso da tutte le altre impostazioni predefinite.

### File coinvolti
- `Model/Models.vb`, `Fences/Fence.vb`, `Fences/FolderItems.vb`, `Fences/FenceManager.vb`
- `UI/FenceSettingsForm.vb`, `UI/FenceSettingsForm.Designer.vb`, `UI/SettingsForm.vb`, `UI/SettingsForm.Designer.vb`, `UI/TrayApp.vb`
- `Localization/it.json`, `Lingue/en.json`, `README.md`, `README.en.md`

### Questioni aperte
- Da provare su Windows la disposizione delle due finestre con la nuova riga.

---

## 2026-12-10 — Versione 0.6.0: contenitore Cartella (sola visualizzazione)

### Cosa è stato fatto
- **Versione 0.6.0.**
- Nuovo tipo **Cartella** (`FenceKind.Folder`): il contenitore mostra il contenuto di una cartella locale o di rete. Si crea da **Nuovo contenitore ▸ Cartella…** (menu del programma e del contenitore) o dalla voce **Nuovo contenitore di una cartella…** del menu del desktop (comando `nuovo-contenitore-cartella`); il titolo predefinito è il nome della cartella; nel titolo compare una piccola cartella.
- **Sola visualizzazione:** si aprono gli elementi (le sottocartelle in Esplora file) e si copiano (Ctrl+C, trascinamento fuori come copia o collegamento, trascinamento su un contenitore di collegamenti come riferimento). Niente trascinamento dentro, Canc, Rinomina del file, Taglia, Incolla, Crea collegamento (tolti dal menu di Windows); niente "Togli dal contenitore" né "Congela il contenuto" (nascosto). "Rinomina" e "Cambia icona…" cambiano solo nome e icona mostrati, come negli altri contenitori.
- **Lettura** (`Fences/FolderItems.vb`) in background: esclusi file nascosti e di sistema, filtro sui nomi (`*.pdf; *.docx`, separati da `;` o `,`), cartelle prima dei file, ordinamento per nome, data di creazione (dal più o dal meno recente) o tipo; al massimo 500 elementi, con "(500 di N)" nel titolo. Gli elementi non sono salvati in `stato.json` (solo cartella, ordinamento e filtro).
- **Aggiornamento:** `FileSystemWatcher` sulla cartella (modifiche raggruppate in 0,7 s) e nuova lettura ogni 30 secondi; cartella non raggiungibile: avviso nel contenitore e nuovo tentativo al controllo successivo.
- **Configura contenitore:** sezione "Cartella" con cartella (**Sfoglia…**), ordinamento e filtro; il desktop (dell'utente o comune) non è ammesso come cartella.
- **Menu Ordina:** per i contenitori Cartella imposta l'ordinamento salvato (con il segno di spunta) e ha anche **Per tipo**.
- Nel codice, i controlli dei contenitori di collegamenti sono passati da `Not IsDesktop` a `IsLinks` (nuove proprietà `Fence.IsLinks` e `Fence.IsFolder`).

### Perché
- Richiesta dell'utente del 10/12 (richiesta in attesa n. 2, prima parte). Scelte dell'utente: **sola visualizzazione** (scartata la gestione dei file come in Esplora file); per il resto come consigliato: sottocartelle aperte in Esplora file, ordinamento automatico senza riordino a mano, file nascosti e di sistema esclusi, filtro facoltativo, massimo 500 elementi, desktop non ammesso, nomi e icone personalizzabili, versione 0.6.0.
- Lettura in background e icone dalla cache: una cartella di rete non deve bloccare il programma.

### File coinvolti
- `FenceAlternativeVB.vbproj`, `UI/AboutForm.vb`, `UI/AboutForm.Designer.vb` (versione)
- `Model/Models.vb`, `Fences/Fence.vb`, `Fences/FolderItems.vb` (nuovo), `Fences/FenceManager.vb`, `Fences/IFenceHost.vb`, `Fences/FenceWindow.vb`
- `UI/FenceSettingsForm.vb`, `UI/FenceSettingsForm.Designer.vb`, `UI/TrayMenus.Designer.vb`, `UI/TrayMenus.vb`, `UI/TrayApp.vb`, `Util/CommandRelay.vb`, `Util/DesktopContextMenu.vb`
- `Localization/it.json`, `Lingue/en.json`, `README.md`, `README.en.md`

### Questioni aperte
- Da provare su Windows: cartelle locali e di rete, aggiornamento automatico, cartella che diventa non raggiungibile, menu del desktop.
- Sottocartelle: per ora si aprono in Esplora file; navigazione dentro il contenitore (con "indietro") possibile in seguito.
- Icone di una cartella di rete: lette dalla shell la prima volta (poi dalla cache); se la rete cade proprio in quel momento il disegno può rallentare.
- Il filtro vale anche per i nomi delle sottocartelle (con `*.pdf` le sottocartelle non compaiono).
- Il documento di presentazione non descrive ancora i nuovi tipi di contenitore.

---

## 2026-12-10 — Programmi e file nei contenitori di collegamenti ("Nuovo collegamento…")

### Cosa è stato fatto
- Nuova finestra **Nuovo collegamento / Modifica collegamento** (`UI/LinkItemForm`, modificabile con l'editor grafico): tipo (Programma o File), percorso con **Sfoglia…**, parametri, cartella di lavoro, finestra all'avvio (normale, ridotta a icona, ingrandita), nome mostrato, icona (da file di icone, da immagine, predefinita) con anteprima. Percorso vuoto rifiutato; percorso locale inesistente salvabile dopo conferma (quelli di rete non vengono controllati per non bloccare).
- **Programmi:** nuovo `ProgramLink` (percorso, parametri, cartella di lavoro, finestra, nome) salvato in `LayoutData.Programs` (quindi in `stato.json` e nelle istantanee, incluse quelle esportate); negli elementi del contenitore compare l'identificatore `programma:<guid>`. Aprendolo il programma parte con `UseShellExecute` (variabili d'ambiente espanse; cartella di lavoro vuota = cartella dell'eseguibile). Icona e verifica di raggiungibilità usano l'eseguibile. Niente menu di Windows (solo le voci del programma, con **Modifica collegamento…** in cima) e niente trascinamento fuori: il trascinamento usa dati interni, riconosciuti solo dai contenitori (riordino e spostamento fra contenitori di collegamenti). Salvando, restano solo i programmi ancora presenti in qualche contenitore.
- **File:** riferimento al percorso, come il trascinamento (i `.lnk`/`.url` vengono copiati come già avviene); nome e icona scelti diventano nome e icona personalizzati.
- Menu del contenitore: **Nuovo collegamento…** (visibile solo nei contenitori di collegamenti, disattivato se congelato).
- "Rinomina" mostra come nome originale quello del programma o quello ricavato dal percorso senza accedere al file (prima, per un elemento di rete non raggiungibile, poteva bloccare).
- `FenceAlternativeVB.vbproj.user` (file locale, fuori dal repository): aggiunto `LinkItemForm` come finestra per l'editor grafico.

### Perché
- Richiesta dell'utente del 10/12. Scelta dell'utente: programmi salvati in `stato.json` (scartata la proposta di file `.lnk` nella cartella `Collegamenti`). Per il resto "come previsto": solo nei contenitori di collegamenti; file come riferimento al percorso; icona scelta nella finestra con il meccanismo delle icone personalizzate; opzioni cartella di lavoro e finestra, "Esegui come amministratore" rinviato.
- Identificatore `programma:<guid>` nella stessa lista degli elementi invece di un nuovo tipo di elemento: ordinamento, nomi e icone personalizzati, selezione, istantanee e spostamenti fra contenitori funzionano senza cambiare il resto del codice, che tratta gli elementi come stringhe.

### File coinvolti
- `Model/Models.vb` (`ProgramLink`, `LayoutData.Programs`), `Model/Storage.vb` (impronta della disposizione)
- `Fences/FenceManager.vb`, `Fences/LinkItems.vb`, `Fences/IFenceHost.vb`, `Fences/FenceWindow.vb`
- `UI/LinkItemForm.vb`, `UI/LinkItemForm.Designer.vb` (nuovi), `UI/TrayMenus.Designer.vb`, `UI/TrayMenus.vb`, `UI/TrayApp.vb`
- `Localization/it.json`, `Lingue/en.json`, `README.md`, `README.en.md`

### Questioni aperte
- Da provare su Windows: avvio con parametri e cartella di lavoro, programmi su percorsi di rete, finestra nell'editor grafico.
- "Esegui come amministratore" per i programmi: rinviato.
- I programmi non si possono trascinare fuori dal contenitore (sul desktop o in una cartella).
- Un file aggiunto con "Nuovo collegamento…" non si modifica con "Modifica collegamento…" (si toglie e si aggiunge di nuovo; nome e icona si cambiano con Rinomina e Cambia icona).

---

## 2026-12-10 — Versione 0.5.0: tipi di contenitore e contenitore di collegamenti

### Cosa è stato fatto
- **Versione 0.5.0** (`FenceAlternativeVB.vbproj`, testo di prova in `AboutForm`).
- **Tipi di contenitore:** nuovo `FenceKind` (`Desktop` = 0, `Links` = 1) in `FenceData` e `Fence` (`Kind`, `IsDesktop`). I contenitori e le istantanee salvati prima valgono `Desktop`. In `FenceManager` tutte le parti legate al desktop (attributo "nascosto", `ApplyMembership`, controllo periodico, trascinamento con `BringToDesktop`, Canc nel Cestino, ricomparsa alla chiusura, nuovi file, permesso del desktop comune) valgono solo per i contenitori `Desktop`; `IsMember` considera solo quelli.
- **Contenitore di collegamenti** (`Links`):
  - creazione da **Nuovo contenitore ▸ Icone del desktop / Collegamenti** (menu del programma e del contenitore) e dalla nuova voce **Nuovo contenitore di collegamenti** del menu del desktop (comando `nuovo-contenitore-collegamenti`); titolo predefinito "Collegamenti N"; freccia da collegamento nel titolo;
  - trascinando dentro si aggiunge un riferimento (effetto "collegamento"); i `.lnk`/`.url` sono copiati in `Collegamenti` (nuova classe `LinkItems`); dal desktop l'icona resta visibile; fra contenitori di collegamenti il riferimento si sposta; da un contenitore del desktop si aggiunge un riferimento e il file resta nel suo contenitore; verso un contenitore del desktop entrano solo elementi che stanno già sul desktop;
  - Canc / "Togli dal contenitore" tolgono il riferimento; Elimina, Rinomina e Taglia tolti dal menu di Windows, Ctrl+X disattivato; "Rinomina" cambia il nome mostrato come negli altri contenitori;
  - trascinamento fuori solo copia o collegamento, l'elemento resta;
  - elementi non raggiungibili: restano, icona e nome sbiaditi, messaggio all'apertura, menu con le sole voci del programma; icona generica e nome dal percorso finché un percorso di rete non è verificato (nessun blocco dell'interfaccia); controllo ogni 30 s, la rete in background;
  - nomi e icone personalizzati conservati anche per elementi non raggiungibili;
  - copie salvate con un'altra cartella dati (modalità portatile, altro PC) ricollegate per nome alla cartella `Collegamenti` attuale;
  - "Configura contenitore" mostra il tipo nel titolo della finestra e nasconde "Ricevi i nuovi file del desktop"; le Impostazioni elencano solo i contenitori del desktop per i nuovi file; conferma di eliminazione con testo dedicato.
- README (italiano e inglese): nuova sezione sui contenitori di collegamenti, menu del desktop, cartella `Collegamenti`.

### Perché
- Richiesta dell'utente del 10/12 (richiesta in attesa n. 2, seconda parte). Scelte confermate dall'utente ("come consigliato"): elementi salvati in modo misto (percorso per file e cartelle, copia per `.lnk`/`.url`); icone del desktop lasciate visibili; trascinamento fuori senza spostamento; stesso elemento in più contenitori; tipo fisso alla creazione.
- Controllo `IsDesktop` nei punti legati al desktop invece di una gerarchia di classi: più semplice e coerente con il codice attuale; da rivedere se i tipi aumentano (contenitore di una cartella).
- Alternative scartate: solo percorso (un `.lnk` del desktop si romperebbe eliminandolo), copia `.lnk` di tutto (più file da gestire senza vantaggi per file e cartelle normali), rimozione automatica degli elementi mancanti (una cartella di rete sparirebbe per una disconnessione momentanea).

### File coinvolti
- `FenceAlternativeVB.vbproj`, `UI/AboutForm.vb`, `UI/AboutForm.Designer.vb` (versione)
- `Model/Models.vb`, `Fences/Fence.vb` (tipi)
- `Fences/FenceManager.vb`, `Fences/FenceWindow.vb`, `Fences/IFenceHost.vb`, `Fences/LinkItems.vb` (nuovo), `Shell/ShellItems.vb`, `Shell/ShellContextMenu.vb`, `Native/ShellInterop.vb`, `Util/Log.vb` (`AppPaths.LinksDir`)
- `UI/TrayMenus.Designer.vb`, `UI/TrayMenus.vb`, `UI/TrayApp.vb`, `UI/FenceSettingsForm.vb`, `UI/SettingsForm.vb`, `Util/CommandRelay.vb`, `Util/DesktopContextMenu.vb`
- `Localization/it.json`, `Lingue/en.json`, `README.md`, `README.en.md`

### Questioni aperte
- Da provare su Windows (qui compilato solo con l'ambiente ridotto): trascinamenti fra i due tipi, elementi di rete non raggiungibili, menu del desktop con la nuova voce.
- Gli elementi non raggiungibili non si possono trascinare (né riordinare a mano): si possono togliere o ordinare con "Ordina".
- Esportando un'istantanea le copie dei collegamenti non vengono incluse: su un altro PC i collegamenti copiati risultano non raggiungibili.
- Lo stesso `.lnk` trascinato due volte produce due copie ("nome (2)").
- Il documento di presentazione (`Documentazione/`) non descrive ancora i contenitori di collegamenti.
- Prossimo passo della richiesta n. 2: contenitore che mostra il contenuto di una cartella (nuovo valore di `FenceKind`).

---

## 2026-12-09 — Documento di presentazione del programma

### Cosa è stato fatto
- Nuovo documento Word `Documentazione/Fence Alternative VB - Presentazione.docx` (10 pagine, solo italiano, per l'utente finale): presentazione e funzionamento, funzionalità, come impostare i parametri (tabelle con descrizione e valore predefinito per le quattro schede delle Impostazioni e per "Configura contenitore"), dove sono i dati.
- Schermate fatte dall'utente con la versione aggiornata, in `Documentazione/schermate/` (stessi nomi usati nel documento).

### Perché
- Richiesta dell'utente. Scelte: schermate vere (non disegni), destinatario utente finale, solo italiano, documento nel repository.
- Schermate fatte dall'utente e non da Claude: il controllo del computer non poteva ottenere il permesso sul programma (non è un'applicazione installata) e sul desktop permette solo il clic sinistro, quindi niente menu del clic destro.

### File coinvolti
- `Documentazione/Fence Alternative VB - Presentazione.docx`, `Documentazione/schermate/*.png`

### Questioni aperte
- Il documento va aggiornato quando cambiano funzioni o finestre (in particolare quando si realizzano le richieste in attesa).
- `README.md` descrive ancora le voci di menu precedenti a "Configura contenitore…" (Colori, Opacità dello sfondo nel menu del contenitore): da allineare.
- Visto nelle schermate: la copia automatica prima del ripristino ("Automatica – prima del ripristino") compare come tipo "Manuale" in "Gestisci istantanee" e quindi non rientra nel filtro "Solo automatiche"; l'anteprima di quella schermata è in gran parte nera. Da verificare. **14/12: anteprima nera non riprodotta (verifica dell'utente); tipo "Manuale" confermato e corretto nella 0.11.2.**

---

## 2026-12-09 — Configurazione: etichette dei colori, opacità rapida, ripristino; "Gestisci istantanee" rivista; git

### Cosa è stato fatto
- **Configura contenitore:** i tre colori sono in una griglia con l'etichetta a sinistra ("Sfondo:", "Testo del titolo:", "Testo delle icone:"); il pulsante dello sfondo dice "Cambia…", quelli dei testi mostrano "Testo di esempio" nel colore scelto sullo sfondo del contenitore. Accanto al campo dell'opacità, pulsanti 15, 25, 35, 50, 65, 80, 100 che impostano il valore con un clic. Due pulsanti di ripristino: "Ripristina i colori predefiniti" (come prima) e il nuovo "Ripristina valori predefiniti" (colori, opacità, dimensione del testo e larghezza adattata, dai predefiniti delle Impostazioni). Le modifiche si vedono solo con Applica/OK.
- **Impostazioni del programma, scheda Contenitori:** stessa griglia dei colori con etichette e stessi pulsanti di opacità rapida. Finestra un po' più grande (624×493).
- **Gestisci istantanee:** comandi (Salva quella attuale…, Ripristina, Rinomina…, Elimina, Esporta…, Importa…), filtro "Mostra:" (Tutte / Solo automatiche / Solo manuali) e Chiudi in una barra in alto che va a capo se la finestra è stretta; sotto, elenco e anteprima separati da un divisore trascinabile (`SplitContainer`, l'elenco mantiene la larghezza quando si allarga la finestra, così cresce l'anteprima). L'anteprima carica l'immagine a piena risoluzione (senza bloccare il file) e la adatta in Zoom. Cambiando filtro la selezione resta se l'istantanea è ancora visibile.
- La finestra ricorda dimensioni, larghezza dell'elenco e filtro: nuove proprietà `SnapshotsWindowWidth`, `SnapshotsWindowHeight`, `SnapshotsListWidth` (pixel a 96 DPI, 0 = predefinite) e `SnapshotsFilter` in `AppSettings` (`stato.json`), salvate alla chiusura della finestra. Al riavvio le dimensioni sono limitate all'area di lavoro del monitor e la finestra è ricentrata.
- **Git:** repository locale creato con il commit iniziale; da ora un commit per ogni modifica approvata. Nessun push verso server (richiesta esplicita dell'utente).

### Perché
- Richieste dell'utente del 9/12. Scelte confermate: due pulsanti di ripristino distinti; la finestra delle istantanee ricorda le impostazioni.
- Etichette fuori dai pulsanti: il testo dentro i pulsanti dei testi deve mostrare il colore, quindi non poteva anche dire a cosa si riferisce.
- Pulsanti di opacità anziché un menu a tendina: un solo clic, valori sempre visibili. Scartato: cursore (`TrackBar`), meno preciso e più ingombrante.
- Immagine a piena risoluzione: con l'anteprima ridimensionabile la vecchia copia ridotta (2× la larghezza iniziale) diventava sgranata. Costo: memoria proporzionale all'immagine (una sola alla volta).
- Dimensioni salvate a 96 DPI: restano corrette spostando la finestra su monitor con DPI diversi.

### File coinvolti
- `UI/FenceSettingsForm.vb`, `UI/FenceSettingsForm.Designer.vb`
- `UI/SettingsForm.vb`, `UI/SettingsForm.Designer.vb`
- `UI/SnapshotsForm.vb`, `UI/SnapshotsForm.Designer.vb` (riscritto: `snapshotList` dentro `splitContainer.Panel1`, `previewHost` e `openImageButton` in `Panel2`, comandi in `commandsPanel`)
- `UI/TrayApp.vb` (passa le impostazioni alla finestra e salva alla chiusura), `Model/Models.vb`
- `Localization/it.json`, `Lingue/en.json` (chiavi `fenceSettings.colorBackground/colorTitle/colorLabels/change/sample/resetAll`, `snapshots.filter/filterAll/filterAuto/filterManual`)
- `.gitignore`

### Questioni aperte
- Verificare in Visual Studio la disposizione delle due finestre di configurazione e della barra in alto delle istantanee (con lingua inglese i testi sono più lunghi).
- Lo stato massimizzato della finestra delle istantanee non viene ricordato (solo le dimensioni normali).

---

## 2026-12-09 — Cursore del mouse nei contenitori

### Cosa è stato fatto
- Il contenitore sceglie da sé il cursore (messaggio `WM_SETCURSOR`, nuovo `FenceWindow.CursorFor`): frecce di ridimensionamento sui bordi e agli angoli ridimensionabili, freccia normale sulla barra del titolo e all'interno. Nuova costante `WM_SETCURSOR` in `Win32`.

### Perché
- Problema segnalato dall'utente: entrando nel contenitore dal bordo sinistro o da quello inferiore restavano le frecce di ridimensionamento, anche selezionando e spostando le icone. Causa: la gestione predefinita di `WM_SETCURSOR` chiede prima alla finestra madre (`SHELLDLL_DefView` di Esplora file), che nella parte interna non rimette la freccia normale; durante la selezione e il trascinamento il mouse è catturato e il cursore non viene più aggiornato.
- Con i blocchi (generale o del contenitore) i bordi non sono ridimensionabili e il cursore resta la freccia normale, come la zona calcolata da `NcHitTest`.

### File coinvolti
- `Fences\FenceWindow.vb`, `Native\Win32.vb`, `DECISIONI.md`.

### Verifica fatta
- Compilazione senza errori nel codice nuovo. Da provare su Windows: entrare nel contenitore da ogni bordo, selezionare e trascinare icone, ridimensionare dai bordi e dagli angoli.

---

## 2026-12-09 — Configurazione del singolo contenitore, larghezza adattata, testo, schermo, schede, ordinamento per data

### Cosa è stato fatto
1. **Contenitori sempre dentro lo schermo.** Il calcolo di posizione e dimensione è ora tutto in `Fence.Constrain` (sostituisce `AlignToGrid`): area di lavoro del monitor, griglia, larghezza adattata, dimensione minima. Si applica durante il trascinamento e il ridimensionamento (`FenceWindow.ConstrainBounds`, ex `SnapToGrid`, anche con la griglia disattivata), a fine trascinamento (`CommitBounds`) e all'avvio, nei ripristini e ai cambi di monitor (`ReanchorToMonitor`). Spostando, il monitor è quello sotto il mouse (così si può passare da un monitor all'altro); ridimensionando, quello in cui si trova il contenitore.
2. **"Impostazioni del programma…"** nel menu del contenitore: apre la stessa finestra delle Impostazioni.
3. **Larghezza adattata alle icone**, per contenitore (`FenceData.FitWidth`) con predefinito nelle Impostazioni (`AppSettings.DefaultFitWidth`, spento): la larghezza è sempre quella di un numero intero di colonne (margini e posto della barra di scorrimento compresi); ridimensionando scatta alla colonna più vicina. Si ricalcola quando cambiano dimensione delle icone del desktop, testo o scala dello schermo, anche con "Blocca dimensione" (il blocco riguarda il mouse). Misure delle celle in un solo punto: `Fence.CellWidthAt`, `HorizontalChromeAt`, `LineHeightAt` (usate anche da `FenceWindow`). Il gestore copia la dimensione delle icone del desktop in `Fence.DesktopIconSize`.
4. **Dimensione del testo dei nomi delle icone**, per contenitore (`FenceData.LabelFontSize`, 7–16 punti) con predefinito (`AppSettings.DefaultLabelFontSize`, 9 come prima). Cambia il disegno e l'altezza delle celle. I contenitori salvati prima valgono 9.
5. **Finestra "Configura contenitore…"** (`UI\FenceSettingsForm.vb` + `.Designer.vb`): titolo, colori (con ripristino ai predefiniti), opacità, testo, larghezza adattata, resta visibile, riceve i nuovi file, congela, blocca posizione, blocca dimensione. Pulsanti OK, Annulla, Applica (applica e lascia la finestra aperta); le scelte le applica `TrayApp.ApplyFenceSettings`. Congelando nella finestra si spuntano anche i due blocchi, togliendo il congelamento tornano come prima (stessa regola del menu).
   - Menu del contenitore (`TrayMenus`) ridotto a: Configura contenitore…, Ordina ▸, Congela il contenuto, Blocca posizione, Blocca dimensione, Impostazioni del programma…, Nuovo contenitore, Elimina contenitore. Tolte: Rinomina, Colori, Opacità, Resta visibile, Ricevi i nuovi file (ora nella finestra). I blocchi restano anche nel menu (richiesta dell'utente).
6. **Impostazioni generali in 4 schede** (`TabControl` in `SettingsForm`): Generale (lingua, avvio con Windows, icona accanto all'orologio, menu del desktop, doppio clic, icone libere all'avvio); Contenitori (nuovi file, griglia, valori predefiniti dei nuovi contenitori: colori, opacità, testo, larghezza adattata); Istantanee (salvataggi automatici); Avanzate ("Elementi nascosti", cartella dati portatile).
7. **Ordinamento per data di creazione** (`FenceManager.SortFenceByCreation`), dal più recente o dal meno recente; a parità di data, per nome. Data di creazione del file o della cartella sul desktop (per i collegamenti, quella del collegamento). Come per il nome, è un ordinamento fatto una volta.

### Perché
- Richieste dell'utente (elenco del 9/12), con le scelte proposte e approvate:
  - con la larghezza adattata la larghezza la decidono le colonne e non la griglia (l'angolo resta sulla griglia, l'altezza segue l'opzione "dimensioni a multipli");
  - con poche icone il contenitore non si stringe da solo (eviterebbe salti di larghezza a ogni icona aggiunta o tolta);
  - "Rinomina…" tolta dal menu: resta il doppio clic sul titolo e il campo nella finestra;
  - ordinamento per data in entrambi i versi.
- Un'unica funzione per tutti i vincoli, perché griglia, schermo e larghezza adattata devono dare lo stesso risultato durante il trascinamento e a ogni ricalcolo.

### File coinvolti
- `Model\Models.vb`, `Fences\Fence.vb`, `Fences\FenceWindow.vb`, `Fences\FenceManager.vb`, `UI\TrayApp.vb`, `UI\TrayMenus.vb`, `UI\TrayMenus.Designer.vb`, `UI\SettingsForm.vb`, `UI\SettingsForm.Designer.vb`, nuovi `UI\FenceSettingsForm.vb` e `UI\FenceSettingsForm.Designer.vb`, `FenceAlternativeVB.vbproj.user`, `Localization\it.json`, `Lingue\en.json`, `DECISIONI.md`.
- Testi nuovi: `fence.configure`, `fence.sort`, `fence.sortName`, `fence.sortDateNewest`, `fence.sortDateOldest`, `fence.programSettings`, `fenceSettings.*`, `settings.tab*`, `settings.newFencesHeader`.

### Verifica fatta
- Compilazione con il compilatore VB di .NET 8 e le stesse opzioni del progetto: nessun errore nel codice nuovo (restano i 3 errori noti di quell'ambiente); compila anche con gli `Imports` globali.
- Da provare su Windows: trascinare un contenitore verso i bordi e su un altro monitor; ridimensionare con e senza larghezza adattata; cambiare testo e opzioni dalla finestra (anche con Applica); le 4 schede delle Impostazioni; ordinamento per data; apertura delle finestre nuove e modificate nell'editor grafico.

### Questioni aperte
- I file `SettingsForm.resx` e `TrayMenus.resx` creati da Visual Studio sono rimasti: non contengono nulla che il codice usi.
- Chiusa la questione aperta della voce "Griglia di allineamento" (contenitori in parte fuori dallo schermo durante il trascinamento).

---

## 2026-11-30 — Griglia di allineamento dei contenitori

### Cosa è stato fatto
- Nuove impostazioni in `AppSettings` (salvate in `stato.json`):
  - `GridSize` (intero, predefinito **20**, da 0 a 200; **0 = griglia disattivata**): passo della griglia in pixel a 96 DPI, scalato con il DPI del monitor (20 a 150% = 30 pixel).
  - `GridSnapSize` (predefinito spento): anche larghezza e altezza a multipli del passo (mai sotto la dimensione minima del contenitore).
- **Regola:** l'angolo in alto a sinistra di ogni contenitore sta sempre su un punto della griglia; i punti partono dall'angolo in alto a sinistra di ogni monitor (la stessa origine usata per salvare le posizioni).
- Calcolo in un solo punto: `Fence.AlignToGrid` (con `SnapAxis` per ciascuna direzione). Il gestore copia le impostazioni in `Fence.GridSize` / `Fence.GridSnapSize` all'avvio e quando cambiano.
- Dove si applica:
  - **mentre si trascina o ridimensiona** (`FenceWindow`, messaggio `WM_WINDOWPOSCHANGING`, nuovo metodo `SnapToGrid`): il contenitore scatta di punto in punto; ridimensionando dal bordo sinistro o superiore quel bordo segue la griglia e quello opposto resta fermo;
  - **a fine trascinamento** (`Fence.CommitBounds`) e **all'avvio, nei ripristini, al cambio dei monitor e alla creazione** (`Fence.ReanchorToMonitor`): qui si scelgono solo punti con il contenitore dentro l'area di lavoro (se il punto più vicino cade sotto la barra delle applicazioni, si usa il più vicino all'interno);
  - **cambiando la griglia nelle Impostazioni** (`FenceManager.SetGrid`): tutti i contenitori si riallineano subito e le icone rimaste coperte vengono spostate.
- Impostazioni: nuova riga "Griglia dei contenitori (pixel, 0 = disattivata)" e casella "Anche la dimensione dei contenitori a multipli della griglia", aggiunte in `SettingsForm.Designer.vb` dopo l'opacità; testi `settings.gridSize` e `settings.gridSnapSize` in `it.json` ed `en.json`.

### Perché
- Richiesta dell'utente: contenitori sempre allineati a una griglia configurabile, con un'opzione per avere anche le dimensioni a multipli.
- Griglia scalata con il DPI e predefinita a 20 (scelte dell'utente): stessa grandezza a vista su monitor con scale diverse, come le altre misure dei contenitori. Alternativa scartata: pixel fissi.
- Origine nell'angolo del monitor invece che dell'area di lavoro: è l'origine delle posizioni salvate, e non cambia se si sposta o ridimensiona la barra delle applicazioni.

### Effetto sulle disposizioni esistenti
- Al primo avvio con questa versione i contenitori già presenti si spostano di pochi pixel per allinearsi alla griglia (e la disposizione allineata viene salvata). Anche le istantanee ripristinate si allineano alla griglia in uso; i file delle istantanee non vengono modificati.

### File coinvolti
- `Model\Models.vb`, `Fences\Fence.vb`, `Fences\FenceWindow.vb`, `Fences\FenceManager.vb`, `UI\SettingsForm.vb`, `UI\SettingsForm.Designer.vb`, `UI\TrayApp.vb`, `Localization\it.json`, `Lingue\en.json`, `DECISIONI.md`.

### Verifica fatta
- Compilazione con il compilatore VB di .NET 8 e le stesse opzioni del progetto: nessun errore nel codice nuovo (restano i 3 errori noti di quell'ambiente). Da provare su Windows: trascinamento e ridimensionamento con la griglia, cambio del valore nelle Impostazioni, griglia a 0, opzione delle dimensioni, monitor con scale diverse.

### Questioni aperte
- Durante il trascinamento il contenitore può ancora uscire in parte dallo schermo, come prima; viene riportato dentro (su un punto della griglia) solo al successivo avvio o cambio dei monitor.

---

## 2026-11-30 — Finestre e menu modificabili con l'editor grafico di Visual Studio

### Cosa è stato fatto
- Le 5 finestre, prima tutte in `UI\Dialogs.vb` e costruite nel costruttore, ora hanno ognuna due file, nello schema di Visual Studio: `InputDialog`, `ShowHiddenDialog`, `SettingsForm`, `SnapshotsForm`, `AboutForm` (`.vb` + `.Designer.vb`). `Dialogs.vb` è stato eliminato.
  - **`.Designer.vb`** (`InitializeComponent`): controlli, pannelli, dimensioni, margini, pulsanti, colonne. Controlli come campi `Friend WithEvents`, eventi collegati con `Handles` nel file `.vb`.
  - **`.vb`**: il costruttore chiama `InitializeComponent()` e poi `ApplyTexts()` (testi nella lingua scelta con `L.T`) e la parte che dipende dai dati (elenco lingue, contenitori, istantanee, versione, colori delle impostazioni, icona).
- **Menu dell'icona vicino all'orologio** (principale e del contenitore): nuovi file `UI\TrayMenus.vb` + `TrayMenus.Designer.vb`, una finestra che non viene mai mostrata e che contiene solo i due `ContextMenuStrip` (`TrayMenu`, `FenceMenu`) con tutte le voci. `TrayApp` collega le voci ai comandi (`WireMainMenu`, `WireFenceMenu`, una volta sola all'avvio) e al cambio di lingua chiama `_menus.ApplyTexts()` invece di ricostruire i menu. Restano create nel codice solo le voci che cambiano: sottomenu Lingua e Ripristina istantanea.
- Anteprima dell'istantanea: l'etichetta "Seleziona un'istantanea…" non sta più dentro la `PictureBox` (l'editor grafico non lo permette) ma insieme a lei in un pannello (`previewHost`) con bordo e sfondo; l'aspetto è lo stesso.
- `FenceAlternativeVB.vbproj.user`: le 6 finestre segnate come `Form`, così Visual Studio le apre con l'editor grafico.

### Perché
- Richiesta dell'utente: modificare finestre e menu con l'editor grafico.
- **Testi con `ApplyTexts()` e i file JSON** (scelta dell'utente) invece della localizzazione di Visual Studio (`Localizable` e un `.resx` per lingua): le lingue restano un solo sistema e continuano a funzionare i file in `Lingue\`. L'editor non sa interpretare `L.T(...)` dentro `InitializeComponent`, quindi lì ci sono testi italiani di prova.
- **Menu in una finestra mai mostrata** invece di un componente: solo sulla superficie di una finestra Visual Studio permette di modificare i menu "a vista" (voci, ordine, separatori); in un componente si potrebbe solo dall'elenco delle proprietà. La finestra non viene creata in Windows (nessun handle), quindi non costa nulla.

### Differenza di comportamento (voluta)
- Le dimensioni fisse impostate nell'editor (larghezza della casella di testo, delle caselle a discesa, dei pulsanti delle istantanee, dell'anteprima…) ora si adattano alla scala dello schermo (`AutoScaleDimensions` = 96 DPI con `AutoScaleMode.Dpi`); prima restavano in pixel e a 150% risultavano più piccole del testo.

### File coinvolti
- Nuovi: `UI\InputDialog.vb`, `UI\InputDialog.Designer.vb`, `UI\ShowHiddenDialog.vb`, `UI\ShowHiddenDialog.Designer.vb`, `UI\SettingsForm.vb`, `UI\SettingsForm.Designer.vb`, `UI\SnapshotsForm.vb`, `UI\SnapshotsForm.Designer.vb`, `UI\AboutForm.vb`, `UI\AboutForm.Designer.vb`, `UI\TrayMenus.vb`, `UI\TrayMenus.Designer.vb`.
- Modificati: `UI\TrayApp.vb`, `FenceAlternativeVB.vbproj.user`, `DECISIONI.md`. Eliminato: `UI\Dialogs.vb`.

### Regole per le modifiche future
- Un testo nuovo in una finestra o in un menu: aggiungerlo a `Localization\it.json` e `Lingue\en.json` e impostarlo in `ApplyTexts()`; nell'editor grafico basta un testo di prova.
- Una voce nuova nei menu dell'icona: aggiungerla in `TrayMenus` con l'editor e collegarla in `TrayApp.WireMainMenu` / `WireFenceMenu`.
- Non scrivere a mano in `InitializeComponent` chiamate a metodi del programma (es. `L.T`, `AppIcon`): l'editor le toglierebbe.

### Verifica fatta
- Compilazione con il compilatore VB di .NET 8 e le stesse opzioni del progetto: nessun errore nel codice nuovo (restano i 3 errori noti di quell'ambiente su `SetHighDpiMode` e `LogicalToDeviceUnits`, che non ci sono con .NET 8 su Windows); compila anche con gli `Imports` globali.
- Da verificare su Windows: apertura di ogni finestra e di `TrayMenus` nell'editor grafico, compilazione con `build.cmd`, aspetto delle finestre e funzionamento dei menu.

### Questioni aperte
- Visual Studio potrebbe riscrivere i file `.Designer.vb` al primo salvataggio (ordine delle righe, posizioni): è normale.

---

## 2026-11-16 — Conversione del progetto da C# a VB.NET

### Cosa è stato fatto
- Nuovo progetto `fence-alternative-vb`, traduzione fedele della versione C# 0.4.0 (29 file, circa 7.600 righe). Stesse funzioni, stessa struttura di cartelle e di classi, stessi commenti.
- Progetto `src\FenceAlternativeVB\FenceAlternativeVB.vbproj`: net8.0-windows, WinForms, x64, `RootNamespace` = `FenceAlternative` (i file dichiarano `Namespace Util`, `Namespace Fences`…, quindi gli spazi dei nomi restano quelli della versione C#), `MyType` = `Empty` (niente "application framework" di VB: si parte da `Program.Main`), `Option Strict/Explicit/Infer On`, `RemoveIntegerChecks` = true, nessun `Imports` globale (ogni file ha i suoi, come con `ImplicitUsings` disattivato in C#).
- **Nomi separati** dalla versione C#, così le due non si confondono: exe `FenceAlternativeVB.exe`, dati in `%AppData%\FenceAlternativeVB`, voce `FenceAlternativeVB` per l'avvio con Windows e per il menu del desktop, mutex `Local\FenceAlternativeVB.SingleInstance`, finestra dei messaggi `FenceAlternativeVB.Messages`, nome mostrato "Fence Alternative VB" (costante `Program.DisplayName`, usata in tutte le finestre e i messaggi; testi delle lingue aggiornati).
- **Aggiunta:** all'avvio, se è aperta la versione C# (suo mutex `Local\FenceAlternative.SingleInstance`), la versione VB mostra un messaggio e non parte (nuovo testo `app.otherVersionRunning` in it.json ed en.json).
- Adattamenti dovuti a VB (stesso comportamento):
  - i due `record` (`DesktopItem`, `ShowHiddenChoice`) e il `record struct` `ShellContextMenu.Result` sono classi/strutture immutabili; le proprietà `required`/`init` di `DragContext` sono proprietà normali;
  - VB non distingue maiuscole e minuscole: le strutture Win32 `POINT`, `SIZE` e `TRACKMOUSEEVENT` si chiamano `WinPoint`, `WinSize` e `TRACKMOUSEEVENTDATA` (si confondevano con `Point`, `Size` e con la funzione `TrackMouseEvent`); rinominate alcune variabili locali che avevano lo stesso nome di proprietà o tipi (`cell`/`Cell`, `color`/`Color`, `text`/`Text`…) e il parametro `removeVerbs` di `ShellContextMenu.Show` (ora `verbsToRemove`);
  - divisioni intere con `\`, troncamenti con `Math.Truncate` (in VB `CInt` arrotonda), `(short)` dei messaggi del mouse con una funzione dedicata (`SignedLoWord`);
  - espressioni `switch` e `case … when` diventate `Select Case`; tuple decomposte sostituite da campi con nome; funzioni locali diventate lambda o metodi privati.
- Non convertiti (scelta dell'utente): la sonda `probe\Probe.cs` e la cartella `_da_eliminare`. Non copiate: `release`, `bin`, `obj`, `.vs`.

### Perché
- Richiesta dell'utente: progetto in VB.NET. Lo sviluppo continua **solo** sulla versione VB; la versione C# resta com'è, come riferimento.
- Nomi separati invece degli stessi nomi: scelta dell'utente. Con gli stessi nomi le due versioni avrebbero condiviso dati, avvio automatico e voce del menu; separandole si possono tenere entrambe installate senza conflitti. Il controllo del mutex della versione C# evita che due programmi nascondano e spostino le stesse icone del desktop contemporaneamente.
- Conversione a mano invece di uno strumento automatico: gli strumenti di conversione non erano raggiungibili, e una traduzione rivista riga per riga evita le differenze silenziose fra i due linguaggi (divisioni, arrotondamenti, nomi che differiscono solo per maiuscole).

### File coinvolti
- Tutti i file in `src\FenceAlternativeVB\` (nuovi, `.vb` al posto dei `.cs`), `FenceAlternativeVB.vbproj`, `app.manifest` (nome `FenceAlternativeVB.app`), `Localization\it.json`, `Lingue\en.json`, `build.cmd`, `README.md`, `README.en.md`, `Lingue\LEGGIMI.txt`, `tools\genera-icona.py`, `DECISIONI.md`.

### Verifica fatta
- Il codice VB è stato compilato con il compilatore VB di .NET 8 (stesse opzioni del `.vbproj`) contro le librerie di WinForms disponibili nell'ambiente di lavoro: nessun errore e nessun avviso, a parte 4 righe (`Application.SetHighDpiMode` e `LogicalToDeviceUnits`) che danno errore anche al codice C# originale, perché quelle librerie di WinForms sono più vecchie di quelle di .NET 8. Compila anche con gli `Imports` globali che Visual Studio aggiunge di solito.
- Non è stato possibile compilare con `build.cmd` né avviare il programma: va fatto su Windows.

### Questioni aperte
- Primo avvio su Windows da provare per intero (vedi i passi in README): contenitori, trascinamento dentro e fuori, menu di Windows, istantanee con immagine, menu del desktop, avvio con Windows, cartella dati portatile.
- Se si vogliono portare contenitori e istantanee dalla versione C#: copiare `%AppData%\FenceAlternative` in `%AppData%\FenceAlternativeVB` con entrambe le versioni chiuse.
- Le icone fissate accanto all'orologio e il permesso sul desktop comune vanno riattivati per il nuovo exe (Windows li lega al percorso dell'exe; il permesso sul desktop comune vale per l'utente e resta valido).

---

## 2026-11-16 — Archiviazione delle voci più vecchie di DECISIONI.md

### Cosa è stato fatto
- Le voci dal 15/11 a "Contenuto congelato e icone personalizzate" (16/11) sono state spostate, senza modifiche, in `DECISIONI-archivio.md`.
- In cima a `DECISIONI.md` c'è ora un **riepilogo delle decisioni in vigore**, da aggiornare quando una decisione cambia.

### Perché
- Il file era arrivato a circa 670 righe: troppo lungo da consultare e da sincronizzare con la copia nel progetto su claude.ai (che non si aggiornava più). Approvato dall'utente.

### File coinvolti
- `DECISIONI.md`, nuovo `DECISIONI-archivio.md`

### Questioni aperte
- Quando `DECISIONI.md` torna a crescere troppo, archiviare allo stesso modo le voci più vecchie.

---

## 2026-11-16 — Immagine del desktop nelle istantanee

### Cosa è stato fatto
- **Ogni istantanea salva un'immagine del desktop** (tutti i monitor in un'unica immagine, nella loro disposizione): istantanee con un nome, "Automatica – prima del ripristino" e salvataggi automatici.
  - **Cattura** (`Desktop/DesktopCapture.cs`): prima solo la finestra del desktop con `PrintWindow` e `PW_RENDERFULLCONTENT` (sfondo, icone, contenitori, senza le finestre aperte), provando la finestra che contiene `SHELLDLL_DefView` e poi quella della shell; se il risultato è quasi tutto nero (cattura non riuscita) usa la foto dell'intero schermo. Il registro dice quale dei due è stato usato.
  - **File:** JPEG qualità 85 a piena risoluzione, accanto al file dell'istantanea con lo stesso nome (`Snapshot.ImagePath`).
  - Eliminata con l'istantanea (anche dal limite dei salvataggi automatici); esportata come `.jpg` con lo stesso nome accanto al `.json`; importata se si trova accanto al file importato (`Storage.ImportSnapshot`). Rinominare non tocca l'immagine (cambia solo il nome mostrato).
- **Gestisci istantanee:** riquadro di anteprima a destra dell'elenco (320×200, proporzioni mantenute), aggiornato alla selezione; pulsante **Apri immagine** e doppio clic sull'anteprima per aprirla con il visualizzatore di Windows; "Nessuna immagine" per le istantanee senza immagine (quelle salvate prima). L'immagine viene letta senza tenere bloccato il file.
- Nuovi testi (147 chiavi).

### Perché
- Scelte consigliate e approvate: cattura del solo desktop con riserva sulla foto dello schermo (scartati la sola foto dello schermo, che include le finestre aperte, e il "mostra desktop" momentaneo, che fa sfarfallare e non sempre ripristina le finestre); immagine anche per i salvataggi automatici; JPEG a piena risoluzione (PNG troppo pesante); anteprima a destra; esportazione e importazione dell'immagine.
- Il controllo sul nero (e non su "un solo colore") evita di scartare catture buone con uno sfondo a tinta unita.

### File coinvolti
- Nuovo `Desktop/DesktopCapture.cs`; `Model/Models.cs` (`ImagePath`), `Model/Storage.cs` (salvataggio, eliminazione, esportazione, importazione), `Fences/FenceManager.cs` (salvataggi automatici), `UI/TrayApp.cs` (salva istantanea, copia prima del ripristino), `UI/Dialogs.cs` (`SnapshotsForm`: anteprima, apertura, importazione)
- `Localization/it.json`, `Lingue/en.json`, `README.md`, `README.en.md`

### Questioni aperte
- **Da verificare sul PC reale:** che la cattura del solo desktop includa sfondo e contenitori (finestre semitrasparenti figlie del desktop). Se nel registro compare sempre "schermo intero", l'immagine conterrà le finestre aperte: in quel caso si può valutare di ricomporre sfondo + icone in altro modo.
- Spazio: circa 0,5–1,5 MB per immagine (20 salvataggi automatici ≈ 20–30 MB).
- Con la foto dello schermo intero l'immagine può contenere ciò che era visibile in quel momento (anche dati personali).

---

## 2026-11-16 — Icona del programma, finestra Info, menu del desktop (versione 0.4.0)

### Cosa è stato fatto
- **Icona del programma** (disegno "A": contenitore blu con barra del titolo scura, bordo bianco e quattro icone):
  - `src/FenceAlternative/app.ico` con 10 dimensioni (16–256 px), ognuna disegnata direttamente per restare nitida in piccolo; generata da `tools/genera-icona.py` (Pillow), con anteprima `tools/anteprima-icona.png`;
  - collegata all'exe (`ApplicationIcon`) e inclusa come risorsa (`App.ico`) per l'icona accanto all'orologio e le finestre (`Util/AppIcon.cs`); sostituisce l'icona disegnata dal codice.
- **Finestra Info** (`AboutForm`), dalla nuova voce **Informazioni…** del menu del programma e dal menu del desktop: icona, nome, versione, data di compilazione (dalla versione "0.4.0+aaaammgghhmm", `SourceRevisionId` nel progetto), ambiente .NET, descrizione, cartella dati con pulsante **Apri**.
- **Menu del clic destro sul desktop** (`Util/DesktopContextMenu.cs`): voce **Fence Alternative** con sottomenu **Nuovo contenitore**, **Impostazioni…**, **Informazioni…**, **Gestisci istantanee…**, **Salva istantanea…** (separatori dopo il primo e prima del quarto).
  - Scritta in `HKCU\Software\Classes\DesktopBackground\Shell\FenceAlternative`, senza diritti di amministratore; riscritta a ogni avvio e al cambio di lingua (testi e percorso dell'exe); attiva in partenza, si toglie dalle Impostazioni (`AppSettings.DesktopMenuEnabled`).
  - Ogni voce avvia `FenceAlternative.exe --comando <nome>`. Se il programma è aperto, il comando arriva alla copia in esecuzione con `WM_COPYDATA` alla finestra nascosta "FenceAlternative.Messages" e il nuovo processo si chiude (`Util/CommandRelay.cs`); se è in avvio si riprova per 10 secondi; se non è aperto si avvia ed esegue il comando.
  - **Nuovo contenitore** viene creato dove si è fatto clic destro (ultimo clic destro registrato dall'hook del mouse negli ultimi 2 minuti), altrimenti dove si trova il mouse. Dal menu dell'icona resta al centro dello schermo.
- **Versione 0.4.0.** Nuovi testi (144 chiavi).

### Perché
- Scelte consigliate e approvate: icona A (leggibile a 16 px, coerente con quella precedente; scartate B, simile a un calendario, e C, poco leggibile in piccolo); solo il menu del desktop; menu classico su Windows 11 (il menu moderno richiederebbe un pacchetto MSIX firmato e un componente COM); avvio automatico se il programma è chiuso; voce disattivabile; contenitore nel punto del clic; contenuto della finestra Info e versione 0.4.0.

### File coinvolti
- **Nuovi:** `src/FenceAlternative/app.ico`, `tools/genera-icona.py`, `tools/anteprima-icona.png`, `Util/AppIcon.cs`, `Util/CommandRelay.cs`, `Util/DesktopContextMenu.cs`.
- **Modificati:** `FenceAlternative.csproj` (icona, risorsa, 0.4.0, `SourceRevisionId`), `Program.cs` (`--comando`), `Desktop/DoubleClickHook.cs` (ultimo clic destro), `Fences/FenceManager.cs` (`CreateFence(at)`, `RecentRightClick`), `UI/TrayApp.cs` (icona, comandi, Info, voce del desktop), `UI/Dialogs.cs` (`AboutForm`, casella, icone delle finestre), `Model/Models.cs`, `Localization/it.json`, `Lingue/en.json`, `README.md`, `README.en.md`.

### Questioni aperte
- **Su Windows 11** la voce è solo nel menu classico ("Mostra altre opzioni").
- Il punto del clic destro si conosce solo se l'hook del mouse è attivo (impostazione "doppio clic per nascondere"); altrimenti si usa la posizione del mouse al momento della scelta.
- La voce del desktop punta all'exe che l'ha scritta per ultimo (come l'avvio con Windows).
- Da verificare sul PC reale: voci e icona nel menu del desktop, passaggio del comando alla copia aperta, finestre in primo piano.

---

## 2026-11-16 — Icona sempre visibile accanto all'orologio

### Cosa è stato fatto
- Nuova opzione **Icona sempre visibile accanto all'orologio**, nel menu del programma e nelle Impostazioni (`AppSettings.TrayIconAlwaysVisible`).
- **Windows 11 (22H2+):** il programma cerca in `HKCU\Control Panel\NotifyIconSettings` le voci il cui `ExecutablePath` è il proprio exe (anche nella forma `{GUID cartella nota}\…`) e scrive `IsPromoted` = 1 (sempre visibile) o 0 (nella freccia). Nessun diritto di amministratore né riavvio di Esplora risorse (`Util/TrayIconPromotion.cs`).
- **Riapplicazione a ogni avvio** se l'opzione è attiva: Windows crea la voce solo dopo che l'icona è comparsa, quindi si riprova ogni 5 secondi per al massimo 30 secondi, senza mostrare finestre.
- **Windows 10, o voce non trovata:** quando l'utente cambia l'opzione compare un messaggio e si apre `ms-settings:taskbar`, dove attivarla o disattivarla a mano.
- Nuovi testi (135 chiavi).

### Perché
- Scelte consigliate e approvate: proposta 1 (automatico su Windows 11 con riserva sulle impostazioni di Windows); scartati il solo collegamento alle impostazioni (non automatico) e la modifica di `IconStreams` su Windows 10 (fragile, richiede il riavvio di Esplora risorse). Opzione in menu e Impostazioni; riapplicata a ogni avvio (vale anche dopo uno spostamento dell'exe).
- `IsPromoted` non è documentato da Microsoft ma è la stessa impostazione scritta dal pannello di Windows.

### File coinvolti
- Nuovo `Util/TrayIconPromotion.cs`; `Model/Models.cs`, `UI/TrayApp.cs`, `UI/Dialogs.cs`, `Localization/it.json`, `Lingue/en.json`, `README.md`, `README.en.md`

### Questioni aperte
- Da verificare sul PC reale (versione di Windows non nota): che l'icona passi subito sulla barra.
- Se l'icona viene nascosta dal pannello di Windows con l'opzione attiva, al prossimo avvio torna visibile (scelta consapevole: per evitarlo si toglie la spunta nel programma).
- Una copia dell'exe avviata da un'altra cartella è per Windows un'icona diversa: l'opzione vale per l'exe in uso.
- Un futuro aggiornamento di Windows potrebbe cambiare `NotifyIconSettings`: in quel caso resta la riserva delle impostazioni di Windows.

---

## 2026-11-16 — Simbolo del contenitore che riceve i nuovi file

### Cosa è stato fatto
- Nel titolo del contenitore con **Ricevi i nuovi file del desktop** compare un **vassoio con una freccia che scende** (simbolo "posta in arrivo"), disegnato nel colore del titolo e adattato al DPI.
- Sta nel gruppo di simboli a sinistra, nell'ordine puntina → lucchetto → vassoio; il margine del titolo tiene conto di tutti e tre.
- Se il contenitore è congelato (quindi i nuovi file restano sul desktop) il vassoio è semitrasparente.
- `SetNewFilesFence` ridisegna il contenitore che perde l'opzione e quello che la riceve, sia dal menu del titolo sia dalle Impostazioni.

### Perché
- Chiude la questione aperta della versione 0.3.0 ("nessun segno distintivo nel titolo").
- Scelte consigliate: vassoio con freccia (scartate freccia sola e stella), stesso gruppo degli altri simboli (scartato il lato destro), semitrasparente quando congelato. L'utente ha confermato il punto 1; per i punti 2 e 3 sono state assunte le scelte consigliate.

### File coinvolti
- `Fences/FenceWindow.cs`, `Fences/FenceManager.cs`, `README.md`, `README.en.md`

### Questioni aperte
- Da verificare sul PC reale la leggibilità del simbolo alle varie scale DPI.

---

## 2026-11-16 — Blocco di posizione e dimensione per singolo contenitore

### Cosa è stato fatto
- **Due nuove voci con spunta** nel menu del titolo, sotto **Congela il contenuto**: **Blocca posizione** (il titolo non trascina più il contenitore) e **Blocca dimensione** (i bordi non ridimensionano più). Salvate in `FenceData.LockPosition` / `LockSize`, anche nelle istantanee.
- **Congelamento:** congelando il contenuto si attivano anche i due blocchi. Questo **modifica** la voce "Contenuto congelato e icone personalizzate", dove il congelamento lasciava posizione e dimensione modificabili.
  - Lo stato dei due blocchi prima del congelamento viene ricordato (`LockPositionBeforeFreeze`, `LockSizeBeforeFreeze`); scongelando tornano com'erano.
  - Ogni blocco si può togliere (o rimettere) singolarmente anche con il contenuto congelato; una scelta fatta a mano non viene più annullata dallo scongelamento.
- **Combinazione con "Blocca contenitori"** (blocco generale): prevale sui blocchi singoli. I bordi ridimensionano solo senza blocco generale né **Blocca dimensione**; il titolo trascina solo senza blocco generale né **Blocca posizione**.
- Restano possibili anche da bloccato: menu del titolo, doppio clic per rinominare il contenitore, le regolazioni del programma (cambio di monitor o DPI, ripristino di un'istantanea).
- Nuovi testi `fence.lockPosition`, `fence.lockSize` (131 chiavi).

### Perché
- Richiesta dell'utente; scelte consigliate e approvate: ripristino dello stato precedente allo scongelamento (scartati "toglie sempre entrambi" e "lascia come sono"), tre voci una sotto l'altra invece di un sottomenu, nessun segno in più nel titolo (il lucchetto resta per il contenuto; i bordi bloccati non cambiano più il cursore).

### File coinvolti
- `Model/Models.cs`, `Fences/Fence.cs`, `Fences/FenceWindow.cs` (`NcHitTest`, `OnLeftDown`), `Fences/FenceManager.cs` (`SetFrozen`, `SetLockPosition`, `SetLockSize`), `UI/TrayApp.cs`
- `Localization/it.json`, `Lingue/en.json`, `README.md`, `README.en.md`

### Questioni aperte
- Da verificare sul PC reale: i contenitori congelati prima di questa versione hanno i due blocchi spenti (vengono attivati solo al prossimo congelamento).

---

## 2026-11-16 — Icone allineate a sinistra nei contenitori

### Cosa è stato fatto
- La griglia delle icone di ogni contenitore parte sempre dal bordo sinistro dell'area interna; lo spazio che avanza resta tutto a destra. Prima la griglia era centrata nella larghezza del contenitore.
- Vale per tutti i contenitori, senza opzione. Icona e nome restano centrati dentro la propria cella, come sul desktop di Windows.
- Disegno, clic, selezione e punto di inserimento nel trascinamento usano lo stesso calcolo (`FenceWindow.Grid()`), quindi restano coerenti.

### Perché
- Richiesta dell'utente ("sempre a sinistra"). Scartata un'opzione per contenitore (sinistra/centro): non richiesta.

### File coinvolti
- `Fences/FenceWindow.cs`

### Questioni aperte
- Nessuna.

---

## 2026-11-16 — Richiesta n. 5 tolta dalle sospese

### Cosa è stato deciso
- La richiesta n. 5 del 15/11 (ripristinare "Allinea alla griglia" alla chiusura del programma) **non è più sospesa: è annullata**, su indicazione dell'utente.
- Il comportamento resta quello attuale: all'avvio il programma disattiva "Disponi automaticamente" e "Allinea alla griglia" (servono disattivati per le icone libere) e alla chiusura non li riattiva.

### Perché
- Decisione dell'utente.

### File coinvolti
- `DECISIONI.md`

### Questioni aperte
- Resta sospesa solo la richiesta n. 3 (riduzione del contenitore alla sola barra del titolo).

---

## 2026-11-16 — Nomi mostrati, inglese esterno, avvio con Windows, cartella dati portatile, contenitore per i nuovi file (versione 0.3.0)

### Cosa è stato fatto
- **Rinomina solo del nome mostrato.** Questo **sostituisce** il comportamento registrato il 15/11 (approccio B), dove F2 e "Rinomina" cambiavano il nome del file.
  - F2, "Rinomina" del programma e "Rinomina" del menu di Windows aprono la stessa finestra: il nome scelto si vede solo nel contenitore.
  - Il nome è legato al file (`LayoutData.CustomNames`): segue il file fra contenitori e nelle rinomine fatte da Esplora file, sparisce se il file viene eliminato, fa parte delle istantanee e dell'impronta dei salvataggi automatici.
  - Campo vuoto o la nuova voce **Ripristina nome originale** riportano al nome del file. "Ordina per nome" usa il nome mostrato.
  - Con il contenuto congelato non si può cambiare.
- **Inglese fuori dall'eseguibile.** Questo **modifica** la voce "Gestione delle lingue", dove entrambe le lingue erano incluse.
  - `en.json` ora è `Lingue/en.json`, copiato accanto all'exe; `it.json` resta incluso come rete di sicurezza.
  - Ordine di riserva per un testo: lingua scelta → inglese (se il file c'è) → italiano incluso → chiave. Senza `en.json` l'inglese sparisce dal menu Lingua.
  - Aggiornato `Lingue/LEGGIMI.txt`.
- **Avvio con Windows** (richiesta sospesa n. 4, ora fatta):
  - voce `FenceAlternative` in `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, senza diritti di amministratore;
  - si attiva dal menu del programma (**Avvia con Windows**) e dalle Impostazioni; la fonte di verità è il registro;
  - all'avvio, se la voce c'è ma punta a un altro percorso (exe spostato), viene aggiornata (`Autostart.RefreshPath`).
- **Cartella dati portatile:**
  - se accanto all'exe esiste la cartella `Dati`, i dati stanno lì; altrimenti in `%AppData%\FenceAlternative` (`AppPaths.DataDir` non è più fisso);
  - cambio dalle Impostazioni ("Cartella dati nella cartella del programma"): salvataggio, prova di scrittura, spostamento di tutto il contenuto (anche fra dischi diversi), passaggio alla nuova cartella senza riavvio, ricaricamento delle lingue aggiunte;
  - se la destinazione contiene già dati: Sì = vincono i dati attuali (quelli presenti vanno in `Backup aaaammgg-hhmmss`), No = vincono quelli presenti (gli attuali vanno in `Backup …` e il programma si riavvia senza salvare, con l'argomento `--riavvio` che attende la chiusura della copia precedente), Annulla;
  - tornando ad `%AppData%` la cartella `Dati` viene tolta, o rinominata se non è vuota, perché la sua presenza indica la modalità portatile;
  - cartella non scrivibile (es. Programmi): messaggio, nessuna modifica.
- **Contenitore per i nuovi file** (richiesta sospesa n. 6, ora fatta):
  - **Ricevi i nuovi file del desktop** nel menu del titolo e nelle Impostazioni; al massimo un contenitore (`FenceData.ReceivesNewFiles`);
  - raccoglie i file e le cartelle che compaiono sul desktop mentre il programma è in esecuzione (evento `Created`, oppure un file temporaneo rinominato col nome definitivo), circa 2 secondi dopo, aspettando fino a 30 secondi che la dimensione smetta di cambiare;
  - esclusi: nomi temporanei (`~…`, `.tmp`, `.crdownload`, `.part`…, `desktop.ini`), file nascosti o di sistema, rinomine, file appena eliminati e ricreati (salvataggio "sicuro"), file già in un contenitore;
  - desktop comune solo se il permesso è concesso; contenitore congelato: i nuovi file restano sul desktop.
- **Versione 0.3.0.** Nuovi testi: 129 chiavi in `it.json` ed `en.json`; tolta `item.renameFailed`.

### Perché
- Tutte le scelte sono quelle consigliate e approvate dall'utente ("procedi come consigliato").
- **Nome mostrato** anziché rinomina del file: richiesta esplicita; stesso schema delle icone personalizzate. Scartata una voce separata "Rinomina il file…": per quello c'è Esplora file.
- **`it.json` incluso:** senza cartella `Lingue` l'interfaccia resterebbe comunque leggibile.
- **Registro `Run`:** semplice, visibile in Gestione attività. Scartati il collegamento in Esecuzione automatica (più fragile) e l'Utilità di pianificazione (più complessa; il programma ritenta già da solo se il desktop non è pronto).
- **Cartella `Dati` come segnale della modalità:** la scelta non può stare in `stato.json`, che è dentro la cartella da trovare; funziona anche copiando la cartella del programma.
- **Backup invece di sovrascrivere:** nessun dato va perso in caso di conflitto.
- **Riavvio senza salvare** quando vincono i dati già presenti: all'uscita i file dei contenitori tornano visibili con lo stato in memoria, poi la nuova copia li nasconde secondo i dati letti.
- **Solo i file nuovi durante l'esecuzione:** raccogliere anche quelli comparsi a programma chiuso catturerebbe file sistemati apposta sul desktop.

### File coinvolti
- **Nuovi:** `Util/Autostart.cs`, `Util/DataFolder.cs`, `Lingue/en.json` (spostato da `Localization/`).
- **Modificati:** `Program.cs` (`--riavvio`, mutex con attesa), `Util/Log.cs` (`AppPaths` variabile), `Localization/L.cs` (riserva, `Reload`), `Model/Models.cs`, `Model/Storage.cs`, `Fences/Fence.cs`, `Fences/IFenceHost.cs`, `Fences/FenceWindow.cs`, `Fences/FenceManager.cs` (nomi, nuovi file, `SavingDisabled`), `UI/TrayApp.cs`, `UI/Dialogs.cs`, `Localization/it.json`, `FenceAlternative.csproj` (0.3.0), `Lingue/LEGGIMI.txt`, `README.md`, `README.en.md`.

### Questioni aperte
- **Da verificare sul PC reale:**
  - spostamento della cartella dati nei due sensi e riavvio con dati già presenti;
  - avvio con Windows (comparsa in Gestione attività, avvio dopo l'accesso);
  - raccolta dei nuovi file con programmi diversi (Word/Excel, browser, copia da Esplora file, installatori sul desktop comune).
- Un'altra copia del programma avviata da un percorso diverso (es. una cartella di prova) riscrive il percorso dell'avvio automatico.
- Il contenitore che riceve i nuovi file non ha un segno distintivo nel titolo: si può aggiungere se serve.
- `FileOps.Rename` non è più usato dall'interfaccia; resta nel codice.
- Restano sospese le richieste n. 3 (riduzione alla barra del titolo) e n. 5 (ripristino di "Allinea alla griglia" alla chiusura). *(La n. 5 è stata poi annullata: vedi la voce più recente, in cima.)*

---

