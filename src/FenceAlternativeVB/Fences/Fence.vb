Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports FenceAlternative.Desktop
Imports FenceAlternative.Model
Imports FenceAlternative.Native.Win32

Namespace Fences

    ''' <summary>Un contenitore: dati (titolo, colore, file contenuti, posizione) e la sua finestra.</summary>
    Friend NotInheritable Class Fence
        Implements IDisposable

        Public ReadOnly Property Id As Guid

        ''' <summary>Tipo di contenitore (fisso dalla creazione).</summary>
        Public ReadOnly Property Kind As FenceKind

        ''' <summary>Contenitore di icone del desktop (i file vengono nascosti mentre ci sono dentro).</summary>
        Public ReadOnly Property IsDesktop As Boolean
            Get
                Return Kind = FenceKind.Desktop
            End Get
        End Property

        ''' <summary>Contenitore di collegamenti (riferimenti scelti dall'utente).</summary>
        Public ReadOnly Property IsLinks As Boolean
            Get
                Return Kind = FenceKind.Links
            End Get
        End Property

        ''' <summary>Contenitore che mostra il contenuto di una cartella (sola visualizzazione).</summary>
        Public ReadOnly Property IsFolder As Boolean
            Get
                Return Kind = FenceKind.Folder
            End Get
        End Property

        ''' <summary>Contenitori Cartella: cartella mostrata, ordinamento (0–6, vedi FolderItems.MaxSort) e filtro.</summary>
        Public Property FolderPath As String = ""
        Public Property FolderSort As Integer
        Public Property FolderFilter As String = ""
        Public Property FolderMaxItems As Integer = FolderItems.DefaultMaxItems

        ''' <summary>Solo contenitori Cartella: 0 = icone, 1 = dettagli (un elemento per riga, con colonne).</summary>
        Public Property FolderView As Integer

        ''' <summary>Contenitore Cartella in vista Dettagli.</summary>
        Public ReadOnly Property IsDetailsView As Boolean
            Get
                Return IsFolder AndAlso FolderView = 1
            End Get
        End Property

        ''' <summary>Contenitori Cartella: testo cercato (filtra i nomi mostrati; vale finché il programma è aperto, non viene salvato).</summary>
        Public Property SearchText As String = ""

        Public Property Title As String
        Public Property Color As Color
        Public Property Opacity As Double

        ''' <summary>Colore del testo del titolo.</summary>
        Public Property TitleColor As Color

        ''' <summary>Colore dei nomi delle icone.</summary>
        Public Property LabelColor As Color

        ''' <summary>Resta visibile quando si usa "Nascondi icone e contenitori".</summary>
        Public Property AlwaysVisible As Boolean

        ''' <summary>Contenuto congelato: nessuna icona aggiunta, tolta, riordinata, rinominata o eliminata dal contenitore.</summary>
        Public Property Frozen As Boolean

        ''' <summary>Posizione e dimensione bloccate per questo contenitore (oltre al blocco generale).</summary>
        Public Property LockPosition As Boolean
        Public Property LockSize As Boolean
        Public Property LockPositionBeforeFreeze As Boolean?
        Public Property LockSizeBeforeFreeze As Boolean?

        ''' <summary>Riceve i nuovi file che compaiono sul desktop.</summary>
        Public Property ReceivesNewFiles As Boolean

        ''' <summary>Larghezza adattata alle icone: sempre un numero intero di colonne, nessuno spazio a destra dell'ultima.</summary>
        Public Property FitWidth As Boolean

        ''' <summary>Altezza adattata: quella delle righe di icone, al massimo l'altezza dello schermo (poi si scorre).</summary>
        Public Property FitHeight As Boolean

        ''' <summary>Dimensione del testo dei nomi delle icone, in punti (è la dimensione di LabelFont).</summary>
        Public Property LabelFontSize As Double
            Get
                Return LabelFont.Size
            End Get
            Set(value As Double)
                LabelFont.Size = value
            End Set
        End Property

        ''' <summary>Carattere del titolo e dei nomi delle icone.</summary>
        Public Property TitleFont As New FontSpec(FontSpec.DefaultFamily, FontSpec.DefaultTitleSize, FontSpec.DefaultTitleStyle)
        Public Property LabelFont As New FontSpec(FontSpec.DefaultFamily, 9.0, 0)

        ''' <summary>Percorsi completi degli elementi contenuti, nell'ordine di visualizzazione.</summary>
        Public ReadOnly Property Items As List(Of String)

        Private _bounds As Rectangle
        Private _monitor As String = ""
        Private _relativeBounds As Rectangle

        ''' <summary>Rettangolo in coordinate schermo (pixel fisici).</summary>
        Public Property Bounds As Rectangle
            Get
                Return _bounds
            End Get
            Private Set(value As Rectangle)
                _bounds = value
            End Set
        End Property

        ''' <summary>Monitor e posizione relativa: usati per il salvataggio e quando cambia la configurazione dei monitor.</summary>
        Public Property Monitor As String
            Get
                Return _monitor
            End Get
            Private Set(value As String)
                _monitor = value
            End Set
        End Property

        Public Property RelativeBounds As Rectangle
            Get
                Return _relativeBounds
            End Get
            Private Set(value As Rectangle)
                _relativeBounds = value
            End Set
        End Property

        Public Property Window As FenceWindow

        Public Sub New(data As FenceData, fallbackColor As Color)
            Id = If(data.Id = Guid.Empty, Guid.NewGuid(), data.Id)
            Kind = If([Enum].IsDefined(GetType(FenceKind), data.Kind), data.Kind, FenceKind.Desktop)
            Title = data.Title
            Color = If(data.ColorArgb = 0, fallbackColor, Color.FromArgb(data.ColorArgb))
            Opacity = data.Opacity
            TitleColor = If(data.TitleColorArgb = 0, Color.White, Color.FromArgb(data.TitleColorArgb))
            LabelColor = If(data.LabelColorArgb = 0, Color.White, Color.FromArgb(data.LabelColorArgb))
            AlwaysVisible = data.AlwaysVisible
            Frozen = data.Frozen
            FolderPath = If(data.FolderPath, "")
            FolderSort = Math.Clamp(data.FolderSort, 0, FolderItems.MaxSort)
            FolderView = Math.Clamp(data.FolderView, 0, 1)
            FolderFilter = If(data.FolderFilter, "")
            FolderMaxItems = FolderItems.ClampMaxItems(data.FolderMaxItems)
            ReceivesNewFiles = data.ReceivesNewFiles AndAlso Kind = FenceKind.Desktop ' solo i contenitori del desktop ricevono i nuovi file
            FitWidth = data.FitWidth
            FitHeight = data.FitHeight
            TitleFont = New FontSpec(data.TitleFontFamily, ClampTitleFontSize(data.TitleFontSize), data.TitleFontStyle)
            LabelFont = New FontSpec(data.LabelFontFamily, ClampFontSize(data.LabelFontSize), data.LabelFontStyle)
            LockPosition = data.LockPosition
            LockSize = data.LockSize
            LockPositionBeforeFreeze = data.LockPositionBeforeFreeze
            LockSizeBeforeFreeze = data.LockSizeBeforeFreeze
            ' contenitori Cartella: gli elementi si leggono dalla cartella
            Items = If(Kind = FenceKind.Folder, New List(Of String)(), New List(Of String)(data.Items))
            Monitor = data.Monitor
            RelativeBounds = New Rectangle(data.Bounds.X, data.Bounds.Y, data.Bounds.Width, data.Bounds.Height)
            ReanchorToMonitor()
        End Sub

        ' ---- Misure, scalate col DPI del monitor ----
        Public ReadOnly Property Dpi As Integer
            Get
                Return DpiAt(Bounds.Left + Bounds.Width \ 2, Bounds.Top + Bounds.Height \ 2)
            End Get
        End Property

        Public Function Scale(v As Integer) As Integer
            Return CInt(Math.Round(v * Dpi / 96.0))
        End Function

        ''' <summary>Altezza della barra del titolo: 28 pixel (a 96 DPI) o di più se il carattere del titolo è grande.</summary>
        Public ReadOnly Property HeaderHeight As Integer
            Get
                Return HeaderHeightAt(Dpi)
            End Get
        End Property

        Public Function HeaderHeightAt(dpiValue As Integer) As Integer
            Return Math.Max(ScaleAt(28, dpiValue), CInt(Math.Ceiling(TitleFont.Size * dpiValue / 72.0 * 1.35)) + ScaleAt(10, dpiValue))
        End Function

        ''' <summary>Carattere del titolo alla dimensione in pixel per il DPI indicato (da liberare dopo l'uso).</summary>
        Public Function CreateTitleFont(dpiValue As Integer) As Font
            Return CreateFont(TitleFont, dpiValue)
        End Function

        ''' <summary>Carattere dei nomi delle icone alla dimensione in pixel per il DPI indicato (da liberare dopo l'uso).</summary>
        Public Function CreateLabelFont(dpiValue As Integer) As Font
            Return CreateFont(LabelFont, dpiValue)
        End Function

        ''' <summary>Crea il carattere; se il tipo non è installato su questo PC usa Segoe UI.</summary>
        Public Shared Function CreateFont(spec As FontSpec, dpiValue As Integer) As Font
            Dim px = CSng(spec.Size * dpiValue / 72.0)
            Dim style = CType(spec.Style And &HF, FontStyle)
            Try
                Using family As New FontFamily(spec.Family)
                    If family.IsStyleAvailable(style) Then Return New Font(family, px, style, GraphicsUnit.Pixel)
                    Return New Font(family, px, FontStyle.Regular, GraphicsUnit.Pixel)
                End Using
            Catch ex As ArgumentException
                Return New Font(FontSpec.DefaultFamily, px, style, GraphicsUnit.Pixel)
            End Try
        End Function

        ''' <summary>Dimensione ammessa per il titolo (7–20 punti; 0 o mancante = 9,5).</summary>
        Public Shared Function ClampTitleFontSize(size As Double) As Double
            If size <= 0 OrElse Double.IsNaN(size) Then Return FontSpec.DefaultTitleSize
            Return Math.Round(Math.Clamp(size, 7.0, 20.0) * 2, MidpointRounding.AwayFromZero) / 2
        End Function

        Public ReadOnly Property MinimumSize As Size
            Get
                Return New Size(Scale(150), HeaderHeight + Scale(70))
            End Get
        End Property

        ''' <summary>Imposta la posizione assoluta (dentro lo schermo, allineata alla griglia, larghezza adattata) e aggiorna monitor e posizione relativa.</summary>
        Public Sub CommitBounds(abs As Rectangle)
            Bounds = Constrain(abs, keepRight:=False, keepBottom:=False, target:=Nothing)
            Dim rel = MonitorHelper.ToRelative(abs)
            Monitor = rel.Monitor
            RelativeBounds = rel.Relative
        End Sub

        ''' <summary>
        ''' Ricalcola la posizione assoluta da quella relativa al monitor (all'avvio, nei ripristini, dopo un cambio
        ''' di monitor, della griglia o delle opzioni del contenitore): dentro l'area di lavoro e allineata alla griglia.
        ''' </summary>
        Public Sub ReanchorToMonitor()
            Dim rel = RelativeBounds
            If rel.Width <= 0 OrElse rel.Height <= 0 Then rel = New Rectangle(rel.X, rel.Y, 320, 220)
            Bounds = Constrain(MonitorHelper.ToAbsolute(Monitor, rel), keepRight:=False, keepBottom:=False, target:=Nothing)
            Dim r = MonitorHelper.ToRelative(Bounds)
            Monitor = r.Monitor
            RelativeBounds = r.Relative
        End Sub

        ''' <summary>Riapplica i vincoli alla posizione attuale (dopo un cambio di opzioni, testo o icone).</summary>
        Public Sub Reconstrain()
            CommitBounds(Bounds)
        End Sub

        ' ---- Impostazioni comuni a tutti i contenitori (le imposta il gestore) ----

        ''' <summary>Passo della griglia in pixel a 96 DPI (0 = disattivata).</summary>
        Public Shared Property GridSize As Integer

        ''' <summary>Anche larghezza e altezza a multipli della griglia.</summary>
        Public Shared Property GridSnapSize As Boolean

        ''' <summary>Dimensione delle icone del desktop a 96 DPI (serve per la larghezza adattata).</summary>
        Public Shared Property DesktopIconSize As Integer = 48

        ''' <summary>Dimensione del testo predefinita e limiti, in punti.</summary>
        Public Const DefaultFontSize As Double = 9.0
        Public Const MinFontSize As Double = 7.0
        Public Const MaxFontSize As Double = 16.0

        Public Shared Function ClampFontSize(size As Double) As Double
            Return If(size <= 0, DefaultFontSize, Math.Clamp(size, MinFontSize, MaxFontSize))
        End Function

        ' ---- Misure delle celle (le stesse usate dalla finestra per disegnare) ----

        ''' <summary>Larghezza di una cella (icona e nome) al DPI indicato.</summary>
        Public Shared Function CellWidthAt(dpiValue As Integer) As Integer
            Dim iconPx As Integer = CInt(Math.Round(DesktopIconSize * dpiValue / 96.0))
            Return Math.Max(ScaleAt(78, dpiValue), iconPx + ScaleAt(30, dpiValue))
        End Function

        ''' <summary>Spazio orizzontale fuori dalle colonne: margini e barra di scorrimento (come FenceWindow.ContentRect).</summary>
        Public Shared Function HorizontalChromeAt(dpiValue As Integer) As Integer
            Return 2 * ScaleAt(6, dpiValue) + ScaleAt(6, dpiValue) + ScaleAt(2, dpiValue)
        End Function

        ''' <summary>Altezza di una cella (margine, icona, due righe di nome) al DPI indicato.</summary>
        Public Function CellHeightAt(dpiValue As Integer) As Integer
            Dim iconPx As Integer = CInt(Math.Round(DesktopIconSize * dpiValue / 96.0))
            Return iconPx + ScaleAt(12, dpiValue) + 2 * LineHeightAt(dpiValue)
        End Function

        ''' <summary>Margine sopra l'area delle icone (sotto la barra del titolo) e sotto l'ultima riga, a 96 DPI.</summary>
        Public Const ContentTopGap As Integer = 4
        Public Const ContentBottomGap As Integer = 2

        ''' <summary>Vista Dettagli: altezza di una riga (icona piccola e testo) e della riga delle intestazioni delle colonne.</summary>
        Public Function DetailsRowHeightAt(dpiValue As Integer) As Integer
            Return Math.Max(ScaleAt(16, dpiValue), LineHeightAt(dpiValue)) + ScaleAt(4, dpiValue)
        End Function

        Public Function DetailsHeaderHeightAt(dpiValue As Integer) As Integer
            Return LineHeightAt(dpiValue) + ScaleAt(6, dpiValue)
        End Function

        ''' <summary>Altezza con un numero di righe sufficiente per tutti gli elementi, fra la minima e quella dell'area.</summary>
        Private Function FittedHeight(width As Integer, dpiValue As Integer, minH As Integer, maxH As Integer) As Integer
            Dim chrome As Integer = HeaderHeightAt(dpiValue) + ScaleAt(ContentTopGap, dpiValue) + ScaleAt(ContentBottomGap, dpiValue)
            Dim h As Integer
            If IsDetailsView Then
                h = chrome + DetailsHeaderHeightAt(dpiValue) + Math.Max(1, Items.Count) * DetailsRowHeightAt(dpiValue)
            Else
                Dim cellW As Integer = Math.Max(1, CellWidthAt(dpiValue))
                Dim cols As Integer = Math.Max(1, (width - HorizontalChromeAt(dpiValue)) \ cellW)
                Dim rows As Integer = Math.Max(1, (Items.Count + cols - 1) \ cols)
                h = chrome + rows * CellHeightAt(dpiValue)
            End If
            Return Math.Min(Math.Max(h, minH), maxH)
        End Function

        ''' <summary>Con l'altezza adattata, l'altezza attuale non corrisponde più al contenuto (elementi o misure cambiati).</summary>
        Public Function NeedsRefit() As Boolean
            If Not FitHeight OrElse Bounds.Width <= 0 OrElse Bounds.Height <= 0 Then Return False
            Return Constrain(Bounds, keepRight:=False, keepBottom:=False, target:=Nothing).Height <> Bounds.Height
        End Function

        ''' <summary>Altezza di una riga di testo dei nomi, al DPI indicato.</summary>
        Public Function LineHeightAt(dpiValue As Integer) As Integer
            Return CInt(Math.Ceiling(LabelFontSize * dpiValue / 72.0 * 1.35))
        End Function

        ' ---- Vincoli su posizione e dimensione ----

        ''' <summary>
        ''' Applica tutti i vincoli a un rettangolo (coordinate schermo):
        ''' - dentro l'area di lavoro del monitor (senza la barra delle applicazioni);
        ''' - angolo in alto a sinistra su un punto della griglia (i punti partono dall'angolo del monitor), se attiva;
        ''' - larghezza a un numero intero di colonne di icone, se il contenitore ha la larghezza adattata,
        '''   altrimenti a multipli della griglia, se richiesto;
        ''' - altezza uguale alle righe di icone, se il contenitore ha l'altezza adattata, altrimenti a multipli della
        '''   griglia, se richiesto;
        ''' - mai sotto la dimensione minima.
        ''' </summary>
        ''' <param name="keepRight">Il bordo destro resta fermo (ridimensionamento dal bordo sinistro).</param>
        ''' <param name="keepBottom">Il bordo inferiore resta fermo (ridimensionamento dal bordo superiore).</param>
        ''' <param name="target">Monitor in cui tenere il contenitore (null = quello che ne contiene il centro).</param>
        Public Function Constrain(abs As Rectangle, keepRight As Boolean, keepBottom As Boolean, target As Screen) As Rectangle
            If abs.Width <= 0 OrElse abs.Height <= 0 Then Return abs
            Dim scr = If(target, MonitorHelper.ScreenAt(New Point(abs.Left + abs.Width \ 2, abs.Top + abs.Height \ 2)))
            Dim area = scr.WorkingArea
            Dim monitorDpi As Integer = DpiAt(area.Left + area.Width \ 2, area.Top + area.Height \ 2)
            Dim g As Integer = If(GridSize > 0, Math.Max(1, CInt(Math.Round(GridSize * monitorDpi / 96.0))), 0)
            Dim minW As Integer = ScaleAt(150, monitorDpi), minH As Integer = ScaleAt(28, monitorDpi) + ScaleAt(70, monitorDpi)
            Dim origin = scr.Bounds.Location

            ' nella vista Dettagli le colonne di icone non ci sono: la larghezza adattata non si applica
            Dim fitW As Boolean = FitWidth AndAlso Not IsDetailsView
            Dim width As Integer = abs.Width
            If fitW Then width = FittedWidth(width, monitorDpi, minW, area.Width)
            Dim xs = ConstrainAxis(abs.X, width, abs.Right, keepRight, fitW, origin.X, area.Left, area.Right, g, minW)
            Dim height As Integer = abs.Height
            If FitHeight Then height = FittedHeight(xs.Len, monitorDpi, minH, area.Height)
            Dim ys = ConstrainAxis(abs.Y, height, abs.Bottom, keepBottom, FitHeight, origin.Y, area.Top, area.Bottom, g, minH)
            Return New Rectangle(xs.Pos, ys.Pos, xs.Len, ys.Len)
        End Function

        ''' <summary>Larghezza con un numero intero di colonne (il più vicino), almeno la minima e al massimo l'area disponibile.</summary>
        Private Shared Function FittedWidth(width As Integer, dpiValue As Integer, minW As Integer, maxW As Integer) As Integer
            Dim cellW As Integer = Math.Max(1, CellWidthAt(dpiValue))
            Dim chrome As Integer = HorizontalChromeAt(dpiValue)
            Dim cols As Integer = CInt(Math.Round((width - chrome) / CDbl(cellW)))
            cols = Math.Max(cols, CInt(Math.Ceiling((minW - chrome) / CDbl(cellW))))
            cols = Math.Min(cols, (maxW - chrome) \ cellW)
            Return chrome + Math.Max(1, cols) * cellW
        End Function

        ''' <summary>
        ''' Vincoli in una direzione: lunghezza (minima, multipla della griglia se richiesto, non oltre l'area)
        ''' e posizione (sul punto della griglia più vicino, dentro l'area).
        ''' </summary>
        ''' <param name="fixedLen">Lunghezza già decisa (larghezza adattata): non va arrotondata alla griglia.</param>
        Private Shared Function ConstrainAxis(pos As Integer, len As Integer, farEdge As Integer, keepFar As Boolean, fixedLen As Boolean,
                                              origin As Integer, areaStart As Integer, areaEnd As Integer, g As Integer, minLen As Integer) As (Pos As Integer, Len As Integer)
            Dim gridLen As Boolean = g > 0 AndAlso GridSnapSize AndAlso Not fixedLen
            If Not fixedLen Then
                len = If(gridLen, Math.Max(CeilTo(minLen, g), RoundTo(len, g)), Math.Max(len, minLen))
                If len > areaEnd - areaStart Then len = If(gridLen, Math.Max(g, FloorTo(areaEnd - areaStart, g)), areaEnd - areaStart)
            End If
            Dim start As Integer = If(keepFar, farEdge - len, pos)
            Dim first As Integer = If(g > 0, origin + CeilTo(areaStart - origin, g), areaStart)
            Dim last As Integer = If(g > 0, origin + FloorTo(areaEnd - len - origin, g), areaEnd - len)
            Dim p As Integer = If(g > 0, origin + RoundTo(start - origin, g), start)
            p = If(last < first, Math.Max(areaStart, areaEnd - len), Math.Clamp(p, first, last))
            If keepFar AndAlso Not fixedLen AndAlso Not gridLen Then
                ' ridimensionamento dal bordo vicino: il bordo lontano resta dov'è, la lunghezza si adatta
                Dim far As Integer = Math.Min(farEdge, areaEnd)
                If far - p < minLen Then p = Math.Max(areaStart, If(g > 0, origin + FloorTo(far - minLen - origin, g), far - minLen))
                len = Math.Max(minLen, far - p)
            End If
            Return (p, len)
        End Function

        Private Shared Function RoundTo(v As Integer, g As Integer) As Integer
            Return CInt(Math.Round(v / CDbl(g))) * g
        End Function

        Private Shared Function FloorTo(v As Integer, g As Integer) As Integer
            Return CInt(Math.Floor(v / CDbl(g))) * g
        End Function

        Private Shared Function CeilTo(v As Integer, g As Integer) As Integer
            Return CInt(Math.Ceiling(v / CDbl(g))) * g
        End Function

        Private Shared Function ScaleAt(v As Integer, dpiValue As Integer) As Integer
            Return CInt(Math.Round(v * dpiValue / 96.0))
        End Function

        Public Function ToData() As FenceData
            Return New FenceData With {
                .Id = Id,
                .Kind = Kind,
                .FolderPath = FolderPath,
                .FolderSort = FolderSort,
                .FolderFilter = FolderFilter,
                .FolderMaxItems = FolderMaxItems,
                .FolderView = FolderView,
                .Title = Title,
                .Monitor = Monitor,
                .Bounds = New RectData With {.X = RelativeBounds.X, .Y = RelativeBounds.Y, .Width = RelativeBounds.Width, .Height = RelativeBounds.Height},
                .ColorArgb = Color.ToArgb(),
                .Opacity = Opacity,
                .TitleColorArgb = TitleColor.ToArgb(),
                .LabelColorArgb = LabelColor.ToArgb(),
                .AlwaysVisible = AlwaysVisible,
                .Frozen = Frozen,
                .ReceivesNewFiles = ReceivesNewFiles,
                .FitWidth = FitWidth,
                .FitHeight = FitHeight,
                .LabelFontSize = LabelFontSize,
                .TitleFontFamily = TitleFont.Family,
                .TitleFontSize = TitleFont.Size,
                .TitleFontStyle = TitleFont.Style,
                .LabelFontFamily = LabelFont.Family,
                .LabelFontStyle = LabelFont.Style,
                .LockPosition = LockPosition,
                .LockSize = LockSize,
                .LockPositionBeforeFreeze = LockPositionBeforeFreeze,
                .LockSizeBeforeFreeze = LockSizeBeforeFreeze,
                .Items = If(Kind = FenceKind.Folder, New List(Of String)(), New List(Of String)(Items))
            }
        End Function

        Public Sub Dispose() Implements IDisposable.Dispose
            Window?.Dispose()
            Window = Nothing
        End Sub

    End Class

End Namespace
