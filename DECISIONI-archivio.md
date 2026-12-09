# DECISIONI — archivio

Voci più vecchie del registro delle decisioni di **Fence Alternative**, spostate qui senza modifiche il 2026-11-16.
Le decisioni ancora in vigore sono riassunte in cima a [DECISIONI.md](DECISIONI.md); alcune voci qui sotto sono state
in seguito modificate o sostituite (lo indicano le voci più recenti in DECISIONI.md).

---

## 2026-11-16 — Contenuto congelato e icone personalizzate

### Cosa è stato fatto
- **Congela il contenuto** (voce con spunta nel menu del titolo, `FenceData.Frozen`, una per contenitore):
  - bloccati: trascinamento di icone dentro, fuori e per riordinarle; "Togli dal contenitore", "Rinomina", "Ordina per nome"; Canc, F2, Ctrl+X;
  - dal menu di Windows delle icone spariscono **Elimina**, **Rinomina** e **Taglia** (riconosciuti dal nome interno del comando, con pulizia dei separatori rimasti doppi);
  - **Elimina contenitore** è disattivato mentre il contenuto è congelato (riporterebbe fuori tutte le icone);
  - restano possibili: aprire, copiare, il resto del menu di Windows, spostare e ridimensionare il contenitore;
  - nel titolo compare un **lucchetto** (accanto alla puntina, se c'è); il titolo si stringe per non coprirli.
- **Icone personalizzate** (solo visualizzazione, il file non viene toccato):
  - clic destro su una o più icone → **Cambia icona…** (finestra "Cambia icona" di Windows: `.ico`, `.exe`, `.dll`), **Usa un'immagine come icona…** (`.png`, `.jpg`, `.bmp`, `.gif`, `.ico`), **Ripristina icona originale** (solo se almeno una selezionata ne ha una);
  - la stessa immagine si applica a tutte le icone selezionate;
  - l'immagine viene salvata come PNG quadrato (fino a 256 px, con trasparenza) in `%AppData%\FenceAlternative\Icone`;
  - è legata al **file**, non al contenitore (`LayoutData.CustomIcons`: percorso → nome del PNG): segue il file fra contenitori e nelle rinomine, sparisce se il file viene eliminato; fa parte delle istantanee e dell'impronta dei salvataggi automatici;
  - all'avvio vengono cancellati i PNG non usati né dalla disposizione corrente né da alcuna istantanea (mai quelli creati da meno di 10 minuti);
  - con il contenuto congelato le voci non compaiono.
- **Nuovi testi** in `it.json` ed `en.json` (115 chiavi in totale).

### Perché
- Scelte consigliate e approvate dall'utente ("procedi come consigliato"): congelamento solo del contenuto, lucchetto nel titolo, icona per singolo file e solo visualizzata, due fonti con copia in `Icone`, icona che segue il file, niente modifiche alle icone con contenuto congelato.
- **Icona solo visualizzata** invece di cambiarla sul file: funziona con qualsiasi tipo di file (Windows permette di cambiare l'icona solo a collegamenti e cartelle), non modifica nulla e si annulla con un clic. Scartata: modifica di `.lnk`/`desktop.ini`.
- **Icone dentro la disposizione** (e non solo nello stato): ripristinando un'istantanea si ritrovano anche le icone di quel momento. Per questo i PNG non si cancellano subito al ripristino dell'icona originale, ma con la pulizia all'avvio.
- **Elimina contenitore disattivato** con contenuto congelato: ipotesi minore dichiarata, coerente con lo scopo del congelamento.

### File coinvolti
- `Model/Models.cs` (`FenceData.Frozen`, `LayoutData.CustomIcons`), `Model/Storage.cs` (normalizzazione, impronta), `Util/Log.cs` (`AppPaths.IconsDir`)
- `Fences/Fence.cs`, `Fences/IFenceHost.cs` (`CustomIcon`, `HasCustomIcon`, `RequestCustomIcon`, `CustomIconAction`), `Fences/FenceWindow.cs` (blocchi, lucchetto, disegno dell'icona, voci del menu), `Fences/FenceManager.cs` (controlli `Frozen`, `SetFrozen`, `SetCustomIcon`, `ResetCustomIcon`, pulizia)
- `Shell/ShellContextMenu.cs` (rimozione dei comandi per nome), nuovo `Shell/IconPicker.cs`
- `UI/TrayApp.cs` (voce **Congela il contenuto**, scelta dell'icona)
- `Localization/it.json`, `Localization/en.json`, `README.md`, `README.en.md`

### Questioni aperte
- **Da verificare sul PC reale:** la finestra "Cambia icona" e la scelta dell'immagine (che compaiano in primo piano), la qualità delle icone estratte da `.dll`/`.exe`, la sparizione di Elimina/Rinomina/Taglia dal menu di Windows (alcune estensioni di terzi aggiungono voci proprie con nomi diversi, che restano).
- Il congelamento non può impedire modifiche fatte da Esplora file o da altri programmi.
- Possibile in seguito: blocco di posizione/dimensione per singolo contenitore; icona personalizzata anche per l'intero contenitore (titolo).
- Restano sospese le richieste n. 3 (riduzione alla barra del titolo), 4 (avvio con Windows), 5 (ripristino "Allinea alla griglia"), 6 (contenitore per i nuovi file). *(4 e 6 fatte nella versione 0.3.0.)*

---

## 2026-11-16 — Salvataggi automatici delle istantanee

### Cosa è stato fatto
- **Ripresa la richiesta sospesa n. 7 del 15/11** (versioni automatiche). Restano sospese le n. 3, 4, 5 e 6.
- **Quando si crea un salvataggio:** quando la disposizione non cambia per un certo tempo, il programma crea un'istantanea "Salvataggio automatico {data e ora}" nella lingua scelta.
  - A ogni salvataggio di `stato.json` si confronta l'"impronta" della disposizione (`Storage.Fingerprint`: contenitori più posizioni delle icone, ordinate) con la precedente.
  - Se è cambiata, riparte un timer di attesa (`AutoSnapshotDelaySeconds`, 30 secondi, regolabile da 5 a 3600).
  - Quando il timer scade, si crea il salvataggio, salvo che sia identico all'ultimo salvataggio automatico.
- **Cosa conta come modifica:** qualsiasi cambiamento di contenitori, del loro contenuto o delle posizioni delle icone libere. Le impostazioni non contano.
- **Conservazione:** i salvataggi vanno in `Istantanee\Automatiche` (file `auto-aaaammgg-hhmmss.json`). Ne restano `AutoSnapshotKeep` (20, regolabile da 1 a 200); i più vecchi vengono cancellati a ogni nuovo salvataggio e quando si abbassa il limite.
  - Le istantanee con un nome e "Automatica – prima del ripristino" non sono toccate dal limite.
- **Alla chiusura:** se un salvataggio automatico era in attesa, viene creato subito.
- **Dove trovarli:**
  - "Ripristina istantanea → Salvataggi automatici" (gli ultimi 20);
  - "Gestisci istantanee…", con la nuova colonna "Tipo" (Manuale/Automatico), da cui si possono anche rinominare, esportare ed eliminare. Il ripristino salva prima la disposizione attuale, come per le altre istantanee.
- **Impostazioni:** "Salvataggio automatico dopo (secondi senza modifiche)" e "Salvataggi automatici da conservare".
- **Nuovi testi** in `it.json` ed `en.json` (107 chiavi in totale).

### Perché
- **Un salvataggio quando le modifiche si fermano**, invece di uno per ogni modifica: un riordino fatto di tante mosse produce un solo salvataggio, e i salvataggi buoni non vengono cancellati in pochi minuti.
- **Cartella separata:** il limite non può mai cancellare le istantanee che l'utente ha salvato con un nome.
- **Valori iniziali di 30 secondi e 20 salvataggi**, scelti dall'utente seguendo il consiglio.

### File coinvolti
- `Model/Models.cs` (`AutoSnapshotDelaySeconds`, `AutoSnapshotKeep`, `Snapshot.IsAutomatic`), `Model/Storage.cs` (caricamento separato, `SaveAutoSnapshot`, `PruneAutoSnapshots`, `Fingerprint`), `Util/Log.cs` (`AutoSnapshotsDir`)
- `Fences/FenceManager.cs` (timer, `CreateAutoSnapshot`, `ApplyAutoSnapshotSettings`)
- `UI/TrayApp.cs` (sottomenu), `UI/Dialogs.cs` (impostazioni, colonna "Tipo")
- `Localization/it.json`, `Localization/en.json`
- `README.md`, `README.en.md`

### Questioni aperte
- **Da verificare sul PC reale:** la frequenza dei salvataggi durante l'uso normale. Le posizioni delle icone libere spostate da Windows contano come modifiche.

---

## 2026-11-16 — Gestione delle lingue (italiano e inglese)

### Cosa è stato fatto
- **Ripresa la richiesta sospesa n. 1 del 15/11** (più lingue). Restano sospese le n. 3, 4, 5, 6 e 7.
- **Classe `Localization/L`:**
  - `L.T(chiave)` restituisce il testo e `L.F(chiave, …)` il testo con parti variabili (`string.Format`, cultura corrente per le date);
  - `L.Apply(codice)` cambia la lingua e lancia l'evento `L.Changed`.
- **Testi** (99 chiavi) in `Localization/it.json` e `en.json`, inclusi nell'exe come risorse `Lang.it.json` e `Lang.en.json`.
- **Lingue aggiuntive:** file `codice.json` nella cartella `Lingue` accanto all'exe oppure in `%AppData%\FenceAlternative\Lingue`.
  - Un file esterno con lo stesso codice di una lingua inclusa la sostituisce, ereditando le chiavi mancanti.
  - La chiave `_language` è il nome mostrato nel menu.
  - `Lingue/LEGGIMI.txt`, in italiano e inglese, spiega come aggiungere una lingua.
- **Testi mancanti:** si usa l'inglese, poi la chiave stessa.
- **Scelta della lingua** (impostazione `Language`, "" = automatica):
  - dal sottomenu **Lingua** del menu del programma e dalle **Impostazioni**;
  - "Automatica" usa la lingua di Windows, oppure l'inglese se non disponibile;
  - il cambio è immediato: i menu vengono ricostruiti e i contenitori ridisegnati; le finestre di dialogo usano la nuova lingua alla successiva apertura;
  - all'avvio la lingua viene applicata in `Program.cs`, prima di creare menu e finestre.
- **Testi creati dal programma:** i titoli dei nuovi contenitori ("Contenitore N" / "Fence N") e i nomi delle istantanee automatiche usano la lingua del momento. I titoli e i nomi già esistenti non cambiano.
- **Restano invariati:**
  - il menu contestuale di Windows, che è già nella lingua di Windows;
  - le cartelle e i file dei dati (`Istantanee`, `stato.json`, `registro.log`), per compatibilità;
  - il registro diagnostico, che resta in italiano.
- **`README.en.md`** in inglese; nel `README.md` aggiunta la sezione "Lingua".
- **`FenceAlternative.csproj`:** risorse di lingua incluse e cartella `Lingue` copiata accanto all'exe alla compilazione.

### Perché
- **JSON anziché .resx:** si possono aggiungere lingue senza ricompilare, e i file li può tradurre anche chi non programma.
- **Inglese come lingua di riserva:** è la lingua più probabile per chi non usa l'italiano.
- **Registro in italiano:** è uno strumento diagnostico, non fa parte dell'interfaccia.

### File coinvolti
- **Nuovi:**
  - `Localization/L.cs`, `Localization/it.json`, `Localization/en.json`;
  - `Lingue/LEGGIMI.txt`, `README.en.md`.
- **Modificati:**
  - `UI/TrayApp.cs` (menu ricostruibili, sottomenu Lingua), `UI/Dialogs.cs` (testi, scelta della lingua nelle Impostazioni);
  - `Fences/FenceManager.cs`, `Fences/FenceWindow.cs`, `Program.cs`, `Model/Models.cs`;
  - `FenceAlternative.csproj`, `README.md`.

### Questioni aperte
- **Da verificare sul PC reale:** il cambio immediato della lingua e l'impaginazione delle finestre con i testi inglesi, che hanno lunghezze diverse.
- **Nuovi testi dell'interfaccia:** andranno sempre aggiunti a `it.json` e `en.json`. Un piccolo controllo automatico (chiavi usate nel codice ↔ chiavi nei file) è stato usato per questa versione; si può trasformare in un test.

---

## 2026-11-16 — Controllo di "Elementi nascosti" all'avvio

### Cosa è stato fatto
- **Controllo all'avvio:** il programma controlla l'opzione "Elementi nascosti" di Esplora file. Prima, se era attiva, mostrava solo un avviso.
- **Se l'opzione è attiva, una finestra unica chiede:**
  - se disattivarla (pulsanti "Disattiva" e "Lascia attiva");
  - insieme, se riattivarla alla chiusura del programma (casella, spuntata in partenza);
  - se ricordare la scelta e non chiedere più (casella).
- **Lettura e modifica dell'opzione:** avvengono con `SHGetSetSettings(SSF_SHOWALLOBJECTS)`, la stessa impostazione del menu di Esplora file, seguita da `SHChangeNotify`.
- **Impostazioni:**
  - "Elementi nascosti attivo all'avvio": Chiedi, Disattiva senza chiedere oppure Non modificare;
  - "Riattiva alla chiusura".
- **Riattivazione:** avviene solo se l'opzione l'aveva disattivata il programma (`AppState.ShowHiddenDisabledByApp`, salvato subito). Il flag resta salvato anche dopo una chiusura improvvisa, quindi la riattivazione avviene alla prima chiusura regolare successiva.
- **Durante l'uso:** se l'utente riattiva l'opzione a mano, compare solo una notifica. Il controllo avviene ogni 1,5 secondi.
- **Spegnimento o disconnessione di Windows** (`WM_ENDSESSION`): chiusura rapida, che rende visibili i file dei contenitori e ripristina l'opzione senza attendere il riposizionamento delle icone. Prima, in quel caso, i file restavano nascosti fino all'avvio successivo del programma.

### Perché
- **Domanda unica all'avvio:** l'utente ha chiesto che la domanda sulla riattivazione arrivi insieme a quella sulla disattivazione. Così funziona anche allo spegnimento di Windows, quando non si possono mostrare finestre.
- **Solo una notifica durante l'uso:** come richiesto dall'utente, il programma non cambia nulla da solo.
- **"Ricorda la scelta":** non era stato esplicitamente confermato dall'utente; è stato incluso come consigliato e si può modificare nelle Impostazioni.

### File coinvolti
- `Native/ShellInterop.cs` (`SHELLSTATE`, `SHGetSetSettings`, `SHChangeNotify`), `Shell/DesktopFolders.cs`
- `Model/Models.cs` (`ShowHiddenAtStartup`, `RestoreShowHiddenOnExit`, `ShowHiddenDisabledByApp`, `ShowHiddenChoice`)
- `Fences/FenceManager.cs` (controllo all'avvio, notifica, ripristino, `ShutdownForSessionEnd`)
- `UI/Dialogs.cs` (`ShowHiddenDialog`, impostazioni), `UI/TrayApp.cs` (`WM_ENDSESSION`)
- `README.md`

### Questioni aperte
- **Da verificare sul PC reale:**
  - che le finestre di Esplora file aperte si aggiornino subito dopo il cambio dell'opzione;
  - la chiusura rapida allo spegnimento di Windows.

---

## 2026-11-16 — Disattivazione dei contenitori per il desktop comune

### Cosa è stato fatto
- **La voce di menu "Consenti i contenitori per il desktop comune…" si attiva e si disattiva:** è spuntata quando il permesso c'è, e un clic su una voce spuntata avvia la disattivazione.
- **Disattivazione**, dopo una conferma:
  1. le icone del desktop comune presenti nei contenitori tornano visibili, escono dai contenitori e vengono sistemate nei punti liberi vicino al proprio contenitore (`FenceManager.ReleasePublicItems`);
  2. il programma si riavvia con la conferma di amministratore e l'argomento `--revoca-desktop-comune <SID>`, che toglie dalla cartella solo la regola "Scrittura attributi" aggiunta per quell'utente (`RemoveAccessRule`);
  3. lo stato del permesso viene ricontrollato e il menu si aggiorna.
- **Conferma di amministratore annullata:** le icone sono già sul desktop e il permesso resta; il programma lo segnala e si può riprovare dal menu.

### Perché
- **Ordine delle operazioni:** il permesso serve per togliere l'attributo "nascosto", quindi le icone vanno riportate sul desktop prima di toglierlo.
- **Permesso tolto davvero:** la cartella torna com'era. L'alternativa di smettere solo di usarlo, senza conferma di amministratore, lascerebbe il permesso assegnato.
- **Posizione delle icone:** nei punti liberi vicino al contenitore, come "Togli dal contenitore". Le posizioni precedenti potrebbero essere occupate o coperte da un contenitore.

### File coinvolti
- `Util/PublicDesktopAccess.cs` (`RequestRevoke`, `RevokeElevated`, `RunElevated` comune), `Program.cs`
- `Fences/FenceManager.cs` (`ReleasePublicItems`), `UI/TrayApp.cs` (voce di menu attivabile e disattivabile, `RevokePublicAccess`)
- `README.md`

### Questioni aperte
- **Da verificare sul PC reale:** la rimozione della regola dalla cartella e la riapparizione delle icone sul desktop.

---

## 2026-11-16 — Icone del desktop comune nei contenitori

### Cosa è stato fatto
- **Icone di `C:\Users\Public\Desktop` accettate nei contenitori:** come quelle del desktop dell'utente, anche per avvio, chiusura, eliminazione del contenitore e osservazione delle modifiche, con un secondo `FileSystemWatcher`.
- **Permesso concesso una volta sola** (opzione 1):
  - la voce di menu "Consenti i contenitori per il desktop comune…", oppure la richiesta automatica al primo trascinamento di un'icona comune, riavvia il programma con la conferma di amministratore (`runas`) e l'argomento `--concedi-desktop-comune <SID>`;
  - il processo con diritti di amministratore aggiunge alla cartella il permesso "Scrittura attributi", ereditato da file e sottocartelle, solo per il SID dell'utente che l'ha chiesto, e poi si chiude;
  - il controllo del permesso apre la cartella con `FILE_WRITE_ATTRIBUTES` (`PublicDesktopAccess.HasAccess`).
- **Senza permesso:**
  - le icone comuni già nei contenitori restano visibili anche sul desktop, con un avviso una sola volta;
  - le nuove fanno partire la richiesta del permesso e, se lo concedi, entrano nel contenitore.
- **Trascinamento in uscita:** l'oggetto dati si crea da un insieme di elementi della shell (`SHCreateShellItemArrayFromIDLists` + `BHID_DataObject`), così funziona anche con icone di cartelle diverse.
- **Menu contestuale di Windows con selezione mista:** vale per il gruppo dell'icona cliccata, che viene messa per prima.

### Perché
- **Opzione 1 scelta dall'utente:** una sola conferma di amministratore, poi tutto funziona senza altre richieste.
- **Alternative scartate:**
  - conferma di amministratore a ogni operazione, che arriverebbe a ogni avvio e chiusura;
  - copie nel desktop dell'utente, che non libererebbero il desktop.
- **Permesso minimo:** solo "Scrittura attributi", solo per l'utente corrente, solo su quella cartella.

### File coinvolti
- `Util/PublicDesktopAccess.cs` (nuovo), `Program.cs` (argomento per l'avvio con diritti di amministratore)
- `Shell/DesktopFolders.cs` (`IsDesktopItem`), `Shell/ShellItems.cs` (gruppo per cartella, oggetto dati multi-cartella)
- `Native/ShellInterop.cs` (`IShellItemArray`, `SHCreateShellItemArrayFromIDLists`)
- `Fences/FenceManager.cs`, `Fences/FenceWindow.cs`, `UI/TrayApp.cs`
- `README.md`

### Questioni aperte
- **Effetto su tutti gli utenti:** nascondere un'icona comune la nasconde a tutti gli utenti del PC. È spiegato nella richiesta del permesso.
- **Rinomina ed eliminazione:** delle icone comuni continuano a chiedere la conferma di amministratore di Windows.
- **Da verificare sul PC reale:** la richiesta UAC, il permesso, il trascinamento di selezioni miste.
- **Cestino e Questo PC:** ancora non gestiti; usano un'impostazione del registro e richiedono un lavoro a parte.

---

## 2026-11-15 — Contenitori che restano visibili con "Nascondi"

### Cosa è stato fatto
- **Nuova opzione per ogni contenitore**, "Resta visibile con \"Nascondi\"", con la spunta nel menu del titolo. Quando si attiva "Nascondi icone e contenitori" spariscono le icone libere del desktop e gli altri contenitori, mentre quelli con la spunta restano.
- **Puntina nella barra del titolo:** un piccolo segno, nel colore del titolo, indica i contenitori sempre visibili.
- **Padre delle finestre cambiato:** le finestre dei contenitori ora sono figlie di `SHELLDLL_DefView`, cioè sorelle della vista delle icone (`SysListView32`), invece che figlie della vista stessa.
  - "Mostra icone del desktop" nasconde solo la vista delle icone, quindi i contenitori possono restare visibili.
  - A ogni controllo periodico (1,5 secondi) le finestre vengono riportate sopra la vista delle icone.
- **Doppio clic su un contenitore rimasto visibile:** non fa ricomparire tutto. Le icone tornano con il doppio clic su un punto vuoto del desktop o dal menu.
- **Salvataggio:** in `FenceData.AlwaysVisible` (falso per i contenitori esistenti).

### Perché
- **Un contenitore intero come unità:** è la soluzione semplice e affidabile scelta dall'utente (proposta 1).
- **Singole icone libere escluse:** per tenerne visibile qualcuna bisognerebbe nascondere tutte le altre con l'attributo "nascosto" a ogni attivazione, con decine di file modificati, Cestino e desktop pubblico non gestibili e sincronizzazione OneDrive. Per tenere visibile un'icona basta metterla in un contenitore sempre visibile.
- **Rimandata:** la proposta 2 (icone sempre visibili all'interno dei contenitori), da aggiungere se servirà.

### File coinvolti
- `Model/Models.cs`, `Fences/Fence.cs`, `Fences/FenceWindow.cs` (puntina, `EnsureOnTop`), `Fences/FenceManager.cs` (padre `DefView`, `SetHidden`, `SetAlwaysVisible`)
- `UI/TrayApp.cs`
- `README.md`

### Questioni aperte
- **Da verificare sul PC reale:**
  - che con "Mostra icone del desktop" disattivato `SHELLDLL_DefView` resti visibile; in caso contrario il registro lo segnala, e bisognerà agganciare i contenitori sempre visibili a un'altra finestra;
  - che i contenitori restino sempre sopra le icone dopo il cambio di padre.
- Proposta 2 (icone sempre visibili dentro i contenitori), se richiesta.

---

## 2026-11-15 — Colori del testo per ogni contenitore

### Cosa è stato fatto
- **Due colori di testo indipendenti per ogni contenitore:** uno per il titolo e uno per i nomi delle icone. Si scelgono dal clic destro sul titolo, nel sottomenu **Colori**, che contiene:
  - Sfondo…;
  - Testo del titolo…;
  - Testo delle icone…;
  - Ripristina colori predefiniti.
- **Ombra dei nomi automatica:** nera semitrasparente per i testi chiari, bianca semitrasparente per quelli scuri (soglia di luminosità 128). Anche la scritta "Trascina qui le icone" usa il colore dei nomi.
- **Impostazioni:** colori predefiniti del testo del titolo e delle icone per i nuovi contenitori.
- **Salvataggio:** i colori sono in `FenceData` (`TitleColorArgb`, `LabelColorArgb`; 0 vuol dire bianco). Gli stati e le istantanee salvati prima continuano a funzionare e usano il bianco.

### Perché
- **Leggibilità:** la richiesta dell'utente era poter usare due colori diversi per titolo e nomi delle icone. L'ombra automatica mantiene i testi leggibili anche quando sono scuri.
- **Barra del titolo:** il suo colore resta ricavato da quello dello sfondo, come concordato.

### File coinvolti
- `Model/Models.cs`, `Fences/Fence.cs`, `Fences/FenceWindow.cs`, `Fences/FenceManager.cs`
- `UI/TrayApp.cs`, `UI/Dialogs.cs`
- `README.md`

### Questioni aperte
- Se servisse, si può aggiungere un colore indipendente anche per la barra del titolo.

---

## 2026-11-15 — Correzione: trascinamento dal contenitore al desktop

### Cosa è stato fatto
- **Il problema:** trascinando una cartella dal contenitore a un punto vuoto del desktop, Esplora risorse mostrava "La cartella di destinazione e quella di origine coincidono". Il rilascio arrivava infatti a Esplora risorse, che provava a spostare l'elemento nella cartella Desktop in cui si trova già.
- **La correzione:** il trascinamento in uscita usa una sorgente propria (`IDropSource`, classe `FenceDropSource`), passata a `SHDoDragDrop`.
  - **Pulsante rilasciato su un punto vuoto del desktop** (nessun contenitore e nessuna icona sotto il mouse): il rilascio viene annullato prima che arrivi a Esplora risorse, e il programma toglie l'elemento dal contenitore e lo mette nel punto di rilascio.
  - **Rilascio su un'icona del desktop** (Cestino, una cartella), **su un contenitore, in una cartella o in un altro programma:** tutto resta come prima.

### Perché
- **Senza messaggio:** il comportamento atteso (l'icona esce dal contenitore e resta dove la si lascia) si ottiene senza il messaggio di conflitto.
- **Alternativa scartata:** permettere solo "copia" sopra il desktop, perché rischiava di creare duplicati.

### File coinvolti
- `Fences/FenceManager.cs` (`FenceDropSource`, `IsEmptyDesktopPoint`, `BeginDragOut`).
- `Native/ShellInterop.cs` (`IOleDropSource`, costanti `DRAGDROP_S_*`).

### Questioni aperte
- Da verificare sul PC reale, anche trascinando più elementi insieme e rilasciando sul Cestino.

---

## 2026-11-15 — Passaggio all'approccio B (versione 0.2.0)

### Cosa è stato deciso o fatto

- **Sospese su richiesta dell'utente** sette richieste:
  1. più lingue;
  2. scorrimento interno;
  3. chiusura a sola barra del titolo;
  4. avvio automatico;
  5. ripristino di "Allinea alla griglia" alla chiusura;
  6. contenitore per i nuovi file;
  7. versioni automatiche.

  Lo scorrimento interno è stato comunque incluso nell'approccio B, che lo rende possibile.
- **Cambio di approccio, da A a B:** i contenitori non spostano più le icone vere. Mostrano da sé icone e nomi dei file che contengono, e gli originali vengono tolti dalla vista del desktop.
  Questo **sostituisce** la decisione del 15/11 "Icone vere (approccio A)".
- **Prova di fattibilità del parcheggio fuori schermo** (opzione "a"), fatta sul PC dell'utente con `probe/FenceProbe.exe`. Esito negativo, ripetuto tre volte con lo stesso risultato:
  - posizioni provate: a destra, sotto e a sinistra dei monitor, in una zona non coperta da nessun monitor, e a 30000,30000;
  - Windows accetta le posizioni, ma un semplice aggiornamento del desktop (F5) riporta tutte le icone sullo schermo;
  - il desktop dell'utente è stato ripristinato ogni volta senza differenze (80 icone, nessuna spostata).
- **Scelta l'opzione "b": attributo "nascosto" sui file dei contenitori.**
  - Il programma tiene l'elenco dei file nascosti da lui (`HiddenByApp` in `stato.json`) e rende visibili solo quelli. I file nascosti dall'utente non vengono mai toccati.
  - **Chiusura regolare:** gli originali tornano visibili, disposti nell'area di ciascun contenitore.
  - **Avvio:** vengono nascosti di nuovo.
  - **Elimina contenitore:** i suoi file tornano visibili nell'area che occupava.
  - Le icone libere che finiscono sotto un contenitore vengono spostate in un punto libero (controllo ogni 1,5 secondi).
- **Finestra del contenitore:** figlia della ListView del desktop, con trasparenza per pixel (`UpdateLayeredWindow`).
  - **Aspetto:** sfondo colorato semitrasparente, titolo, icone della shell con le frecce dei collegamenti, nomi con ombra, barra di scorrimento.
  - **Interazioni:** selezione (clic, Ctrl, Maiusc, rettangolo, Ctrl+A), doppio clic o Invio per aprire, menu contestuale completo di Windows (con in cima "Togli dal contenitore" e "Rinomina"), F2, Canc (Cestino), Ctrl+C e Ctrl+X, frecce, rotellina.
- **Trascinamento:**
  - in uscita con `SHDoDragDrop` e l'oggetto dati della shell;
  - in entrata con `IDropTarget` registrato sulla finestra;
  - dal desktop o da un altro contenitore cambia solo l'appartenenza;
  - da un'altra cartella: spostamento sul desktop se è sullo stesso disco, copia se è su un altro disco (Ctrl e Maiusc come in Esplora risorse);
  - durante il trascinamento in uscita gli originali tornano visibili, così chi li sposta in un'altra cartella non li ritrova nascosti;
  - al rilascio, il programma restituisce "nessun effetto" alla sorgente, che quindi non cancella mai l'originale.
- **Rinomine, eliminazioni e modifiche** fatte anche fuori dal programma vengono seguite con `FileSystemWatcher` sulla cartella Desktop dell'utente.
- **Desktop pubblico:** le sue icone sono escluse dai contenitori, con un avviso, perché nasconderle richiederebbe i diritti di amministratore.
- **Avvisi all'avvio:** desktop sincronizzato con OneDrive (una sola volta) e "Mostra elementi nascosti" attivo in Esplora risorse.
- **Dalla versione 0.1 restano:**
  - salvataggio JSON e istantanee;
  - più monitor (coordinate relative al monitor);
  - riavvio di Esplora risorse;
  - doppio clic per nascondere tutto;
  - disattivazione di "Disponi automaticamente" e "Allinea alla griglia", che servono ancora per le icone libere.

### Perché

- **Scelta di B:** l'utente ha scelto l'approccio B per avere scorrimento e chiusura a barra del titolo senza i limiti dell'approccio A.
- **Opzione b anziché il parcheggio fuori schermo:** il parcheggio non è stabile.
- **Opzione b anziché lo spostamento in cartelle (opzione "c"):** la "c" cambierebbe il percorso dei file.
- **Alternative scartate:**
  - **Opzione "c", cartelle per contenitore:** i collegamenti che puntano ai file si romperebbero.
  - **Iniezione di una DLL in Esplora risorse:** rischiosa.

### File coinvolti

- **Nuovi:**
  - `Shell/DesktopFolders.cs`, `Shell/ShellItems.cs`, `Shell/ShellContextMenu.cs`, `Shell/FileOps.cs`;
  - `Fences/FenceWindow.cs`, `Fences/IFenceHost.cs`.
- **Riscritti:** `Fences/Fence.cs`, `Fences/FenceManager.cs`, `Native/ShellInterop.cs`.
- **Modificati:** `Native/Win32.cs`, `Desktop/ShellDesktop.cs`, `Model/Models.cs`, `Model/Storage.cs`, `UI/TrayApp.cs`, `Program.cs`, `README.md`, `FenceAlternative.csproj` (versione 0.2.0).
- **Eliminati** (spostati in `_da_eliminare/`): `Fences/FenceWindows.cs`, `Fences/DesktopChildWindow.cs`, `Desktop/DesktopHost.cs`.
- **Prova di fattibilità:** `probe/` (programma e risultati in `risultati-prova.txt` e `prove-precedenti/`).

### Questioni aperte o cose da fare in seguito

- **Da provare sul PC reale:**
  - trasparenza per pixel della finestra figlia della ListView;
  - trascinamento in entrata e in uscita;
  - menu contestuale con i sottomenu ("Invia a", "Apri con").
- **Non ancora disponibili:**
  - rinomina direttamente sotto l'icona (oggi si usa una piccola finestra);
  - Incolla (Ctrl+V) dentro un contenitore;
  - icone di sistema (Cestino, Questo PC);
  - icone del desktop pubblico;
  - anteprime delle immagini al posto dell'icona.
- **Restano sospese** le richieste 1 e da 3 a 7 elencate sopra.

---

## 2026-11-15 — Avvio del progetto e prima versione (0.1.0)

### Cosa è stato deciso o fatto

- **Obiettivo:** programma per Windows che, come Fences 2.0, raggruppa le icone del desktop in contenitori, ne controlla la posizione e permette di salvare e ripristinare la disposizione.
- **Tecnologia:** C# con .NET 8 e WinForms. Il programma vive nell'area di notifica e non ha una finestra principale.
- **Icone vere (approccio "A"):** il programma sposta le icone reali di Esplora risorse e non le ridisegna.
  - Per leggere e spostare le icone usa l'interfaccia documentata della shell (`IShellWindows` → `IShellBrowser` → `IFolderView2`): `GetItemPosition` e `SelectAndPositionItems`.
  - Le icone sono identificate dal percorso completo (`SIGDN_DESKTOPABSOLUTEPARSING`), che è stabile e univoco.
  - All'avvio disattiva "Disponi automaticamente" e "Allinea alla griglia" (`SetCurrentFolderFlags`), avvisando l'utente.
- **Come è fatto un contenitore:** due finestre.
  - **Sfondo** semitrasparente: è figlio della `WorkerW` dello sfondo del desktop, quindi sta dietro le icone e non intercetta i clic.
  - **Cornice** (titolo e bordo): è figlia della ListView del desktop, sopra le icone, e la sua forma esclude l'interno. I clic al centro arrivano quindi alle icone vere.
  - Se la `WorkerW` non si trova, il contenitore ha solo la cornice.
- **Regole di raggruppamento:**
  - un'icona entra in un contenitore quando l'utente la trascina dentro, oppure quando compare nuova al suo interno;
  - esce quando l'utente la trascina fuori;
  - spostare o ridimensionare un contenitore sopra icone libere non le "cattura".
- **Disposizione:**
  - le icone di un contenitore stanno in griglia, nell'ordine scelto trascinandole (oppure in ordine di nome, dal menu del contenitore);
  - seguono il contenitore anche durante il trascinamento;
  - se non ci stanno, il contenitore si allunga verso il basso.
- **Rilevamento delle modifiche:** il programma legge le posizioni delle icone ogni 0,7 secondi. Dopo che è stato il programma stesso a spostare un'icona, la lettura successiva non la conta come spostamento dell'utente.
- **Più monitor:**
  - contenitori e posizioni delle icone sono salvati in coordinate relative al monitor (nome del dispositivo e scostamento);
  - quando cambia la configurazione dei monitor il programma li ricolloca; se un monitor non c'è più, usa quello principale;
  - le dimensioni seguono il DPI di ciascun monitor (il programma è PerMonitorV2).
- **Salvataggio:** in `%AppData%\FenceAlternative`, in formato JSON.
  - `stato.json` contiene impostazioni e disposizione attuale. Si salva da solo 1 secondo dopo ogni modifica e viene ripristinato all'avvio.
  - Le istantanee hanno un nome e stanno in `Istantanee\*.json`. Si possono ripristinare, rinominare, eliminare, esportare e importare.
  - Prima di ogni ripristino viene salvata in automatico l'istantanea "Automatica – prima del ripristino".
  - I file sono scritti in modo atomico (file temporaneo seguito da sostituzione). Un `stato.json` danneggiato viene conservato in copia e il programma riparte da zero.
- **Nascondere tutto:** doppio clic su un punto vuoto del desktop (si può disattivare). Il programma usa la funzione di Windows "Mostra icone del desktop", così in caso di chiusura improvvisa l'utente può riattivare le icone dal menu del desktop.
- **Robustezza:**
  - dopo un riavvio di Esplora risorse (messaggio `TaskbarCreated`) il programma ricostruisce tutto in automatico;
  - se la shell non risponde, ritenta il collegamento ogni 2,5 secondi;
  - può girare una sola copia del programma alla volta;
  - un registro diagnostico viene scritto in `registro.log`.
- **Interfaccia:** in italiano.

### Perché

- Le icone vere mantengono tutto il comportamento nativo (apertura, clic destro, rinomina, trascinamento) ed è il funzionamento di Fences 2.0.
- `IFolderView2` è documentata e non richiede di leggere o scrivere la memoria di Esplora risorse (`VirtualAllocEx` e messaggi `LVM_*`), che è più fragile.
- Mettere lo sfondo nella `WorkerW` e la cornice sopra le icone, con l'interno escluso, permette di non iniettare codice in Esplora risorse.
- Non catturare le icone quando si sposta un contenitore evita raggruppamenti involontari.
- **Alternative scartate:**
  - **Contenitori che disegnano le proprie icone (approccio B):** bisognerebbe rifare clic destro, trascinamento e rinomina, e nascondere gli originali è fragile.
  - **Contenitori legati a cartelle (approccio C):** i file verrebbero spostati, quindi non è un vero raggruppamento delle icone del desktop.
  - **Electron, come in Editor MD:** non può dialogare con le finestre di Esplora risorse senza moduli nativi.
  - **Iniezione di una DLL in Esplora risorse:** rischiosa per la stabilità e spesso bloccata dagli antivirus.

### File coinvolti

- `src/FenceAlternative/FenceAlternative.csproj`, `app.manifest`, `Program.cs`
- `src/FenceAlternative/Native/Win32.cs`, `Native/ShellInterop.cs`: dichiarazioni Win32 e COM
- `src/FenceAlternative/Desktop/ShellDesktop.cs`: lettura e spostamento delle icone
- `src/FenceAlternative/Desktop/DesktopHost.cs`: ricerca della `WorkerW`
- `src/FenceAlternative/Desktop/MonitorHelper.cs`: coordinate relative al monitor
- `src/FenceAlternative/Desktop/DoubleClickHook.cs`: doppio clic sul desktop
- `src/FenceAlternative/Fences/Fence.cs`, `FenceWindows.cs`, `DesktopChildWindow.cs`: il contenitore e le sue finestre
- `src/FenceAlternative/Fences/FenceManager.cs`: logica di raggruppamento, disposizione, istantanee
- `src/FenceAlternative/Model/Models.cs`, `Model/Storage.cs`: dati e salvataggio JSON
- `src/FenceAlternative/UI/TrayApp.cs`, `UI/Dialogs.cs`: menu e finestre di dialogo
- `src/FenceAlternative/Util/Log.cs`: registro diagnostico e percorsi
- `build.cmd`, `README.md`, `release/`

### Questioni aperte o cose da fare in seguito

- **Da provare sul PC reale:**
  - la creazione delle finestre figlie del desktop su Windows 11 24H2 (nuova struttura di `Progman`/`WorkerW`);
  - la scorrevolezza durante il trascinamento dei contenitori.
- **Limiti noti:**
  - non c'è lo scorrimento interno: se le icone superano l'altezza del monitor, quelle in più finiscono sotto il bordo del contenitore;
  - le icone libere possono restare sotto un contenitore, se ci si sposta sopra il contenitore;
  - le icone che Windows sposta da sé nell'intervallo prima che il programma rilevi un cambio di monitor (meno di un secondo) vengono registrate nella nuova posizione.
- **Rimandate su indicazione dell'utente:**
  - contenitori che si chiudono lasciando visibile solo il titolo;
  - regole automatiche (es. "i `.pdf` nel contenitore Documenti");
  - avvio automatico con Windows.
- Valutare un'istantanea automatica per ogni configurazione di monitor, da ripristinare quando quella configurazione torna.
- La compilazione nell'ambiente di Claude usa le librerie di riferimento .NET 8.0.24 del PC dell'utente: è solo una verifica, la compilazione ufficiale si fa con `build.cmd`.
