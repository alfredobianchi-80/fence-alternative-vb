Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Drawing.Text
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports FenceAlternative.Desktop
Imports FenceAlternative.Localization
Imports FenceAlternative.Native
Imports FenceAlternative.Shell
Imports FenceAlternative.Util
Imports FenceAlternative.Native.Win32
Imports ComDataObject = System.Runtime.InteropServices.ComTypes.IDataObject

Namespace Fences

    ''' <summary>
    ''' Finestra di un contenitore. È figlia della vista del desktop (così resta sul desktop anche con Win+D)
    ''' e disegna da sé sfondo semitrasparente, titolo, icone, nomi e barra di scorrimento.
    ''' Gestisce selezione, apertura, menu di Windows, tastiera, scorrimento e trascinamento.
    ''' </summary>
    Friend NotInheritable Class FenceWindow
        Inherits NativeWindow
        Implements IDisposable

        Private Const ExtraRemove As Integer = 1
        Private Const ExtraRename As Integer = 2
        Private Const ExtraIconFile As Integer = 3
        Private Const ExtraIconImage As Integer = 4
        Private Const ExtraIconReset As Integer = 5
        Private Const ExtraNameReset As Integer = 6
        Private Const ExtraEditProgram As Integer = 7
        Private Const ExtraUpdateFromCatalog As Integer = 8
        Private Const ExtraAddToCatalog As Integer = 9

        ''' <summary>Comandi di Windows tolti dal menu quando il contenuto è congelato.</summary>
        Private Shared ReadOnly FrozenBlockedVerbs As String() = {"delete", "rename", "cut"}

        ''' <summary>
        ''' Comandi di Windows tolti dal menu: con il contenuto congelato e sempre nei contenitori di collegamenti,
        ''' dove i file stanno altrove e non devono essere eliminati, rinominati o tagliati da qui.
        ''' </summary>
        Private ReadOnly Property BlockedVerbs As String()
            Get
                If _fence.IsFolder Then Return FolderBlockedVerbs
                Return If(_fence.Frozen OrElse Not _fence.IsDesktop, FrozenBlockedVerbs, Nothing)
            End Get
        End Property

        ''' <summary>
        ''' Contenitori Cartella (sola visualizzazione): anche i comandi che creerebbero file nella cartella
        ''' (incolla, crea collegamento).
        ''' </summary>
        Private Shared ReadOnly FolderBlockedVerbs As String() = {"delete", "rename", "cut", "paste", "pastelink", "link"}

        Private ReadOnly _fence As Fence
        Private ReadOnly _host As IFenceHost
        Private ReadOnly _dropTarget As DropTarget
        Private _parent As IntPtr
        Private _dropRegistered As Boolean

        ' stato dell'interazione
        Private ReadOnly _selected As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Private _anchor As Integer = -1
        Private _hover As Integer = -1
        Private _scroll As Integer
        Private _focused As Boolean
        Private _trackingLeave As Boolean
        Private _inMoveSize As Boolean

        Private _downPoint As Point
        Private _downIndex As Integer = -1
        Private _pendingDrag As Boolean
        Private _rubber As Boolean
        Private _rubberRect As Rectangle
        Private _rubberBase As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Private _thumbDrag As Boolean
        Private _thumbGrabOffset As Integer

        Private _dropHover As Boolean
        Private _dropIndex As Integer = -1

        Public Sub New(fence As Fence, host As IFenceHost)
            _fence = fence
            _host = host
            _dropTarget = New DropTarget(Me)
        End Sub

        Public ReadOnly Property IsAlive As Boolean
            Get
                Return Handle <> IntPtr.Zero AndAlso IsWindow(Handle)
            End Get
        End Property

        ' =====================================================================
        ' Creazione e posizione
        ' =====================================================================

        Public Function Create(parent As IntPtr) As Boolean
            _parent = parent
            Dim b = _fence.Bounds
            Dim c = ToParentClient(b.Location)
            Dim cp As New CreateParams With {
                .Caption = "FenceAlternativeVB",
                .Parent = parent,
                .X = c.X,
                .Y = c.Y,
                .Width = Math.Max(1, b.Width),
                .Height = Math.Max(1, b.Height),
                .Style = WS_CHILD Or WS_VISIBLE Or WS_CLIPSIBLINGS,
                .ExStyle = WS_EX_LAYERED,
                .ClassStyle = &H8
            } ' ClassStyle = CS_DBLCLKS
            Try
                CreateHandle(cp)
            Catch ex As Win32Exception
                Log.Error("Creazione della finestra del contenitore non riuscita", ex)
                Return False
            End Try
            SetWindowPos(Handle, HWND_TOP, 0, 0, 0, 0, SWP_NOMOVE Or SWP_NOSIZE Or SWP_NOACTIVATE)
            Dim hr As Integer = ShellNative.RegisterDragDrop(Handle, _dropTarget)
            _dropRegistered = hr = 0
            If Not _dropRegistered Then Log.Info($"RegisterDragDrop non riuscita: 0x{hr:X}")
            Render()
            Return True
        End Function

        Private Function ToParentClient(screen As Point) As Point
            Dim p As New WinPoint(screen.X, screen.Y)
            If _parent <> IntPtr.Zero Then ScreenToClient(_parent, p)
            Return New Point(p.X, p.Y)
        End Function

        Public Sub SyncBounds()
            If Not IsAlive Then Return
            Dim b = _fence.Bounds
            Dim c = ToParentClient(b.Location)
            SetWindowPos(Handle, IntPtr.Zero, c.X, c.Y, b.Width, b.Height, SWP_NOZORDER Or SWP_NOACTIVATE)
            ClampScroll()
            Render()
        End Sub

        ''' <summary>
        ''' Riporta la finestra sopra le icone del desktop: è sorella della vista delle icone
        ''' (stesso padre), quindi deve restare prima nell'ordine.
        ''' </summary>
        Public Sub EnsureOnTop()
            If IsAlive Then SetWindowPos(Handle, HWND_TOP, 0, 0, 0, 0, SWP_NOMOVE Or SWP_NOSIZE Or SWP_NOACTIVATE)
        End Sub

        Public Sub SetVisible(visible As Boolean)
            If IsAlive Then ShowWindow(Handle, If(visible, SW_SHOWNA, SW_HIDE))
        End Sub

        ''' <summary>Zona della lente, a destra nella barra del titolo dei contenitori Cartella (coordinate della finestra).</summary>
        Private Function LensRect() As Rectangle
            Dim w As Integer = ScreenBounds().Width
            Return New Rectangle(w - S(30), 0, S(24), _fence.HeaderHeight)
        End Function

        Private Function ScreenBounds() As Rectangle
            Dim r As RECT
            GetWindowRect(Handle, r)
            Return Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom)
        End Function

        ''' <summary>Elementi rimossi dal contenitore: toglie le selezioni non più valide e ridisegna.</summary>
        Public Sub ItemsChanged()
            _selected.RemoveWhere(Function(id) Not _fence.Items.Contains(id, StringComparer.OrdinalIgnoreCase))
            If _hover >= _fence.Items.Count Then _hover = -1
            ClampScroll()
            Render()
        End Sub

        ' =====================================================================
        ' Geometria
        ' =====================================================================

        Private Function S(v As Integer) As Integer
            Return _fence.Scale(v)
        End Function

        Private ReadOnly Property ClientSize As Size
            Get
                Return _fence.Bounds.Size
            End Get
        End Property

        Private ReadOnly Property IconPx As Integer
            Get
                Return CInt(Math.Round(_host.DesktopIconSize * _fence.Dpi / 96.0))
            End Get
        End Property

        Private ReadOnly Property Cell As Size
            Get
                ' vista Dettagli: una riga per elemento, larga quanto l'area
                If _fence.IsDetailsView Then Return New Size(Math.Max(1, ContentRect.Width), _fence.DetailsRowHeightAt(_fence.Dpi))
                ' larghezza calcolata come in Fence (serve alla larghezza adattata), altezza secondo il testo del contenitore
                Return New Size(Fence.CellWidthAt(_fence.Dpi), _fence.CellHeightAt(_fence.Dpi))
            End Get
        End Property

        Private ReadOnly Property LineHeight As Integer
            Get
                Return _fence.LineHeightAt(_fence.Dpi)
            End Get
        End Property

        Private ReadOnly Property Pad As Integer
            Get
                Return S(6)
            End Get
        End Property

        Private ReadOnly Property ScrollbarWidth As Integer
            Get
                Return S(6)
            End Get
        End Property

        Private ReadOnly Property ContentRect As Rectangle
            Get
                Dim sz = ClientSize
                Dim top As Integer = _fence.HeaderHeight + S(Fence.ContentTopGap)
                If _fence.IsDetailsView Then top += _fence.DetailsHeaderHeightAt(_fence.Dpi) ' intestazioni delle colonne
                ' sotto l'ultima riga solo un margine minimo
                Return New Rectangle(Pad, top, Math.Max(1, sz.Width - 2 * Pad - ScrollbarWidth - S(2)), Math.Max(1, sz.Height - top - S(Fence.ContentBottomGap)))
            End Get
        End Property

        ' ---- Vista Dettagli ----

        ''' <summary>Colonne della vista Dettagli: 0 = nome, 1 = data di modifica, 2 = tipo, 3 = dimensione.</summary>
        Private Structure DetailsColumn
            Public Kind As Integer
            Public X As Integer
            Public Width As Integer
        End Structure

        ''' <summary>Riga delle intestazioni delle colonne (sopra l'area degli elementi).</summary>
        Private Function DetailsHeaderRect() As Rectangle
            Dim c = ContentRect
            Dim h As Integer = _fence.DetailsHeaderHeightAt(_fence.Dpi)
            Return New Rectangle(c.X, c.Y - h, c.Width, h)
        End Function

        ''' <summary>
        ''' Colonne visibili, da sinistra: nome, data di modifica, tipo, dimensione. Se il contenitore è stretto
        ''' spariscono prima il tipo, poi la dimensione, poi la data: il nome resta sempre.
        ''' </summary>
        Private Function DetailsColumns() As List(Of DetailsColumn)
            Dim c = ContentRect
            Dim iconArea As Integer = S(22)
            ' larghezze misurate con il carattere del contenitore (non fisse: con caratteri grandi il testo non si tronca)
            Dim w = DetailsWidths()
            Dim minName As Integer = w.NameMin, dateW As Integer = w.DateW, typeW As Integer = w.TypeW, sizeW As Integer = w.SizeW
            Dim avail As Integer = c.Width - iconArea
            Dim showDate As Boolean = avail >= minName + dateW
            Dim showSize As Boolean = avail >= minName + dateW + sizeW
            Dim showType As Boolean = avail >= minName + dateW + sizeW + typeW
            Dim cols As New List(Of DetailsColumn)()
            Dim right As Integer = c.Right
            Dim tail As New List(Of DetailsColumn)()
            If showSize Then
                right -= sizeW
                tail.Insert(0, New DetailsColumn With {.Kind = 3, .X = right, .Width = sizeW})
            End If
            If showType Then
                right -= typeW
                tail.Insert(0, New DetailsColumn With {.Kind = 2, .X = right, .Width = typeW})
            End If
            If showDate Then
                right -= dateW
                tail.Insert(0, New DetailsColumn With {.Kind = 1, .X = right, .Width = dateW})
            End If
            cols.Add(New DetailsColumn With {.Kind = 0, .X = c.X, .Width = right - c.X})
            cols.AddRange(tail)
            Return cols
        End Function

        ' larghezze delle colonne della vista Dettagli, ricalcolate solo quando cambiano carattere, DPI o lingua
        Private _detailsWidthsKey As String
        Private _detailsWidths As (NameMin As Integer, DateW As Integer, TypeW As Integer, SizeW As Integer)

        ''' <summary>
        ''' Larghezze delle colonne misurate con il carattere dei nomi: la data di prova nel formato breve del PC (senza
        ''' secondi), la dimensione più lunga ("999,9 MB"), un tipo di esempio e le intestazioni (con la freccia
        ''' dell'ordinamento), più il margine usato nel disegno; il nome ha spazio per circa 12 caratteri.
        ''' </summary>
        Private Function DetailsWidths() As (NameMin As Integer, DateW As Integer, TypeW As Integer, SizeW As Integer)
            Dim spec = _fence.LabelFont
            Dim key = $"{spec.Family}|{spec.Size}|{spec.Style}|{_fence.Dpi}|{Globalization.CultureInfo.CurrentCulture.Name}|{L.T("details.modified")}"
            If key = _detailsWidthsKey Then Return _detailsWidths
            Using font As Font = _fence.CreateLabelFont(_fence.Dpi)
                Using bmp As New Bitmap(1, 1)
                    Using g = Graphics.FromImage(bmp)
                        Dim measure = Function(text As String) CInt(Math.Ceiling(g.MeasureString(text, font).Width))
                        Dim pad As Integer = S(10) ' S(4) a sinistra e a destra nel disegno, più un piccolo margine
                        Dim sampleDate = New DateTime(2026, 12, 28, 23, 59, 0).ToString("g")
                        Dim dateW = Math.Max(measure(sampleDate), measure(L.T("details.modified") & " ▼")) + pad
                        Dim sizeW = Math.Max(measure(FormatSize(CLng(999.9 * 1024 * 1024))), measure(L.T("details.size"))) + pad
                        Dim typeW = Math.Max(measure(ShellItems.TypeName(".txt", False)), measure(L.T("details.type") & " ▲")) + pad
                        Dim nameMin = measure("Abcdefghijkl") + S(8)
                        _detailsWidths = (nameMin, dateW, typeW, sizeW)
                    End Using
                End Using
            End Using
            _detailsWidthsKey = key
            Return _detailsWidths
        End Function

        ''' <summary>Dimensione come in Esplora file (KB arrotondati per eccesso, poi MB e GB con un decimale).</summary>
        Private Shared Function FormatSize(bytes As Long) As String
            If bytes < 1024L * 1024L Then Return $"{Math.Ceiling(bytes / 1024.0):N0} KB"
            If bytes < 1024L * 1024L * 1024L Then Return $"{bytes / (1024.0 * 1024.0):N1} MB"
            Return $"{bytes / (1024.0 * 1024.0 * 1024.0):N1} GB"
        End Function

        Private Function Grid() As (Cols As Integer, OffsetX As Integer)
            Dim c = ContentRect
            Dim cellSize = Cell
            Dim cols As Integer = Math.Max(1, c.Width \ cellSize.Width)
            ' icone sempre allineate a sinistra: lo spazio che avanza resta tutto a destra
            Return (cols, 0)
        End Function

        Private ReadOnly Property ContentHeight As Integer
            Get
                Dim cols = Grid().Cols
                Dim rows As Integer = (_fence.Items.Count + cols - 1) \ cols
                Return rows * Cell.Height
            End Get
        End Property

        Private ReadOnly Property MaxScroll As Integer
            Get
                Return Math.Max(0, ContentHeight - ContentRect.Height)
            End Get
        End Property

        Private Sub ClampScroll()
            _scroll = Math.Clamp(_scroll, 0, MaxScroll)
        End Sub

        ''' <summary>Rettangolo della cella i, in coordinate della finestra (già spostato dallo scorrimento).</summary>
        Private Function CellRect(i As Integer) As Rectangle
            Dim c = ContentRect
            Dim cellSize = Cell
            Dim gr = Grid()
            Return New Rectangle(c.X + gr.OffsetX + (i Mod gr.Cols) * cellSize.Width, c.Y + (i \ gr.Cols) * cellSize.Height - _scroll, cellSize.Width, cellSize.Height)
        End Function

        Private Function HitItem(p As Point) As Integer
            Dim c = ContentRect
            If Not c.Contains(p) Then Return -1
            Dim cellSize = Cell
            Dim gr = Grid()
            Dim col As Integer = (p.X - c.X - gr.OffsetX) \ cellSize.Width
            If p.X < c.X + gr.OffsetX OrElse col >= gr.Cols Then Return -1
            Dim row As Integer = (p.Y - c.Y + _scroll) \ cellSize.Height
            Dim i As Integer = row * gr.Cols + col
            If i < 0 OrElse i >= _fence.Items.Count Then Return -1
            ' solo la parte "piena" della cella (icona e nome), non i margini
            Dim r = CellRect(i)
            r.Inflate(-S(3), -S(2))
            Return If(r.Contains(p), i, -1)
        End Function

        ''' <summary>Posizione di inserimento per un rilascio nel punto (in coordinate della finestra).</summary>
        Public Function InsertIndexAt(p As Point) As Integer
            Dim c = ContentRect
            Dim cellSize = Cell
            Dim gr = Grid()
            Dim col As Integer = Math.Clamp((p.X - c.X - gr.OffsetX + cellSize.Width \ 2) \ cellSize.Width, 0, gr.Cols)
            Dim row As Integer = Math.Max(0, (p.Y - c.Y + _scroll) \ cellSize.Height)
            If col = gr.Cols Then
                col = 0
                row += 1
            End If
            Return Math.Clamp(row * gr.Cols + col, 0, _fence.Items.Count)
        End Function

        Private Function ScrollTrack() As Rectangle?
            If MaxScroll <= 0 Then Return Nothing
            Dim c = ContentRect
            Return New Rectangle(ClientSize.Width - Pad - ScrollbarWidth, c.Y, ScrollbarWidth, c.Height)
        End Function

        Private Function ScrollThumb() As Rectangle?
            Dim track = ScrollTrack()
            If Not track.HasValue Then Return Nothing
            Dim t = track.Value
            Dim total As Integer = ContentHeight
            Dim h As Integer = Math.Max(S(24), t.Height * t.Height \ Math.Max(1, total))
            Dim y As Integer = t.Y + CInt(Math.Truncate((t.Height - h) * CDbl(_scroll) / Math.Max(1, MaxScroll)))
            Return New Rectangle(t.X, y, t.Width, h)
        End Function

        ' =====================================================================
        ' Disegno (finestra a trasparenza per pixel)
        ' =====================================================================

        ' altezza adattata: ricalcolo chiesto al gestore e non ancora fatto
        Private _refitPending As Boolean

        ''' <summary>Il gestore ha riadattato l'altezza del contenitore.</summary>
        Public Sub RefitDone()
            _refitPending = False
        End Sub

        Public Sub Render()
            ' altezza adattata: se il contenuto è cambiato, il gestore ridimensiona il contenitore (subito dopo)
            If _fence.FitHeight AndAlso Not _refitPending AndAlso _fence.NeedsRefit() Then
                _refitPending = True
                _host.RequestRefit(_fence)
            End If
            If Not IsAlive Then Return
            Dim sz = ClientSize
            If sz.Width <= 0 OrElse sz.Height <= 0 Then Return
            Try
                Using bmp As New Bitmap(sz.Width, sz.Height, PixelFormat.Format32bppArgb)
                    Using g = Graphics.FromImage(bmp)
                        g.SmoothingMode = SmoothingMode.AntiAlias
                        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic
                        Paint(g, sz)
                    End Using
                    Present(bmp)
                End Using
            Catch ex As Exception
                Log.Error("Disegno del contenitore", ex)
            End Try
        End Sub

        Private Sub Present(bmp As Bitmap)
            Dim screenDc = GetDC(IntPtr.Zero)
            Dim memDc = CreateCompatibleDC(screenDc)
            Dim hBmp = bmp.GetHbitmap(Color.FromArgb(0))
            Dim old = SelectObject(memDc, hBmp)
            Try
                Dim sz As New WinSize(bmp.Width, bmp.Height)
                Dim src As New WinPoint(0, 0)
                Dim blend As New BLENDFUNCTION With {.BlendOp = AC_SRC_OVER, .SourceConstantAlpha = 255, .AlphaFormat = AC_SRC_ALPHA}
                If Not UpdateLayeredWindow(Handle, screenDc, IntPtr.Zero, sz, memDc, src, 0UI, blend, ULW_ALPHA) Then
                    Log.Info($"UpdateLayeredWindow non riuscita: {Marshal.GetLastWin32Error()}")
                End If
            Finally
                SelectObject(memDc, old)
                DeleteObject(hBmp)
                DeleteDC(memDc)
                ReleaseDC(IntPtr.Zero, screenDc)
            End Try
        End Sub

        Private Shared Function Rounded(r As RectangleF, radius As Single) As GraphicsPath
            Dim p As New GraphicsPath()
            Dim d As Single = radius * 2
            If d <= 0 Then
                p.AddRectangle(r)
                Return p
            End If
            p.AddArc(r.X, r.Y, d, d, 180, 90)
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90)
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
            p.CloseFigure()
            Return p
        End Function

        Private Sub Paint(g As Graphics, area As Size)
            Dim col = _fence.Color
            Dim radius As Single = S(6)
            Dim outer As New RectangleF(0.5F, 0.5F, area.Width - 1, area.Height - 1)

            ' sfondo: mai del tutto trasparente, altrimenti i clic passerebbero al desktop
            Dim bgAlpha As Integer = Math.Clamp(CInt(Math.Round(_fence.Opacity * 255)), 14, 255)
            Using path = Rounded(outer, radius)
                Using bg As New SolidBrush(Color.FromArgb(bgAlpha, col))
                    g.FillPath(bg, path)
                End Using
            End Using

            ' barra del titolo
            Dim header As New RectangleF(0.5F, 0.5F, area.Width - 1, _fence.HeaderHeight)
            Using hp As New GraphicsPath()
                Dim d As Single = radius * 2
                hp.AddArc(header.X, header.Y, d, d, 180, 90)
                hp.AddArc(header.Right - d, header.Y, d, d, 270, 90)
                hp.AddLine(header.Right, header.Bottom, header.X, header.Bottom)
                hp.CloseFigure()
                Using hb As New SolidBrush(Color.FromArgb(Math.Max(bgAlpha, 170), Darken(col, 0.25)))
                    g.FillPath(hb, hp)
                End Using
            End Using
            Using titleFont As Font = _fence.CreateTitleFont(_fence.Dpi)
                Using sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}
                    Using titleBrush As New SolidBrush(_fence.TitleColor)
                        ' margine simmetrico: il titolo resta centrato e non copre puntina, lucchetto e vassoio
                        Dim glyphs As Integer = If(_fence.AlwaysVisible, 1, 0) + If(_fence.Frozen, 1, 0) + If(_fence.ReceivesNewFiles, 1, 0) + If(_fence.IsDesktop, 0, 1) + If(_fence.IsFolder, 1, 0)
                        Dim inset As Single = If(glyphs = 0, S(8), S(10) + glyphs * S(15))
                        g.DrawString(_fence.Title & _host.TitleSuffix(_fence), titleFont, titleBrush, New RectangleF(inset, 0, Math.Max(1.0F, area.Width - 2 * inset), _fence.HeaderHeight), sf)
                    End Using
                End Using
            End Using

            ' puntina: il contenitore resta visibile con "Nascondi icone e contenitori"
            Dim glyphX As Single = S(13)
            If _fence.AlwaysVisible Then
                Dim cx As Single = glyphX, cy As Single = _fence.HeaderHeight / 2.0F - S(2), r As Single = S(4)
                Using pinBrush As New SolidBrush(_fence.TitleColor)
                    Using pinPen As New Pen(_fence.TitleColor, Math.Max(1.5F, S(2)))
                        g.FillEllipse(pinBrush, cx - r, cy - r, 2 * r, 2 * r)
                        g.DrawLine(pinPen, cx, cy + r, cx, cy + r + S(6))
                    End Using
                End Using
                glyphX += S(15)
            End If

            ' lucchetto: contenuto congelato
            If _fence.Frozen Then
                Dim w As Single = S(10), h As Single = S(7), cx As Single = glyphX, top As Single = _fence.HeaderHeight / 2.0F - S(1)
                Using lockBrush As New SolidBrush(_fence.TitleColor)
                    Using lockPen As New Pen(_fence.TitleColor, Math.Max(1.5F, S(2) * 0.8F))
                        g.FillRectangle(lockBrush, cx - w / 2, top, w, h)
                        Dim sw As Single = w * 0.6F
                        g.DrawArc(lockPen, cx - sw / 2, top - S(6), sw, CSng(S(8)), 180.0F, 180.0F)
                        g.DrawLine(lockPen, cx - sw / 2, top - S(2), cx - sw / 2, top)
                        g.DrawLine(lockPen, cx + sw / 2, top - S(2), cx + sw / 2, top)
                    End Using
                End Using
                glyphX += S(15)
            End If

            ' vassoio con freccia: riceve i nuovi file del desktop (semitrasparente se congelato: non ne riceve)
            If _fence.ReceivesNewFiles Then
                Dim trayColor = If(_fence.Frozen, Color.FromArgb(_fence.TitleColor.A * 45 \ 100, _fence.TitleColor), _fence.TitleColor)
                Using trayPen As New Pen(trayColor, Math.Max(1.5F, S(2) * 0.8F)) With {.LineJoin = LineJoin.Round, .StartCap = LineCap.Round, .EndCap = LineCap.Round}
                    Dim cx As Single = glyphX, mid As Single = _fence.HeaderHeight / 2.0F
                    Dim w As Single = S(12), trayTop As Single = mid + S(1), trayBottom As Single = mid + S(5)
                    ' vassoio: "U" aperta in alto
                    g.DrawLines(trayPen, New PointF() {
                        New PointF(cx - w / 2, trayTop), New PointF(cx - w / 2, trayBottom),
                        New PointF(cx + w / 2, trayBottom), New PointF(cx + w / 2, trayTop)
                    })
                    ' freccia che scende dentro il vassoio
                    Dim arrowTop As Single = mid - S(6), arrowTip As Single = mid + S(2), head As Single = S(3)
                    g.DrawLine(trayPen, cx, arrowTop, cx, arrowTip)
                    g.DrawLines(trayPen, New PointF() {New PointF(cx - head, arrowTip - head), New PointF(cx, arrowTip), New PointF(cx + head, arrowTip - head)})
                End Using
                glyphX += S(15)
            End If

            ' freccia dei collegamenti: contenitore di collegamenti (riferimenti a file e cartelle di qualsiasi posizione)
            If _fence.IsFolder Then
                ' cartella: piccola cartella stilizzata
                Using folderPen As New Pen(_fence.TitleColor, Math.Max(1.5F, S(2) * 0.8F)) With {.LineJoin = LineJoin.Round}
                    Dim cx As Single = glyphX, mid As Single = _fence.HeaderHeight / 2.0F, w As Single = S(12), h As Single = S(8)
                    Dim left As Single = cx - w / 2, top As Single = mid - h / 2 + S(1)
                    g.DrawLines(folderPen, New PointF() {
                        New PointF(left, top + h), New PointF(left, top - S(2)), New PointF(left + w * 0.4F, top - S(2)),
                        New PointF(left + w * 0.5F, top), New PointF(left + w, top), New PointF(left + w, top + h), New PointF(left, top + h)
                    })
                End Using
                glyphX += S(15)
            ElseIf Not _fence.IsDesktop Then
                Using linkPen As New Pen(_fence.TitleColor, Math.Max(1.5F, S(2) * 0.8F)) With {.LineJoin = LineJoin.Round, .StartCap = LineCap.Round, .EndCap = LineCap.Round}
                    Dim cx As Single = glyphX, mid As Single = _fence.HeaderHeight / 2.0F, h As Single = S(5)
                    ' riquadro con una freccia che esce in alto a destra, come la sovrapposizione dei collegamenti di Windows
                    g.DrawLines(linkPen, New PointF() {
                        New PointF(cx + S(1), mid - h), New PointF(cx - h, mid - h), New PointF(cx - h, mid + h), New PointF(cx + h, mid + h), New PointF(cx + h, mid)
                    })
                    g.DrawLine(linkPen, cx - S(1), mid + S(1), cx + h + S(1), mid - h - S(1))
                    g.DrawLines(linkPen, New PointF() {New PointF(cx + S(1), mid - h - S(1)), New PointF(cx + h + S(1), mid - h - S(1)), New PointF(cx + h + S(1), mid - S(1))})
                End Using
                glyphX += S(15)
            End If

            ' lente (contenitori Cartella): apre la ricerca; piena quando una ricerca è attiva
            If _fence.IsFolder Then
                Dim lens = LensRect()
                Dim cx As Single = lens.X + lens.Width / 2.0F - S(1), cy As Single = lens.Y + lens.Height / 2.0F - S(1), r As Single = S(5)
                Dim active As Boolean = Not String.IsNullOrWhiteSpace(_fence.SearchText)
                Using lensPen As New Pen(_fence.TitleColor, Math.Max(1.5F, S(2) * 0.8F)) With {.StartCap = LineCap.Round, .EndCap = LineCap.Round}
                    If active Then
                        Using fill As New SolidBrush(Color.FromArgb(_fence.TitleColor.A * 55 \ 100, _fence.TitleColor))
                            g.FillEllipse(fill, cx - r, cy - r, 2 * r, 2 * r)
                        End Using
                    End If
                    g.DrawEllipse(lensPen, cx - r, cy - r, 2 * r, 2 * r)
                    Dim d As Single = r * 0.7071F
                    g.DrawLine(lensPen, cx + d, cy + d, cx + d + S(4), cy + d + S(4))
                End Using
            End If

            ' bordo (più evidente mentre si trascina qualcosa sopra)
            Using path = Rounded(outer, radius)
                Using pen As New Pen(Color.FromArgb(If(_dropHover, 230, 70), 255, 255, 255), If(_dropHover, S(2), 1))
                    g.DrawPath(pen, path)
                End Using
            End Using

            ' icone
            Dim content = ContentRect
            Dim details = If(_fence.IsDetailsView, DetailsColumns(), Nothing)
            If details IsNot Nothing Then DrawDetailsHeader(g, details)
            Dim state = g.Save()
            g.SetClip(content)
            Using labelFont As Font = _fence.CreateLabelFont(_fence.Dpi)
                Using sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Near, .Trimming = StringTrimming.EllipsisWord}
                    Using textBrush As New SolidBrush(_fence.LabelColor)
                        Using shadowBrush As New SolidBrush(ShadowFor(_fence.LabelColor))
                            For i As Integer = 0 To _fence.Items.Count - 1
                                Dim cellRc = CellRect(i)
                                If cellRc.Bottom < content.Top OrElse cellRc.Top > content.Bottom Then Continue For
                                If details IsNot Nothing Then
                                    DrawDetailsRow(g, i, cellRc, details, labelFont, textBrush, shadowBrush)
                                    Continue For
                                End If
                                Dim id = _fence.Items(i)
                                Dim sel As Boolean = _selected.Contains(id)
                                If sel OrElse i = _hover Then
                                    Dim hl = cellRc
                                    hl.Inflate(-S(3), -S(2))
                                    Using hpath = Rounded(hl, S(4))
                                        Dim a As Integer = If(sel, If(_focused, 85, 55), 35)
                                        Using hb As New SolidBrush(Color.FromArgb(a, 255, 255, 255))
                                            g.FillPath(hb, hpath)
                                        End Using
                                        If sel Then
                                            Using hpen As New Pen(Color.FromArgb(110, 255, 255, 255))
                                                g.DrawPath(hpen, hpath)
                                            End Using
                                        End If
                                    End Using
                                End If
                                Dim itemIcon = _host.ItemIcon(_fence, id, IconPx)
                                Dim ix As Integer = cellRc.X + (cellRc.Width - IconPx) \ 2, iy As Integer = cellRc.Y + S(6)
                                Dim unavailable As Boolean = _host.IsItemUnavailable(_fence, id)
                                If itemIcon IsNot Nothing Then
                                    If unavailable Then
                                        ' elemento non raggiungibile (es. rete): icona sbiadita
                                        Using ia As New ImageAttributes()
                                            ia.SetColorMatrix(New ColorMatrix() With {.Matrix33 = 0.4F})
                                            g.DrawImage(itemIcon, New Rectangle(ix, iy, IconPx, IconPx), 0, 0, itemIcon.Width, itemIcon.Height, GraphicsUnit.Pixel, ia)
                                        End Using
                                    Else
                                        g.DrawImage(itemIcon, ix, iy, IconPx, IconPx)
                                    End If
                                End If

                                Dim label As New RectangleF(cellRc.X + S(3), iy + IconPx + S(4), cellRc.Width - S(6), 2 * LineHeight)
                                Dim name = _host.DisplayName(id)
                                Dim shadow = label
                                shadow.Offset(1, 1)
                                g.DrawString(name, labelFont, shadowBrush, shadow, sf)
                                If unavailable Then
                                    Using dimBrush As New SolidBrush(Color.FromArgb(_fence.LabelColor.A * 55 \ 100, _fence.LabelColor))
                                        g.DrawString(name, labelFont, dimBrush, label, sf)
                                    End Using
                                Else
                                    g.DrawString(name, labelFont, textBrush, label, sf)
                                End If
                            Next

                            If _fence.Items.Count = 0 Then
                                Using hint As New SolidBrush(Color.FromArgb(170, _fence.LabelColor))
                                    Using csf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                                        g.DrawString(_host.EmptyHint(_fence), labelFont, hint, content, csf)
                                    End Using
                                End Using
                            End If
                        End Using
                    End Using
                End Using
            End Using

            ' indicatore del punto di inserimento durante il trascinamento
            If _dropHover AndAlso _dropIndex >= 0 Then
                Dim r = CellRect(Math.Min(_dropIndex, Math.Max(0, _fence.Items.Count)))
                Using pen As New Pen(Color.FromArgb(220, 255, 255, 255), S(2))
                    g.DrawLine(pen, r.X + 1, r.Y + S(4), r.X + 1, r.Bottom - S(4))
                End Using
            End If

            ' rettangolo di selezione
            If _rubber AndAlso _rubberRect.Width > 0 AndAlso _rubberRect.Height > 0 Then
                Using rb As New SolidBrush(Color.FromArgb(60, 120, 170, 255))
                    Using rp As New Pen(Color.FromArgb(200, 150, 190, 255))
                        g.FillRectangle(rb, _rubberRect)
                        g.DrawRectangle(rp, _rubberRect)
                    End Using
                End Using
            End If
            g.Restore(state)

            ' barra di scorrimento
            Dim thumb = ScrollThumb()
            If thumb.HasValue Then
                Using tb As New SolidBrush(Color.FromArgb(40, 255, 255, 255))
                    Using tp = Rounded(ScrollTrack().Value, ScrollbarWidth / 2.0F)
                        g.FillPath(tb, tp)
                    End Using
                End Using
                Using thb As New SolidBrush(Color.FromArgb(If(_thumbDrag, 230, 160), 255, 255, 255))
                    Using thp = Rounded(thumb.Value, ScrollbarWidth / 2.0F)
                        g.FillPath(thb, thp)
                    End Using
                End Using
            End If
        End Sub

        ''' <summary>Vista Dettagli: intestazioni delle colonne, con il segno dell'ordinamento attivo.</summary>
        Private Sub DrawDetailsHeader(g As Graphics, cols As List(Of DetailsColumn))
            Dim hr = DetailsHeaderRect()
            Dim sort = _fence.FolderSort
            Using headerFont As Font = _fence.CreateLabelFont(_fence.Dpi)
                Using brush As New SolidBrush(Color.FromArgb(_fence.LabelColor.A * 80 \ 100, _fence.LabelColor))
                    Using sf As New StringFormat With {.LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}
                        For Each col In cols
                            Dim text As String
                            Dim arrow As String = ""
                            Select Case col.Kind
                                Case 0
                                    text = L.T("details.name")
                                    If sort = 0 Then arrow = " ▲"
                                    If sort = 4 Then arrow = " ▼"
                                Case 1
                                    text = L.T("details.modified")
                                    If sort = 5 Then arrow = " ▼"
                                    If sort = 6 Then arrow = " ▲"
                                Case 2
                                    text = L.T("details.type")
                                    If sort = 3 Then arrow = " ▲"
                                Case Else
                                    text = L.T("details.size")
                            End Select
                            sf.Alignment = If(col.Kind = 3, StringAlignment.Far, StringAlignment.Near)
                            Dim x As Integer = col.X + If(col.Kind = 0, S(22), S(4))
                            Dim rc As New RectangleF(x, hr.Y, Math.Max(1, col.X + col.Width - x - S(4)), hr.Height)
                            g.DrawString(text & arrow, headerFont, brush, rc, sf)
                        Next
                    End Using
                End Using
            End Using
            Using pen As New Pen(Color.FromArgb(70, _fence.LabelColor))
                g.DrawLine(pen, hr.X, hr.Bottom - 1, hr.Right, hr.Bottom - 1)
            End Using
        End Sub

        ''' <summary>Vista Dettagli: una riga (selezione, icona piccola, nome e colonne).</summary>
        Private Sub DrawDetailsRow(g As Graphics, i As Integer, cellRc As Rectangle, cols As List(Of DetailsColumn), font As Font, textBrush As Brush, shadowBrush As Brush)
            Dim id = _fence.Items(i)
            Dim sel As Boolean = _selected.Contains(id)
            If sel OrElse i = _hover Then
                Dim hl = cellRc
                hl.Inflate(-S(1), -S(1))
                Using hpath = Rounded(hl, S(3))
                    Using hb As New SolidBrush(Color.FromArgb(If(sel, If(_focused, 85, 55), 35), 255, 255, 255))
                        g.FillPath(hb, hpath)
                    End Using
                End Using
            End If
            Dim px As Integer = S(16)
            Dim icon = _host.ItemIcon(_fence, id, px)
            If icon IsNot Nothing Then g.DrawImage(icon, cellRc.X + S(3), cellRc.Y + (cellRc.Height - px) \ 2, px, px)
            Dim info = _host.FolderItemInfo(_fence, id)
            Using sf As New StringFormat With {.LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}
                For Each col In cols
                    Dim text As String
                    Select Case col.Kind
                        Case 0 : text = _host.DisplayName(id)
                        Case 1 : text = If(info Is Nothing, "", info.Modified.ToString("g"))
                        Case 2 : text = If(info Is Nothing, "", ShellItems.TypeName(info.Extension, info.IsDirectory))
                        Case Else : text = If(info Is Nothing OrElse info.IsDirectory, "", FormatSize(info.Size))
                    End Select
                    If text.Length = 0 Then Continue For
                    sf.Alignment = If(col.Kind = 3, StringAlignment.Far, StringAlignment.Near)
                    Dim x As Integer = col.X + If(col.Kind = 0, S(22), S(4))
                    Dim rc As New RectangleF(x, cellRc.Y, Math.Max(1, col.X + col.Width - x - S(4)), cellRc.Height)
                    Dim shadow = rc
                    shadow.Offset(1, 1)
                    g.DrawString(text, font, shadowBrush, shadow, sf)
                    g.DrawString(text, font, textBrush, rc, sf)
                Next
            End Using
        End Sub

        ''' <summary>Ombra che fa risaltare il testo: scura per i testi chiari, chiara per quelli scuri.</summary>
        Private Shared Function ShadowFor(text As Color) As Color
            Dim luminance As Double = 0.299 * text.R + 0.587 * text.G + 0.114 * text.B
            Return If(luminance >= 128, Color.FromArgb(190, 0, 0, 0), Color.FromArgb(150, 255, 255, 255))
        End Function

        Private Shared Function Darken(c As Color, amount As Double) As Color
            Return Color.FromArgb(CInt(Math.Truncate(c.R * (1 - amount))), CInt(Math.Truncate(c.G * (1 - amount))), CInt(Math.Truncate(c.B * (1 - amount))))
        End Function

        ' =====================================================================
        ' Messaggi
        ' =====================================================================

        ''' <summary>Parte bassa (bit 0-15) con segno, come (short) in C#.</summary>
        Private Shared Function SignedLoWord(v As Long) As Integer
            Dim x As Integer = CInt(v And &HFFFFL)
            Return If(x >= &H8000, x - &H10000, x)
        End Function

        Private Shared Function ClientPoint(lParam As IntPtr) As Point
            Dim v As Long = lParam.ToInt64()
            Return New Point(SignedLoWord(v), SignedLoWord(v >> 16))
        End Function

        Protected Overrides Sub WndProc(ByRef m As Message)
            If ShellContextMenu.HandleMenuMessage(m) Then Return

            Select Case m.Msg
                Case WM_NCHITTEST
                    m.Result = New IntPtr(NcHitTest(ClientPoint(m.LParam)))
                    Return

                Case WM_SETCURSOR
                    ' Il cursore lo sceglie il contenitore: la gestione predefinita chiederebbe prima alla vista
                    ' del desktop (la finestra madre), che nella parte interna non rimette la freccia normale.
                    Cursor.Current = CursorFor(SignedLoWord(m.LParam.ToInt64()))
                    m.Result = New IntPtr(1)
                    Return

                Case WM_NCRBUTTONUP
                    _host.ShowFenceMenu(_fence, Cursor.Position)
                    m.Result = IntPtr.Zero
                    Return

                Case WM_NCLBUTTONDBLCLK
                    _host.RenameFence(_fence) ' non passare a DefWindowProc: massimizzerebbe la finestra
                    m.Result = IntPtr.Zero
                    Return

                Case WM_ENTERSIZEMOVE
                    _inMoveSize = True
                    _host.MoveSizeStarted(_fence)

                Case WM_EXITSIZEMOVE
                    MyBase.WndProc(m)
                    If _inMoveSize Then
                        _inMoveSize = False
                        _host.MoveSizeEnded(_fence, ScreenBounds())
                    End If
                    Return

                Case WM_WINDOWPOSCHANGING
                    Dim wp = Marshal.PtrToStructure(Of WINDOWPOS)(m.LParam)
                    Dim min = _fence.MinimumSize
                    If (wp.flags And SWP_NOSIZE) = 0UI AndAlso (wp.cx < min.Width OrElse wp.cy < min.Height) Then
                        wp.cx = Math.Max(wp.cx, min.Width)
                        wp.cy = Math.Max(wp.cy, min.Height)
                        Marshal.StructureToPtr(wp, m.LParam, False)
                    End If
                    ' mentre l'utente sposta o ridimensiona: resta nello schermo, scatta sulla griglia, larghezza adattata
                    If _inMoveSize AndAlso ConstrainBounds(wp) Then
                        Marshal.StructureToPtr(wp, m.LParam, False)
                    End If

                Case WM_SIZE
                    MyBase.WndProc(m)
                    If _inMoveSize Then
                        ' durante il ridimensionamento il contenuto segue subito la nuova dimensione
                        Dim r = ScreenBounds()
                        _fence.CommitBounds(r)
                        ClampScroll()
                        Render()
                    End If
                    Return

                Case WM_GETDLGCODE
                    m.Result = New IntPtr(DLGC_WANTALLKEYS)
                    Return

                Case WM_SETFOCUS
                    _focused = True
                    Render()

                Case WM_KILLFOCUS
                    _focused = False
                    Render()

                Case WM_LBUTTONDOWN
                    OnLeftDown(ClientPoint(m.LParam))
                    Return

                Case WM_MOUSEMOVE
                    OnMouseMove(ClientPoint(m.LParam))
                    Return

                Case WM_LBUTTONUP
                    OnLeftUp(ClientPoint(m.LParam))
                    Return

                Case WM_CAPTURECHANGED
                    If _rubber OrElse _thumbDrag OrElse _pendingDrag Then
                        _rubber = False
                        _thumbDrag = False
                        _pendingDrag = False
                        Render()
                    End If

                Case WM_LBUTTONDBLCLK
                    Dim i As Integer = HitItem(ClientPoint(m.LParam))
                    If i >= 0 Then _host.OpenItems(_fence, SelectedOrdered())
                    Return

                Case WM_RBUTTONUP
                    OnRightUp(ClientPoint(m.LParam))
                    Return

                Case WM_MOUSEWHEEL
                    Dim delta As Integer = SignedLoWord(m.WParam.ToInt64() >> 16)
                    ScrollBy(-delta * Cell.Height \ 120)
                    m.Result = IntPtr.Zero
                    Return

                Case WM_MOUSELEAVE
                    _trackingLeave = False
                    If _hover <> -1 Then
                        _hover = -1
                        Render()
                    End If
                    Return

                Case WM_KEYDOWN
                    OnKeyDown(CInt(m.WParam.ToInt64()))
                    Return

                Case WM_CHAR
                    ' contenitori Cartella: un carattere scritto apre la ricerca con quel carattere
                    Dim ch As Integer = CInt(m.WParam.ToInt64() And &HFFFF)
                    If _fence.IsFolder AndAlso ch >= 32 AndAlso ch <> 127 AndAlso Not KeyDown(&H11) Then
                        _host.RequestSearch(_fence, Convert.ToChar(ch).ToString())
                        Return
                    End If

                Case WM_DESTROY
                    If _dropRegistered Then
                        ShellNative.RevokeDragDrop(m.HWnd)
                        _dropRegistered = False
                    End If
            End Select
            MyBase.WndProc(m)
        End Sub

        ''' <summary>
        ''' Applica i vincoli del contenitore (dentro lo schermo, griglia, larghezza adattata) alla nuova
        ''' posizione/dimensione proposta da Windows durante il trascinamento. Spostando, il contenitore resta nel
        ''' monitor sotto il mouse (così può passare da un monitor all'altro); ridimensionando, in quello in cui si trova.
        ''' Le coordinate di WINDOWPOS sono relative alla finestra padre: qui si passa allo schermo e ritorno.
        ''' Restituisce true se ha cambiato qualcosa.
        ''' </summary>
        Private Function ConstrainBounds(ByRef wp As WINDOWPOS) As Boolean
            Dim current = ScreenBounds()
            Dim parentOrigin = ToParentClient(Point.Empty) ' (0,0) dello schermo nelle coordinate del padre
            Dim moving As Boolean = (wp.flags And SWP_NOMOVE) = 0UI
            Dim sizing As Boolean = (wp.flags And SWP_NOSIZE) = 0UI
            Dim x As Integer = If(moving, wp.x - parentOrigin.X, current.X)
            Dim y As Integer = If(moving, wp.y - parentOrigin.Y, current.Y)
            Dim w As Integer = If(sizing, wp.cx, current.Width)
            Dim h As Integer = If(sizing, wp.cy, current.Height)
            Dim proposed As New Rectangle(x, y, w, h)
            ' ridimensionamento dal bordo sinistro/superiore: il bordo opposto resta fermo
            Dim keepRight As Boolean = sizing AndAlso proposed.Right = current.Right AndAlso proposed.X <> current.X
            Dim keepBottom As Boolean = sizing AndAlso proposed.Bottom = current.Bottom AndAlso proposed.Y <> current.Y
            Dim resizing As Boolean = sizing AndAlso (w <> current.Width OrElse h <> current.Height)
            Dim target = If(resizing, MonitorHelper.ScreenAt(New Point(current.Left + current.Width \ 2, current.Top + current.Height \ 2)),
                                      Screen.FromPoint(Cursor.Position))
            Dim aligned = _fence.Constrain(proposed, keepRight, keepBottom, target)
            If aligned = proposed Then Return False
            wp.x = aligned.X + parentOrigin.X
            wp.y = aligned.Y + parentOrigin.Y
            wp.cx = aligned.Width
            wp.cy = aligned.Height
            wp.flags = wp.flags And Not (SWP_NOMOVE Or SWP_NOSIZE)
            Return True
        End Function

        ''' <summary>Cursore per la zona indicata da WM_NCHITTEST: frecce sui bordi ridimensionabili, altrimenti la freccia normale.</summary>
        Private Shared Function CursorFor(hitTest As Integer) As Cursor
            Select Case hitTest
                Case HTLEFT, HTRIGHT : Return Cursors.SizeWE
                Case HTTOP, HTBOTTOM : Return Cursors.SizeNS
                Case HTTOPLEFT, HTBOTTOMRIGHT : Return Cursors.SizeNWSE
                Case HTTOPRIGHT, HTBOTTOMLEFT : Return Cursors.SizeNESW
                Case Else : Return Cursors.Default
            End Select
        End Function

        Private Function NcHitTest(screen As Point) As Integer
            Dim r = ScreenBounds()
            Dim x As Integer = screen.X - r.Left, y As Integer = screen.Y - r.Top
            ' blocco generale ("Blocca contenitori") oppure blocchi di questo contenitore
            Dim canResize As Boolean = Not _host.Locked AndAlso Not _fence.LockSize
            Dim canMove As Boolean = Not _host.Locked AndAlso Not _fence.LockPosition
            If canResize Then
                Dim grip As Integer = Math.Max(S(5), 4)
                Dim left As Boolean = x < grip, right As Boolean = x >= r.Width - grip, top As Boolean = y < grip, bottom As Boolean = y >= r.Height - grip
                If top AndAlso left Then Return HTTOPLEFT
                If top AndAlso right Then Return HTTOPRIGHT
                If bottom AndAlso left Then Return HTBOTTOMLEFT
                If bottom AndAlso right Then Return HTBOTTOMRIGHT
                If left Then Return HTLEFT
                If right Then Return HTRIGHT
                If top Then Return HTTOP
                If bottom Then Return HTBOTTOM
            End If
            ' la lente si clicca: non sposta il contenitore
            If _fence.IsFolder AndAlso LensRect().Contains(x, y) Then Return HTCLIENT
            If canMove AndAlso y < _fence.HeaderHeight Then Return HTCAPTION
            ' bloccato: nessuno spostamento; il clic destro sul titolo apre comunque il menu (WM_RBUTTONUP)
            Return HTCLIENT
        End Function

        ' =====================================================================
        ' Mouse
        ' =====================================================================

        Private Function SelectedOrdered() As List(Of String)
            Return _fence.Items.Where(Function(id) _selected.Contains(id)).ToList()
        End Function

        Private Sub OnLeftDown(p As Point)
            SetFocus(Handle)
            If _fence.IsFolder AndAlso LensRect().Contains(p) Then
                _host.RequestSearch(_fence, "")
                Return
            End If
            ' vista Dettagli: clic sull'intestazione di una colonna = ordina per quella colonna
            If _fence.IsDetailsView AndAlso DetailsHeaderRect().Contains(p) Then
                For Each col In DetailsColumns()
                    If p.X >= col.X AndAlso p.X < col.X + col.Width AndAlso col.Kind <= 2 Then _host.SortFolderByColumn(_fence, col.Kind)
                Next
                Return
            End If
            SetCapture(Handle)
            _downPoint = p

            If (_host.Locked OrElse _fence.LockPosition) AndAlso p.Y < _fence.HeaderHeight Then Return

            Dim thumb = ScrollThumb()
            Dim track = ScrollTrack()
            If thumb.HasValue AndAlso thumb.Value.Contains(p) Then
                _thumbDrag = True
                _thumbGrabOffset = p.Y - thumb.Value.Y
                Render()
                Return
            End If
            If track.HasValue AndAlso track.Value.Contains(p) Then
                ScrollBy(If(p.Y < thumb.Value.Y, -ContentRect.Height, ContentRect.Height))
                Return
            End If

            Dim ctrl As Boolean = KeyDown(&H11), shift As Boolean = KeyDown(&H10)
            Dim i As Integer = HitItem(p)
            _downIndex = i
            If i >= 0 Then
                Dim id = _fence.Items(i)
                If shift AndAlso _anchor >= 0 Then
                    If Not ctrl Then _selected.Clear()
                    Dim a As Integer = Math.Min(_anchor, i), b As Integer = Math.Max(_anchor, i)
                    For k As Integer = a To b
                        _selected.Add(_fence.Items(k))
                    Next
                ElseIf ctrl Then
                    If Not _selected.Remove(id) Then _selected.Add(id)
                    _anchor = i
                Else
                    If Not _selected.Contains(id) Then
                        _selected.Clear()
                        _selected.Add(id)
                    End If
                    _anchor = i
                End If
                _pendingDrag = _selected.Contains(id)
            ElseIf ContentRect.Contains(p) Then
                _rubberBase = If(ctrl, New HashSet(Of String)(_selected, StringComparer.OrdinalIgnoreCase), New HashSet(Of String)(StringComparer.OrdinalIgnoreCase))
                If Not ctrl Then _selected.Clear()
                _rubber = True
                _rubberRect = New Rectangle(p, Size.Empty)
            End If
            Render()
        End Sub

        Private Sub OnMouseMove(p As Point)
            If Not _trackingLeave Then
                Dim tme As New TRACKMOUSEEVENTDATA With {.cbSize = Marshal.SizeOf(Of TRACKMOUSEEVENTDATA)(), .dwFlags = TME_LEAVE, .hwndTrack = Handle}
                _trackingLeave = TrackMouseEvent(tme)
            End If

            If _thumbDrag Then
                Dim track = ScrollTrack()
                Dim thumb = ScrollThumb()
                If track.HasValue AndAlso thumb.HasValue Then
                    Dim range As Integer = track.Value.Height - thumb.Value.Height
                    Dim ratio As Double = If(range <= 0, 0, (p.Y - _thumbGrabOffset - track.Value.Y) / CDbl(range))
                    _scroll = CInt(Math.Round(Math.Clamp(ratio, 0, 1) * MaxScroll))
                    Render()
                End If
                Return
            End If

            If _pendingDrag AndAlso (Math.Abs(p.X - _downPoint.X) > GetSystemMetrics(SM_CXDRAG) OrElse Math.Abs(p.Y - _downPoint.Y) > GetSystemMetrics(SM_CYDRAG)) Then
                _pendingDrag = False
                ReleaseCapture()
                If _fence.Frozen Then Return ' contenuto congelato: niente trascinamento fuori né riordino
                Dim items = SelectedOrdered()
                If items.Count > 0 Then _host.BeginDragOut(_fence, items)
                Return
            End If

            If _rubber Then
                _rubberRect = Rectangle.FromLTRB(Math.Min(p.X, _downPoint.X), Math.Min(p.Y, _downPoint.Y), Math.Max(p.X, _downPoint.X), Math.Max(p.Y, _downPoint.Y))
                ' scorrimento automatico vicino ai bordi
                Dim c = ContentRect
                If p.Y < c.Top Then
                    _scroll = Math.Max(0, _scroll - S(8))
                ElseIf p.Y > c.Bottom Then
                    _scroll = Math.Min(MaxScroll, _scroll + S(8))
                End If
                _selected.Clear()
                _selected.UnionWith(_rubberBase)
                For i As Integer = 0 To _fence.Items.Count - 1
                    If CellRect(i).IntersectsWith(_rubberRect) Then _selected.Add(_fence.Items(i))
                Next
                Render()
                Return
            End If

            Dim hoverIndex As Integer = HitItem(p)
            If hoverIndex <> _hover Then
                _hover = hoverIndex
                Render()
            End If
        End Sub

        Private Sub OnLeftUp(p As Point)
            Dim wasPending As Boolean = _pendingDrag
            _pendingDrag = False
            If _thumbDrag Then
                _thumbDrag = False
                Render()
            End If
            If _rubber Then
                _rubber = False
                Render()
            End If
            ReleaseCapture()

            ' clic semplice su un elemento già selezionato insieme ad altri: resta solo lui
            If wasPending AndAlso _downIndex >= 0 AndAlso _downIndex < _fence.Items.Count AndAlso Not KeyDown(&H11) AndAlso Not KeyDown(&H10) Then
                Dim id = _fence.Items(_downIndex)
                If _selected.Count > 1 Then
                    _selected.Clear()
                    _selected.Add(id)
                    Render()
                End If
            End If
        End Sub

        Private Sub OnRightUp(p As Point)
            Dim screen = Cursor.Position
            Dim i As Integer = HitItem(p)
            If i < 0 Then
                _host.ShowFenceMenu(_fence, screen)
                Return
            End If
            Dim id = _fence.Items(i)
            If Not _selected.Contains(id) Then
                _selected.Clear()
                _selected.Add(id)
                _anchor = i
                Render()
            End If
            Dim items = SelectedOrdered()
            ' l'icona cliccata per prima: con icone di cartelle diverse il menu di Windows vale per il suo gruppo
            items.RemoveAll(Function(x) String.Equals(x, id, StringComparison.OrdinalIgnoreCase))
            items.Insert(0, id)
            Dim extra As New List(Of (Id As Integer, Text As String))()
            If Not _fence.Frozen Then
                If items.Count = 1 AndAlso _host.IsProgramItem(items(0)) Then extra.Add((ExtraEditProgram, L.T("links.editProgram")))
                If _fence.IsLinks AndAlso _host.CanUpdateFromCatalog(items) Then extra.Add((ExtraUpdateFromCatalog, L.T("links.updateFromCatalog")))
                If _fence.IsLinks Then extra.Add((ExtraAddToCatalog, L.T("links.addToCatalog")))
                If Not _fence.IsFolder Then extra.Add((ExtraRemove, L.T(If(_fence.IsDesktop, "fence.removeItem", "fence.removeLink"))))
                extra.Add((ExtraRename, L.T("fence.renameItem")))
                If items.Any(Function(x) _host.HasCustomName(x)) Then extra.Add((ExtraNameReset, L.T("item.resetName")))
                extra.Add((ExtraIconFile, L.T("icon.changeFromFile")))
                extra.Add((ExtraIconImage, L.T("icon.changeFromImage")))
                If items.Any(Function(x) _host.HasCustomIcon(x)) Then extra.Add((ExtraIconReset, L.T("icon.reset")))
            End If
            ' elementi dei collegamenti non raggiungibili o non ancora verificati: solo le voci del programma
            Dim result = If(items.All(Function(x) _host.IsItemReachable(_fence, x)),
                ShellContextMenu.Show(Handle, items, screen, extra, BlockedVerbs),
                ShellContextMenu.ShowExtrasOnly(Handle, screen, extra))
            If _fence.Frozen Then Return ' per sicurezza: nessuna modifica al contenuto
            Select Case If(result.ExtraId, 0)
                Case ExtraEditProgram : _host.EditProgram(_fence, items(0))
                Case ExtraUpdateFromCatalog : _host.UpdateItemsFromCatalog(_fence, items)
                Case ExtraAddToCatalog : _host.AddItemsToCatalog(_fence, items)
                Case ExtraRemove : _host.RemoveFromFence(_fence, items)
                Case ExtraIconFile : _host.RequestCustomIcon(_fence, items, CustomIconAction.FromIconFile)
                Case ExtraIconImage : _host.RequestCustomIcon(_fence, items, CustomIconAction.FromImage)
                Case ExtraIconReset : _host.RequestCustomIcon(_fence, items, CustomIconAction.Reset)
                Case ExtraNameReset : _host.ResetCustomNames(_fence, items)
                Case ExtraRename : _host.RenameItem(_fence, items(0))
                Case Else
                    If result.RenameRequested Then _host.RenameItem(_fence, items(0))
            End Select
        End Sub

        Private Sub ScrollBy(delta As Integer)
            Dim old As Integer = _scroll
            _scroll += delta
            ClampScroll()
            If _scroll <> old Then Render()
        End Sub

        ' =====================================================================
        ' Tastiera
        ' =====================================================================

        Private Sub OnKeyDown(vk As Integer)
            Dim ctrl As Boolean = KeyDown(&H11)
            Dim items = SelectedOrdered()
            Select Case vk
                Case &HD ' Invio
                    If items.Count > 0 Then _host.OpenItems(_fence, items)
                Case &H2E ' Canc
                    If items.Count > 0 AndAlso Not _fence.Frozen Then _host.DeleteItems(_fence, items)
                Case &H71 ' F2
                    If items.Count > 0 AndAlso Not _fence.Frozen Then _host.RenameItem(_fence, items(0))
                Case &H1B ' Esc
                    _selected.Clear()
                    Render()
                Case &H41 ' Ctrl+A
                    If ctrl Then
                        _selected.Clear()
                        _selected.UnionWith(_fence.Items)
                        Render()
                    End If
                Case &H43 ' Ctrl+C
                    If ctrl AndAlso items.Count > 0 AndAlso items.All(Function(x) _host.IsItemReachable(_fence, x)) Then ShellContextMenu.InvokeVerb(Handle, items, "copy")
                Case &H58 ' Ctrl+X
                    If ctrl AndAlso items.Count > 0 AndAlso Not _fence.Frozen AndAlso _fence.IsDesktop Then ShellContextMenu.InvokeVerb(Handle, items, "cut")
                Case &H26 : MoveFocus(-Grid().Cols) ' su
                Case &H28 : MoveFocus(Grid().Cols)  ' giù
                Case &H25 : MoveFocus(-1)           ' sinistra
                Case &H27 : MoveFocus(1)            ' destra
            End Select
        End Sub

        Private Sub MoveFocus([step] As Integer)
            If _fence.Items.Count = 0 Then Return
            Dim current As Integer = If(_anchor >= 0 AndAlso _anchor < _fence.Items.Count, _anchor, 0)
            Dim nextIndex As Integer = Math.Clamp(current + [step], 0, _fence.Items.Count - 1)
            _selected.Clear()
            _selected.Add(_fence.Items(nextIndex))
            _anchor = nextIndex
            ' rendi visibile l'elemento
            Dim r = CellRect(nextIndex)
            Dim c = ContentRect
            If r.Top < c.Top Then
                _scroll -= c.Top - r.Top
            ElseIf r.Bottom > c.Bottom Then
                _scroll += r.Bottom - c.Bottom
            End If
            ClampScroll()
            Render()
        End Sub

        ' =====================================================================
        ' Rilascio di elementi trascinati sul contenitore
        ' =====================================================================

        Private Function ScreenToWindow(pt As POINTL) As Point
            Dim r = ScreenBounds()
            Return New Point(pt.X - r.Left, pt.Y - r.Top)
        End Function

        Private NotInheritable Class DropTarget
            Implements IOleDropTarget

            Private ReadOnly _w As FenceWindow
            Private _data As ComDataObject

            Public Sub New(w As FenceWindow)
                _w = w
            End Sub

            Public Function DragEnter(pDataObj As ComDataObject, grfKeyState As UInteger, pt As POINTL, ByRef pdwEffect As UInteger) As Integer Implements IOleDropTarget.DragEnter
                _data = pDataObj
                Return Update(grfKeyState, pt, pdwEffect)
            End Function

            Public Function DragOver(grfKeyState As UInteger, pt As POINTL, ByRef pdwEffect As UInteger) As Integer Implements IOleDropTarget.DragOver
                Return Update(grfKeyState, pt, pdwEffect)
            End Function

            Private Function Update(keys As UInteger, pt As POINTL, ByRef effect As UInteger) As Integer
                Try
                    Dim wanted As UInteger = If(_data Is Nothing, ShellNative.DROPEFFECT_NONE, _w._host.QueryDrop(_w._fence, _data, keys))
                    Dim allowed As UInteger = effect
                    ' l'effetto serve solo come indicazione al cursore: l'operazione la esegue il programma
                    If wanted = 0UI Then
                        effect = 0UI
                    ElseIf allowed = 0UI OrElse (allowed And wanted) <> 0UI Then
                        effect = wanted
                    ElseIf (allowed And ShellNative.DROPEFFECT_COPY) <> 0UI Then
                        effect = ShellNative.DROPEFFECT_COPY
                    ElseIf (allowed And ShellNative.DROPEFFECT_MOVE) <> 0UI Then
                        effect = ShellNative.DROPEFFECT_MOVE
                    Else
                        effect = wanted
                    End If
                    Dim p = _w.ScreenToWindow(pt)
                    _w._dropHover = effect <> 0UI
                    _w._dropIndex = If(effect <> 0UI, _w.InsertIndexAt(p), -1)
                    ' scorrimento automatico vicino ai bordi
                    Dim c = _w.ContentRect
                    If p.Y < c.Top + _w.S(12) Then
                        _w._scroll = Math.Max(0, _w._scroll - _w.S(10))
                    ElseIf p.Y > c.Bottom - _w.S(12) Then
                        _w._scroll = Math.Min(_w.MaxScroll, _w._scroll + _w.S(10))
                    End If
                    _w.Render()
                Catch ex As Exception
                    Log.Error("Trascinamento sul contenitore", ex)
                    effect = ShellNative.DROPEFFECT_NONE
                End Try
                Return 0
            End Function

            Public Function DragLeave() As Integer Implements IOleDropTarget.DragLeave
                _data = Nothing
                _w._dropHover = False
                _w._dropIndex = -1
                _w.Render()
                Return 0
            End Function

            Public Function Drop(pDataObj As ComDataObject, grfKeyState As UInteger, pt As POINTL, ByRef pdwEffect As UInteger) As Integer Implements IOleDropTarget.Drop
                Dim index As Integer = _w.InsertIndexAt(_w.ScreenToWindow(pt))
                _w._dropHover = False
                _w._dropIndex = -1
                Try
                    If _w._host.QueryDrop(_w._fence, pDataObj, grfKeyState) <> 0UI Then
                        _w._host.Drop(_w._fence, pDataObj, grfKeyState, index)
                    End If
                Catch ex As Exception
                    Log.Error("Rilascio sul contenitore", ex)
                End Try
                ' l'operazione l'ha già fatta il programma: la sorgente non deve fare altro (es. cancellare l'originale)
                pdwEffect = ShellNative.DROPEFFECT_NONE
                _data = Nothing
                _w.Render()
                Return 0
            End Function
        End Class

        Public Sub Dispose() Implements IDisposable.Dispose
            Try
                If Handle <> IntPtr.Zero Then
                    If _dropRegistered Then
                        ShellNative.RevokeDragDrop(Handle)
                        _dropRegistered = False
                    End If
                    If IsWindow(Handle) Then
                        DestroyHandle()
                    Else
                        ReleaseHandle()
                    End If
                End If
            Catch ex As Exception
                Log.Error("Chiusura della finestra del contenitore", ex)
            End Try
        End Sub

    End Class

End Namespace
