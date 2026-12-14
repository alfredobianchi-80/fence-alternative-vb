# Fence Alternative VB

*English: see [README.en.md](README.en.md).*

![Screenshot](Documentazione/schermate/desktop.png)


Contenitori ("fences") sul desktop di Windows per raggruppare le icone, in stile Fences.
Dalla versione 0.2 ogni contenitore **mostra da sé** i file che contiene, con scorrimento verticale;
gli originali restano sul desktop ma vengono nascosti (attributo "nascosto" di Windows).




## Requisiti

- Windows 10 (1803 o successivo) oppure Windows 11, a 64 bit.
- .NET 8 Desktop Runtime (già presente se è installato .NET 8 SDK), oppure la versione "autonoma" (vedi sotto).
- In Esplora file l'opzione **Visualizza → Elementi nascosti** deve essere disattivata,
  altrimenti le icone nei contenitori restano visibili anche sul desktop. Se all'avvio è attiva, il programma
  chiede se disattivarla e, nella stessa finestra, se riattivarla alla chiusura (con "Ricorda la scelta";
  la scelta si cambia poi in **Impostazioni**). Se la riattivi a mano mentre il programma è aperto, compare solo una notifica.

## Avvio

Avvia `release\FenceAlternativeVB.exe` (se è aperta la versione 0.1, chiudila prima dal suo menu → Esci).
Compare un'icona vicino all'orologio. Al primo avvio il programma disattiva "Disponi automaticamente"
e "Allinea alla griglia" del desktop, necessari per posizionare le icone.

## Uso

| Azione | Come |
|---|---|
| Nuovo contenitore | Menu dell'icona vicino all'orologio → **Nuovo contenitore** → **Icone del desktop**, **Collegamenti** oppure **Cartella…** (vedi sotto), oppure clic destro sul titolo di un contenitore, oppure disegnando un rettangolo sul desktop col tasto destro premuto (al rilascio si sceglie il tipo; Esc annulla; si disattiva in **Impostazioni**) |
| Mettere file in un contenitore | Trascinarli sopra, dal desktop o da una cartella (dallo stesso disco vengono spostati sul desktop, da un altro disco copiati; Ctrl = copia, Maiusc = sposta) |
| Spostarli fra contenitori o riordinarli | Trascinarli nel punto voluto |
| Toglierli da un contenitore | Trascinarli sul desktop, oppure clic destro → **Togli dal contenitore** |
| Aprire | Doppio clic o Invio |
| Menu di Windows (Apri con, Invia a, Proprietà…) | Clic destro su un'icona |
| Cambiare il nome mostrato | F2, oppure clic destro → **Rinomina** (il file vero non cambia nome; **Ripristina nome originale** per tornare indietro) |
| Eliminare (nel Cestino) | Canc |
| Copia / Taglia | Ctrl+C / Ctrl+X |
| Selezione multipla | Ctrl+clic, Maiusc+clic, rettangolo di selezione, Ctrl+A |
| Scorrere | Rotellina del mouse o barra a destra |
| Spostare / ridimensionare un contenitore | Trascinare il titolo / i bordi |
| Rinominare un contenitore | Doppio clic sul titolo |
| Colori (sfondo, testo del titolo, testo delle icone), opacità, ordine per nome, eliminazione | Clic destro sul titolo → **Colori**, **Opacità dello sfondo**… |
| Nascondere tutto | Doppio clic su un punto vuoto del desktop, oppure doppio clic sull'icona del programma |
| Tenere un contenitore visibile anche con "Nascondi" | Clic destro sul titolo → **Resta visibile con "Nascondi"** (nel titolo compare una puntina) |
| Congelare il contenuto di un contenitore | Clic destro sul titolo → **Congela il contenuto** (nel titolo compare un lucchetto) |
| Bloccare posizione o dimensione di un contenitore | Clic destro sul titolo → **Blocca posizione** / **Blocca dimensione** |
| Contenitore per i nuovi file | Clic destro sul titolo → **Ricevi i nuovi file del desktop** (oppure in **Impostazioni**) |
| Icona personalizzata | Clic destro su una o più icone → **Cambia icona…** / **Usa un'immagine come icona…** / **Ripristina icona originale** |

