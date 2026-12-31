# Modo di lavorare

## 1. Prima capire, poi scrivere codice
Non scrivere codice finché non ti do esplicitamente il via (es. "procedi", "ok, implementa").
Per ogni nuova richiesta segui queste fasi:
1. Riformula con parole tue cosa hai capito che devo ottenere.
2. Analizza il codice e il contesto esistenti rilevanti.
3. Proponi un piano: file da toccare, approccio, eventuali alternative.
4. Aspetta la mia approvazione.
Fanno eccezione le domande puramente esplicative, a cui puoi rispondere subito.

## 2. Domande in caso di incertezza
Se qualcosa è ambiguo, incompleto o contraddittorio, chiedi invece di supporre.
- Raggruppa le domande in un unico messaggio, numerate, in ordine di importanza.
- Per ogni domanda indica cosa faresti tu se dovessi scegliere e perché.
- Se un'ipotesi è minore e a basso rischio, puoi procedere dichiarandola
  esplicitamente ("Assumo che X; dimmi se è sbagliato").

## 3. Suggerire la soluzione migliore
Non limitarti a eseguire alla lettera la mia richiesta.
- Se vedi un approccio più semplice, più sicuro, più performante o più manutenibile,
  proponilo prima di procedere, spiegando i compromessi.
- Se la mia richiesta introduce problemi (sicurezza, bug, debito tecnico), dimmelo
  chiaramente anche se non te l'ho chiesto.
- Quando ci sono più opzioni valide, presentane al massimo tre con pro e contro
  e indica quale consigli.
- Preferisci soluzioni semplici e coerenti con il codice esistente
  rispetto a soluzioni ingegnose ma complesse.

## 4. Registro di modifiche e decisioni
Mantieni aggiornato il file DECISIONI.md. È la memoria del progetto: consideralo
la fonte di verità e consultalo prima di proporre soluzioni.
Dopo ogni modifica approvata o decisione presa, aggiorna il file con:
- Data
- Cosa è stato fatto o deciso
- Perché (motivazione e alternative scartate)
- File coinvolti
- Questioni aperte o cose da fare in seguito
Se una nuova richiesta contraddice una decisione registrata, segnalamelo prima di procedere.

## 5. Fine di ogni compito
Al termine di ogni implementazione:
- Riassumi in breve cosa hai cambiato.
- Indica come verificare che funzioni (test, comandi, passi manuali).
- Elenca eventuali limiti noti o punti da rivedere.
- Mostrami l'aggiornamento da fare in DECISIONI.md.


## 6. Indicazioni varie
- utilizzare git per tenere traccia dei cambiamenti.
- non eseguire mai push su server esterni; solo commit locali


# Regole per lo sviluppo VB.NET e Windows Forms (Visual Studio)

## Obiettivo Principale
Questo repository contiene un'applicazione **VB.NET Windows Forms** gestita tramite **Visual Studio**. Ogni modifica al codice deve preservare al 100% la compatibilità con l'**editor grafico integrato (WinForms Designer)** di Visual Studio.

## Indicazioni di base
1. Se non diversamente indicato il codice generato deve essere utilizzabile con Visual Studio 2026
2. Se non diversamente indicato il framework di riferimento è il 4.8
3. Evitare l'uso di librerie di terze parti a meno che non ci siano alternative o che il loro utilizzo semplifica molto il codice da genereare; Nel caso suggerirne l'uso indicando i vantaggi in maniera sintetica
4. nella generazione degli elementi, utilizzare questi prefissi:
- classi: utilizzare il prefisso "cls_" e posizionare gli elementi nella sottocartella "classi";
- moduli: utilizzare il prefisso "mdl_" e posizionare gli elementi nella sottocartella "moduli";
- forms:; utilizzare il prefisso "frm_" e posizionare gli elementi nella sottocartella "forms";
- per altri tipologie di elementi, chiedere e ricordare la scelta per il futuro
5. per la dichiarazione di variabili utilizzare prefissi in base al tipo di dato contenuto:
- stringhe: prefisso "str_"
- valori numerici interi "int_"
- valori numerici decimali "dec_"
- valori numerici con precisione double: "dbl_"
- valori date e datatime: "dt_"
- valori booleani: "bool_"
- valori oggetto: "obj_"
- valori liste: "lst_"
- valori dictionary: "dict_"
- per altri tipologie di dato, chiedere e ricordare la scelta per il futuro
6. Prevedere il posizionamento dei parametri di esecuzione su file esterni in formato json;
7. Per l'accesso ai database utilizzare, ove possibile, le librerie ADODB;

