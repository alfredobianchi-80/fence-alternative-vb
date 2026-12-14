Imports System.Collections.Generic
Imports System.Drawing
Imports System.Runtime.InteropServices.ComTypes

Namespace Fences

    ''' <summary>Operazioni che la finestra di un contenitore chiede al gestore.</summary>
    Friend Interface IFenceHost
        ''' <summary>Dimensione delle icone del desktop a 96 DPI.</summary>
        ReadOnly Property DesktopIconSize As Integer
        ReadOnly Property Locked As Boolean

        Sub OpenItems(fence As Fence, items As IReadOnlyList(Of String))
        Sub DeleteItems(fence As Fence, items As IReadOnlyList(Of String))
        ''' <summary>Chiede il nome da mostrare nel contenitore (il file non viene rinominato).</summary>
        Sub RenameItem(fence As Fence, item As String)

        ''' <summary>Nome mostrato: quello scelto con "Rinomina", altrimenti quello di Windows.</summary>
        Function DisplayName(item As String) As String
        Function HasCustomName(item As String) As Boolean
        Sub ResetCustomNames(fence As Fence, items As IReadOnlyList(Of String))
        Sub RemoveFromFence(fence As Fence, items As IReadOnlyList(Of String))
        Sub BeginDragOut(fence As Fence, items As IReadOnlyList(Of String))

        ''' <summary>Effetto da mostrare mentre si trascina qualcosa sul contenitore (DROPEFFECT_*).</summary>
        Function QueryDrop(fence As Fence, data As IDataObject, keyState As UInteger) As UInteger
        Sub Drop(fence As Fence, data As IDataObject, keyState As UInteger, insertIndex As Integer)

        ''' <summary>Icona personalizzata dell'elemento alla dimensione richiesta, o null se non ne ha.</summary>
        Function CustomIcon(item As String, sizePx As Integer) As Bitmap
        Function HasCustomIcon(item As String) As Boolean

        ''' <summary>Icona da disegnare per l'elemento: personalizzata, di Windows o generica (elementi non raggiungibili).</summary>
        Function ItemIcon(fence As Fence, item As String, sizePx As Integer) As Bitmap

        ''' <summary>Elemento di un contenitore di collegamenti che ora non è raggiungibile (disegnato sbiadito).</summary>
        Function IsItemUnavailable(fence As Fence, item As String) As Boolean

        ''' <summary>Elemento accessibile senza rischio di blocchi: del desktop, oppure di un collegamento già verificato.</summary>
        Function IsItemReachable(fence As Fence, item As String) As Boolean

        ''' <summary>Elemento che è un programma (eseguibile con parametri) di un contenitore di collegamenti.</summary>
        Function IsProgramItem(item As String) As Boolean

        ''' <summary>Testo mostrato al posto delle icone quando il contenitore è vuoto (dipende dal tipo e, per le cartelle, dallo stato).</summary>
        Function EmptyHint(fence As Fence) As String

        ''' <summary>Aggiunta al titolo (es. "(500 di 1234)" per una cartella con troppi elementi), o vuoto.</summary>
        Function TitleSuffix(fence As Fence) As String

        ''' <summary>Apre la ricerca di un contenitore Cartella, con il testo iniziale indicato (tasto premuto) o vuoto.</summary>
        Sub RequestSearch(fence As Fence, initialText As String)

        ''' <summary>Apre la finestra "Modifica collegamento" per un programma.</summary>
        Sub EditProgram(fence As Fence, item As String)
        ''' <summary>Vista Dettagli: clic sull'intestazione della colonna (0 = nome, 1 = data di modifica, 2 = tipo).</summary>
        Sub SortFolderByColumn(fence As Fence, column As Integer)
        ''' <summary>Vista Dettagli: data di modifica, dimensione e tipo di un elemento (null se non noti).</summary>
        Function FolderItemInfo(fence As Fence, item As String) As FolderEntryInfo
        ''' <summary>Altezza adattata: il contenuto è cambiato, il contenitore va ridimensionato (dopo il disegno in corso).</summary>
        Sub RequestRefit(fence As Fence)
        ''' <summary>Fra gli elementi ce n'è almeno uno copiato da un elemento dell'elenco che esiste ancora?</summary>
        Function CanUpdateFromCatalog(items As IReadOnlyList(Of String)) As Boolean
        ''' <summary>"Aggiorna dall'elenco": riallinea gli elementi all'elemento dell'elenco da cui vengono.</summary>
        Sub UpdateItemsFromCatalog(fence As Fence, items As IReadOnlyList(Of String))
        ''' <summary>"Aggiungi all'elenco": copia gli elementi nell'elenco dei collegamenti.</summary>
        Sub AddItemsToCatalog(fence As Fence, items As IReadOnlyList(Of String))
        Sub RequestCustomIcon(fence As Fence, items As IReadOnlyList(Of String), action As CustomIconAction)

        Sub ShowFenceMenu(fence As Fence, screen As Point)
        Sub RenameFence(fence As Fence)
        Sub MoveSizeStarted(fence As Fence)
        Sub MoveSizeEnded(fence As Fence, bounds As Rectangle)
    End Interface

    ''' <summary>Richiesta dal menu di un'icona: scegliere un'icona, un'immagine o tornare all'originale.</summary>
    Friend Enum CustomIconAction
        FromIconFile
        FromImage
        Reset
    End Enum

End Namespace