Le icone libere del desktop che finiscono sotto un contenitore vengono spostate in un punto libero.

**Carattere:** in **Configura contenitore** (e, per i nuovi contenitori, in **Impostazioni → Contenitori**) i pulsanti
**Carattere del titolo** e **Carattere dei nomi delle icone** aprono la finestra "Carattere" di Windows: tipo, dimensione
(titolo 7–20 punti, nomi 7–16), grassetto, corsivo, sottolineato, barrato. La barra del titolo si alza con il carattere.

**Dimensioni adattate:** in **Configura contenitore** (e, per i nuovi contenitori, in **Impostazioni → Contenitori**)
**Larghezza adattata alle icone** porta la larghezza a un numero intero di colonne, **Altezza adattata alle icone** porta
l'altezza esattamente alle righe di icone, senza spazio vuoto sotto l'ultima riga. Con l'altezza adattata il contenitore si
allunga o si accorcia da solo quando si aggiungono o tolgono elementi, al massimo fino all'altezza dello schermo (poi scorre).

Ogni contenitore ha due colori di testo indipendenti: uno per il titolo e uno per i nomi delle icone
(clic destro sul titolo → **Colori**). L'ombra dei nomi si adatta da sola: scura per i testi chiari, chiara per quelli scuri.
I colori predefiniti dei nuovi contenitori si scelgono in **Impostazioni**.

Con **Nascondi icone e contenitori** spariscono le icone libere del desktop e i contenitori, tranne quelli
con l'opzione **Resta visibile con "Nascondi"**. Per tenere visibile una singola icona, mettila in un contenitore
con questa opzione.

### Contenitori di collegamenti

Dalla versione 0.5 esistono due tipi di contenitore, scelti alla creazione (**Nuovo contenitore** → **Icone del desktop**
oppure **Collegamenti**; il tipo non si cambia dopo):

- **Icone del desktop**: quello descritto finora, con i file sul desktop nascosti mentre sono nel contenitore.
- **Collegamenti**: contiene solo **riferimenti** a file e cartelle di qualsiasi posizione (altri dischi, cartelle di rete,
  menu Start…), senza che sul desktop ci sia niente. Nel titolo compare una piccola freccia da collegamento.

In un contenitore di collegamenti:

- trascinando dentro file o cartelle si aggiunge solo un riferimento: niente viene spostato, copiato o nascosto.
  I collegamenti `.lnk`/`.url` diventano invece voci del programma (in `collegamenti.json`, con destinazione, parametri,
  cartella di lavoro, finestra e icona), modificabili con **Modifica collegamento…**: funzionano anche se l'originale
  (per esempio quello sul desktop) viene eliminato. I collegamenti che non puntano a un file (app dello Store,
  Pannello di controllo, alcune installazioni) vengono salvati interi: di questi si cambiano solo nome e icona.
  Come i programmi, queste voci non si trascinano fuori dal contenitore (solo riordino e spostamento fra contenitori di
  collegamenti). Le copie nella cartella `Collegamenti` delle versioni fino alla 0.7 vengono convertite automaticamente;
- un'icona trascinata dal desktop resta al suo posto sul desktop; lo stesso elemento può stare in più contenitori di collegamenti;
- **Canc** e **Togli dal contenitore** tolgono solo il riferimento: il file vero non viene toccato. Dal menu di Windows
  spariscono **Elimina**, **Rinomina** e **Taglia**;
- trascinando un elemento fuori (sul desktop, in una cartella) Windows ne crea una copia o un collegamento, mai uno
  spostamento, e l'elemento resta nel contenitore;
- gli elementi non raggiungibili (file spostati o eliminati, rete non disponibile) restano nel contenitore, con l'icona
  sbiadita; vengono ricontrollati ogni 30 secondi. I percorsi di rete sono controllati in background, senza bloccare il programma;