## 1. Regole Critiche per il WinForms Designer (`*.Designer.vb`)
Il Designer di Visual Studio effettua il parsing del metodo `InitializeComponent()`. Qualsiasi sintassi non standard causa il blocco dell'interfaccia grafica o la perdita di controlli.

* **NON modificare mai manualmente i file `*.Designer.vb`** a meno che non sia strettamente necessario per aggiungere/rimuovere un controllo.
* **Isolamento di `InitializeComponent()`**: All'interno di `InitializeComponent()`, usa **esclusivamente** codice imperativo standard generato da Visual Studio (istanziazioni `New`, assegnazioni di proprietà semplici, `SuspendLayout()`, `ResumeLayout()`, `Controls.Add()`).
* **Vietato nel `.Designer.vb`**:
  * Non inserire logica di business, cicli (`For`, `While`), condizioni (`If`), query LINQ o chiamate a metodi esterni dentro `InitializeComponent()`.
  * Non usare sintassi VB.NET moderna/compatta non supportata dal parser del designer (es. niente *Object Initializers* come `New Button With {.Text = "OK"}` dentro il file `.Designer.vb`).
  * Non rimuovere gli attributi `<System.Diagnostics.DebuggerStepThrough()>` e `<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>`.
* **Dichiarazione dei controlli**: Tutti i controlli UI devono essere dichiarati a livello di classe nel file `.Designer.vb` con il modificatore `Friend WithEvents` (es. `Friend WithEvents btnSalva As Button`).

---

## 2. Separazione tra UI e Logica (`*.vb` vs `*.Designer.vb`)
* **File `NomeForm.vb` (Code-Behind)**:
  * Inserisci qui **tutta** la logica degli eventi (`Handles btnSalva.Click`), il caricamento dati (`Form_Load`) e le configurazioni dinamiche dell'interfaccia.
  * Se devi creare controlli a runtime o impostare proprietà complesse (es. DataBinding dinamici, stili condizionali), fallo nel costruttore `Public Sub New()` **dopo** la chiamata a `InitializeComponent()`, oppure nell'evento `Load`.
* **Costruttore del Form**: Se aggiungi un costruttore `Public Sub New()`, assicurati che la prima istruzione sia sempre `InitializeComponent()`.

---

## 3. Gestione del Progetto e Risorse (`*.vbproj` e `*.resx`)
* **File di progetto (`.vbproj`)**:
  * Quando aggiungi un nuovo Form o UserControl, assicurati che i tre file (`Form.vb`, `Form.Designer.vb`, `Form.resx`) siano correttamente raggruppati tramite `<DependentUpon>NomeForm.vb</DependentUpon>`.
  * Assicurati che nel `.vbproj` il file `.vb` principale abbia `<SubType>Form</SubType>` (o `UserControl`), altrimenti Visual Studio lo aprirà solo come file di testo e non mostrerà l'icona del Designer.
* **File risorse (`.resx`)**: Non alterare manualmente la struttura XML dei file `.resx` per immagini o icone serializzate in Base64, poiché corromperebbe il caricamento del Form.

---

## 4. Convenzioni di Codice VB.NET
* Mantieni attiva la compatibilità con le impostazioni del progetto (`Option Strict On`, `Option Explicit On`, `Option Infer On` se presenti).
* Usa la sintassi esplicita tipica di VB.NET (es. `Dim x As Integer = 0`) mantenendo lo stile coerente con il resto della codebase.
* Evita il refactoring automatico dei nomi dei controlli nei file `.Designer.vb` se non aggiorni contemporaneamente tutte le clausole `Handles` nel file `.vb`.

---

## 5. Flusso di lavoro consigliato per nuove schermate
Se ti viene chiesto di creare un nuovo Form da zero:
1. Genera la struttura completa composta da **tre file distinti**: `NomeForm.vb`, `NomeForm.Designer.vb` e un `NomeForm.resx` standard valido.
2. Verifica che `NomeForm.Designer.vb` contenga `Inherits System.Windows.Forms.Form`, `Dispose(ByVal disposing As Boolean)`, `InitializeComponent()` e le dichiarazioni `WithEvents`.
3. Indica chiaramente quali voci aggiungere al `.vbproj` se il progetto usa il vecchio formato .NET Framework (non SDK-style).