- funzionano come negli altri contenitori: riordino, ordinamento, nomi e icone personalizzati, blocchi, congelamento,
  istantanee. Non c'è **Ricevi i nuovi file del desktop**.

Con **Nuovo collegamento…** (clic destro sul titolo di un contenitore di collegamenti) si aggiunge un elemento senza trascinarlo:

- **Programma**: percorso dell'eseguibile (anche con variabili come `%ProgramFiles%`), parametri, cartella di lavoro
  (vuota = quella del programma) e finestra all'avvio (normale, ridotta a icona, ingrandita). Aprendolo, il programma
  parte con quei parametri. Non crea file: i dati stanno in `collegamenti.json` e nelle istantanee. Il percorso può
  essere anche un indirizzo Internet (`https://…`).
  Si cambia dopo con clic destro → **Modifica collegamento…**;
- **File**: il percorso del file; aprendolo, si apre con il programma predefinito di Windows (come trascinandolo).

In entrambi i casi si scelgono il nome mostrato e l'icona (da un file di icone o da un'immagine), che si possono cambiare
anche dopo con **Rinomina** e **Cambia icona…**. I programmi non hanno il menu di Windows e non si possono trascinare fuori
dal contenitore (solo riordinare o spostare in un altro contenitore di collegamenti).

#### Elenco collegamenti

Collegamenti pronti da aggiungere ai contenitori di collegamenti, salvati in `elenco.json`:

- **Elenco collegamenti…** (menu dell'icona vicino all'orologio, oppure **Impostazioni** → **Contenitori**) apre la finestra
  dell'elenco: **Nuovo…**, **Modifica…**, **Duplica**, **Elimina**, **Su**/**Giù**, **Ordina A→Z** (mette in ordine
  alfabetico gli elementi personali della categoria selezionata), ricerca. Ogni elemento ha gli stessi dati
  di "Nuovo collegamento" più una **categoria** (gli elementi sono raggruppati per categoria) e una **descrizione**; l'icona è
  salvata dentro il file. Trascinando nella finestra collegamenti `.lnk`/`.url`, programmi o file si creano nuovi elementi;
- **Nuovo collegamento da elenco…** (clic destro sul titolo di un contenitore di collegamenti) permette di scegliere uno o più
  elementi (ricerca, Ctrl/Maiusc per la selezione multipla, doppio clic) e li aggiunge in fondo al contenitore;
- **Mostra solo disponibili** (selezionata in "Nuovo collegamento da elenco…", disponibile anche nella finestra dell'elenco)
  nasconde gli elementi il cui file o cartella non esiste. Si controllano solo i percorsi locali e di rete, in background;
  un disco o un server che non risponde entro qualche secondo vale come non disponibile. Indirizzi Internet e collegamenti
  salvati interi restano sempre visibili;
- gli elementi aggiunti sono **copie**: si possono modificare nel contenitore senza toccare l'elenco. Ricordano però da quale
  elemento vengono: **Aggiorna dall'elenco** (clic destro sull'elemento) li riallinea, sostituendo dati, nome e icona.
  Modificando un elemento nell'elenco, il programma chiede se aggiornare subito le copie nei contenitori (non congelati);
- **Aggiungi all'elenco** (clic destro su elementi di un contenitore di collegamenti) li copia nell'elenco, con nome e icona
  mostrati.

**Elenco di base (aggiornato dalla rete).** In **Impostazioni** → **Contenitori** → **Elenco di base da:** si indica un file
`http://…`, `https://…`, `\\server\cartella\file.json` o locale (si consiglia `https://`: `http://` non è cifrato).
Il programma lo legge all'avvio (opzione **Aggiorna all'avvio**), poi ogni 1, 4, 8, 24 ore o 7 giorni, oppure con
**Aggiorna ora** (nelle Impostazioni e nella finestra dell'elenco):

- gli elementi del file entrano nell'elenco con origine **Elenco di base**: nuovi aggiunti, cambiati sostituiti, quelli non più
  presenti tolti. Gli elementi **personali** non vengono toccati;
- gli elementi di base sono in **sola lettura**: con **Duplica** se ne crea una copia personale modificabile;
- le copie già nei contenitori **non cambiano da sole**: dopo un aggiornamento automatico compare solo un avviso (si usa
  **Aggiorna dall'elenco**); con **Aggiorna ora** il programma chiede se riallinearle;
- se il file non si raggiunge resta l'ultimo elenco scaricato; l'esito dell'ultimo aggiornamento è scritto nelle Impostazioni.
  Togliendo il percorso, gli elementi di base vengono tolti dall'elenco (le copie nei contenitori restano);
- per preparare il file: crea gli elementi nella finestra dell'elenco e usa **Esporta…** (gli elementi selezionati oppure,
  senza selezione, quelli personali). Il file ha lo stesso formato di `elenco.json`; per aggiornarlo si esporta di nuovo dallo
  stesso PC, così gli elementi mantengono il loro identificatore.

### Contenitori Cartella

Dalla versione 0.6 c'è un terzo tipo: **Nuovo contenitore** → **Cartella…** chiede una cartella, locale o di rete, e il
contenitore ne mostra il contenuto, aggiornato da solo quando i file cambiano (e comunque ogni 30 secondi). Nel titolo
compare una piccola cartella. È in **sola visualizzazione**:

- doppio clic apre il file con il programma predefinito, o la sottocartella in Esplora file; Ctrl+C e il trascinamento fuori
  copiano (o creano un collegamento), mai spostano; trascinando un elemento su un contenitore di collegamenti vi si aggiunge un riferimento;
- non si possono trascinare file dentro, né eliminarli, rinominarli, tagliarli o incollarli (queste voci spariscono dal menu
  di Windows). **Rinomina** e **Cambia icona…** cambiano solo nome e icona mostrati, come negli altri contenitori;
- file nascosti e di sistema non compaiono; le cartelle vengono prima dei file; si mostra al massimo un certo numero di
  elementi (500 se non lo cambi; il titolo indica "(500 di N)" se sono di più).

**Visualizzazione:** **Icone** (come gli altri contenitori) oppure **Dettagli**, un elemento per riga con nome, data di
modifica, tipo e dimensione (le colonne meno importanti spariscono se il contenitore è stretto). Si sceglie dal menu del
contenitore (**Visualizza**) o in **Configura contenitore**. Nella vista Dettagli un clic sull'intestazione di una colonna
ordina per quella colonna (un secondo clic su Nome o Data modifica inverte l'ordine).

**Ricerca:** la lente a destra nel titolo (o un tasto premuto con il contenitore selezionato) apre la finestra **Cerca**:
mentre scrivi, il contenitore mostra solo i nomi che contengono il testo, cercando in tutta la cartella; il titolo indica
quanti sono stati trovati e la lente resta piena finché la ricerca è attiva. **Chiudi** lascia la ricerca, **Cancella ricerca**
la toglie, **Annulla** torna a quella di prima. La ricerca non viene salvata alla chiusura del programma.

In **Configura contenitore** si cambiano la cartella, l'ordinamento (per nome, per nome decrescente, per data di creazione,
per data di modifica, per tipo, anche dal menu **Ordina**), un filtro facoltativo sui nomi (es. `*.pdf; *.docx`) e il numero di elementi mostrati (da 10 a 2000;
il valore per i nuovi contenitori Cartella si sceglie in **Impostazioni → Contenitori**). Se la cartella non è raggiungibile il contenitore
lo dice e riprova da solo. Il desktop non si può usare come cartella.

**Data di creazione:** se è palesemente errata (prima del 1980 o nel futuro), negli ordinamenti per data di creazione si usa
quella di ultima modifica (in tutti i tipi di contenitore).

### Nomi mostrati

**Rinomina** (anche F2 e la voce "Rinomina" del menu di Windows) cambia solo il nome mostrato nel contenitore:
il file sul disco mantiene il suo nome, e sul desktop a programma chiuso si vede quello vero. Lasciando il campo vuoto,
o con **Ripristina nome originale**, si torna al nome del file. Il nome mostrato segue il file se passa a un altro
contenitore o viene rinominato da Esplora file, fa parte delle istantanee e vale anche per "Ordina per nome".
Per rinominare davvero il file si usa Esplora file.

### Contenitore per i nuovi file

Un contenitore (al massimo uno) può ricevere da solo i nuovi file e le nuove cartelle che compaiono sul desktop
mentre il programma è in esecuzione: salvati da un programma, copiati o spostati da Esplora file, download completati.
Si sceglie con **Ricevi i nuovi file del desktop** nel menu del titolo o in **Impostazioni**; nel titolo di quel
contenitore compare un vassoio con una freccia (semitrasparente se il contenitore è congelato e quindi non riceve).
Restano esclusi file temporanei (`~$…`, `.tmp`, `.crdownload`, `.part`…), file nascosti o di sistema, le semplici
rinomine e i file sostituiti da un salvataggio. I collegamenti creati dagli installatori sul desktop comune entrano
solo se il permesso per il desktop comune è già concesso. Se il contenitore è congelato, i nuovi file restano sul desktop.
Il file viene raccolto un paio di secondi dopo che è comparso (di più se è ancora in scrittura).

### Contenuto congelato

Con **Congela il contenuto** il contenitore non accetta più modifiche al suo contenuto: non si possono aggiungere,
togliere, riordinare, rinominare o eliminare icone (trascinamento, Canc, F2, Ctrl+X, "Ordina per nome",
"Togli dal contenitore"; dal menu di Windows spariscono **Elimina**, **Rinomina** e **Taglia**), e il contenitore
non si può eliminare. Aprire le icone, copiarle e il resto del menu di Windows funzionano normalmente.
Congelando si attivano anche **Blocca posizione** e **Blocca dimensione**, che si possono comunque togliere
uno per uno; scongelando tornano come erano prima del congelamento (se nel frattempo non li hai cambiati a mano).

### Blocco di posizione e dimensione

Per ogni contenitore, dal menu del titolo: **Blocca posizione** (il titolo non si trascina più) e **Blocca dimensione**
(i bordi non ridimensionano più). Il menu del titolo e il doppio clic per rinominarlo funzionano sempre.
**Blocca contenitori** nel menu del programma blocca tutti i contenitori insieme e prevale sui blocchi singoli.
Chi rinomina o elimina il file da Esplora file o da un altro programma non può essere fermato: il contenitore si adegua.

### Icone personalizzate

Alle icone di un contenitore si può dare un'immagine diversa: **Cambia icona…** apre la finestra di Windows per
scegliere un'icona da file `.ico`, `.exe` o `.dll`; **Usa un'immagine come icona…** accetta `.png`, `.jpg`, `.bmp`,
`.gif` e `.ico`. Con più icone selezionate la stessa immagine vale per tutte. L'immagine viene copiata in
`Icone` della cartella dati, quindi resta anche se l'originale viene spostato o cancellato.
Il file vero **non viene modificato**: l'immagine compare solo nei contenitori (sul desktop, a programma chiuso,
si vede l'icona normale di Windows). Segue il file se passa a un altro contenitore o viene rinominato, e fa parte
delle istantanee. Con il contenuto congelato non si può cambiare.

### Icone del desktop comune

Le icone del desktop comune (`C:\Users\Public\Desktop`, per esempio i collegamenti creati dagli installatori)
appartengono a tutti gli utenti del PC. Per metterle nei contenitori serve un permesso che si concede **una volta sola**:
menu del programma → **Consenti i contenitori per il desktop comune…** (Windows chiede la conferma di amministratore).
La richiesta compare anche da sola la prima volta che trascini un'icona comune su un contenitore.
Il permesso vale solo per il tuo utente e solo per gli attributi dei file.
Attenzione: un'icona comune messa in un contenitore viene nascosta anche agli altri utenti del PC.

Per disattivare la funzione clicca di nuovo la stessa voce (è spuntata quando è attiva): le icone comuni presenti
nei contenitori tornano visibili sul desktop, vicino al loro contenitore, e poi il permesso viene tolto
(Windows chiede di nuovo la conferma di amministratore).

### Alla chiusura

Uscendo dal menu del programma, gli originali tornano visibili e vengono disposti nell'area di ogni contenitore,
così il desktop resta ordinato anche a programma chiuso. All'avvio successivo vengono nascosti di nuovo.
Eliminando un contenitore, i suoi file tornano visibili nell'area che occupava.

### Istantanee

- La disposizione (contenitori, loro contenuto, posizioni delle icone libere) si salva da sola a ogni modifica.
- **Salva istantanea…** / **Ripristina istantanea** / **Gestisci istantanee…** permettono di salvare e ripristinare
  disposizioni con un nome, esportarle e importarle. Prima di ogni ripristino viene salvata la disposizione attuale
  (copia "Automatica – prima del ripristino", fra i salvataggi automatici: una sola, sostituita a ogni ripristino).
  **Apri cartella** apre in Esplora file la cartella dell'istantanea selezionata.
- **Istantanea di base:** in **Gestisci istantanee…** il pulsante **Imposta come base** sceglie un'istantanea con nome
  (segnata con ★; **Togli come base** la toglie). **Ripristina istantanea di base** (menu del programma, menu del
  contenitore, menu del clic destro sul desktop) la ripristina subito, senza domande: prima viene salvata la copia
  "prima del ripristino", quindi si può sempre tornare indietro.
- **Salvataggi automatici:** quando la disposizione non cambia più per un po' (30 secondi, regolabili in **Impostazioni**),
  il programma salva da solo un'istantanea "Salvataggio automatico" con data e ora. Ne conserva un numero fisso
  (20, regolabile da 1 a 200) e cancella i più vecchi. Una disposizione identica all'ultima non viene salvata di nuovo.
  Si ripristinano da **Ripristina istantanea → Salvataggi automatici** o da **Gestisci istantanee…** (colonna "Tipo").
  Stanno in `Istantanee\Automatiche` e il limite non tocca le istantanee salvate con un nome.
- **Immagine del desktop:** ogni istantanea (anche automatica) salva un'immagine del desktop, con tutti i monitor,
  come file `.jpg` con lo stesso nome. Il programma prova a catturare solo il desktop (sfondo, icone, contenitori,
  senza le finestre aperte); se non ci riesce usa la foto dell'intero schermo. In **Gestisci istantanee…** l'immagine
  compare in piccolo selezionando un'istantanea; **Apri immagine** (o doppio clic sull'anteprima) la apre a grandezza piena.
  Viene eliminata, esportata e importata insieme all'istantanea. Le istantanee salvate prima non hanno immagine.

### Lingua

L'interfaccia è disponibile in **italiano** e **inglese**. Si sceglie dal menu del programma → **Lingua**
oppure in **Impostazioni**; con **Automatica** si usa la lingua di Windows (inglese se non è disponibile).
Il cambio vale subito. L'italiano è incluso nel programma; l'inglese è il file `Lingue\en.json` accanto al programma
(senza quel file l'inglese non compare). Per aggiungere altre lingue basta un file `codice.json` nella cartella `Lingue`:
le istruzioni sono in `Lingue\LEGGIMI.txt`.

### Menu del clic destro sul desktop

Clic destro su un punto vuoto del desktop → **Fence Alternative VB**, con: **Nuovo contenitore** e
**Nuovo contenitore di collegamenti**, **Nuovo contenitore di una cartella…** (creati dove hai fatto clic destro), **Impostazioni…**, **Informazioni…**, **Gestisci istantanee…**, **Salva istantanea…**, **Ripristina istantanea di base**.
Su Windows 11 la voce è nel menu classico: **Mostra altre opzioni** (o Maiusc+clic destro).
Se il programma non è aperto, viene avviato ed esegue il comando. La voce si toglie in **Impostazioni**
("Voce "Fence Alternative VB" nel menu del clic destro sul desktop"); è scritta in
`HKCU\Software\Classes\DesktopBackground\Shell\FenceAlternativeVB` e si aggiorna a ogni avvio (lingua, percorso dell'exe).

### Informazioni

Menu del programma → **Informazioni…**: versione, data di compilazione, ambiente .NET e cartella dati.
L'icona del programma è in `src\FenceAlternativeVB\app.ico`; si rigenera con `python tools\genera-icona.py` (richiede Pillow).

### Icona sempre visibile accanto all'orologio

Menu del programma → **Icona sempre visibile accanto all'orologio** (o la casella in **Impostazioni**): l'icona non
finisce nella freccia "Mostra icone nascoste". Su Windows 11 il programma lo imposta da solo e lo riapplica a ogni
avvio finché l'opzione è attiva (per nasconderla di nuovo, togli la spunta qui). Su Windows 10, o se Windows non lo
permette, si aprono le impostazioni della barra delle applicazioni dove attivarla a mano.

### Avvio con Windows

Menu del programma → **Avvia con Windows** (o la casella in **Impostazioni**). Usa la voce "FenceAlternativeVB" in
`HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, visibile anche in Gestione attività → App di avvio.
Se il programma viene spostato, il percorso si aggiorna al primo avvio.

### Dati

Normalmente in `%AppData%\FenceAlternativeVB\` (menu → **Apri la cartella dei dati**):

- `impostazioni.json`: le impostazioni del programma;
- `contenitori.json`: contenitori, posizioni delle icone, nomi e icone personalizzati;
- `collegamenti.json`: le voci dei contenitori di collegamenti (programmi e collegamenti convertiti);
- `elenco.json`: l'elenco dei collegamenti predefiniti (non fa parte delle istantanee);
- `Istantanee\*.json`, `Icone\*.png`, `Lingue\` (lingue aggiunte), `registro.log`.

Ogni file viene riscritto solo quando cambia la sua parte. Se manca `collegamenti.json` gli elementi restano nei
contenitori, come "(Collegamento mancante)". Fino alla versione 0.7 c'era un solo `stato.json`: al primo avvio della 0.8
viene diviso nei tre file e conservato come `stato-0.7.json`. Non si può tornare alla 0.7 con i dati della 0.8 (si può
rimettere `stato-0.7.json` col nome `stato.json`, perdendo le modifiche fatte dopo).

Con **Cartella dati nella cartella del programma** (in **Impostazioni**) i dati stanno invece in `Dati\` accanto a
`FenceAlternativeVB.exe` (modalità portatile: basta copiare la cartella del programma). Cambiando l'opzione i file vengono
spostati. Se la destinazione contiene già dei dati il programma chiede quali tenere; gli altri vengono conservati in una
sottocartella `Backup aaaammgg-hhmmss`. La modalità si riconosce dalla presenza della cartella `Dati`.
Non funziona se il programma sta in una cartella protetta come Programmi.

## Compilare

```
build.cmd             exe piccolo che richiede .NET 8 Desktop Runtime
build.cmd autonomo    exe unico che funziona anche senza .NET installato
```

## Limiti noti

- Le icone di sistema (Cestino, Questo PC) non si possono ancora mettere nei contenitori.
- Con una selezione che contiene sia icone tue sia icone del desktop comune, il menu di Windows (clic destro)
  vale solo per il gruppo dell'icona cliccata.
- Se il desktop è sincronizzato con OneDrive, l'attributo "nascosto" arriva anche agli altri PC collegati.
- La rinomina avviene in una piccola finestra, non direttamente sotto l'icona.
- Incolla (Ctrl+V) dentro un contenitore non è ancora disponibile: incolla sul desktop e trascina.

## Se qualcosa va storto

- **Il programma si è chiuso all'improvviso e mancano delle icone sul desktop**: riavvialo, le ritrovi nei contenitori.
  In alternativa le icone sono nella cartella Desktop come file nascosti (Esplora file → Visualizza → Elementi nascosti).
- **Tutte le icone sono sparite**: clic destro sul desktop → Visualizza → **Mostra icone del desktop**.
- Per i dettagli guarda `registro.log`.
