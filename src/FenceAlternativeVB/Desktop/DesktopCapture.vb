Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports FenceAlternative.Util

Namespace Desktop

    ''' <summary>
    ''' Immagine del desktop per le istantanee.
    ''' Prima prova a catturare solo la finestra del desktop (sfondo, icone, contenitori) con PrintWindow
    ''' e PW_RENDERFULLCONTENT, così le finestre aperte non coprono nulla; se il risultato è vuoto
    ''' (quasi tutto nero), usa la foto dell'intero schermo. Tutti i monitor in un'unica immagine.
    ''' </summary>
    Friend NotInheritable Class DesktopCapture

        Private Sub New()
        End Sub

        Private Const PW_RENDERFULLCONTENT As UInteger = &H2UI

        <DllImport("user32.dll")>
        Private Shared Function PrintWindow(hwnd As IntPtr, hdc As IntPtr, flags As UInteger) As Boolean
        End Function
        <DllImport("user32.dll")>
        Private Shared Function GetShellWindow() As IntPtr
        End Function
        <DllImport("user32.dll")>
        Private Shared Function GetWindowRect(hwnd As IntPtr, <Out> ByRef rect As RECT) As Boolean
        End Function
        <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function FindWindowEx(parent As IntPtr, after As IntPtr, cls As String, name As String) As IntPtr
        End Function
        <DllImport("user32.dll")>
        Private Shared Function EnumWindows(proc As EnumProc, lParam As IntPtr) As Boolean
        End Function
        <DllImport("user32.dll")>
        Private Shared Function IsWindowVisible(hwnd As IntPtr) As Boolean
        End Function
        Private Delegate Function EnumProc(hwnd As IntPtr, lParam As IntPtr) As Boolean

        <StructLayout(LayoutKind.Sequential)>
        Private Structure RECT
            Public Left, Top, Right, Bottom As Integer
        End Structure

        ''' <summary>Immagine del desktop (tutti i monitor), oppure null se non è stato possibile catturarla.</summary>
        Public Shared Function Capture() As Bitmap
            Dim vs = SystemInformation.VirtualScreen
            If vs.Width <= 0 OrElse vs.Height <= 0 Then Return Nothing
            For Each hwnd In DesktopWindows()
                Dim bmp = TryPrintWindow(hwnd, vs)
                If bmp Is Nothing Then Continue For
                If LooksValid(bmp) Then
                    Log.Info("Immagine dell'istantanea: solo desktop")
                    Return bmp
                End If
                bmp.Dispose()
            Next
            Log.Info("Immagine dell'istantanea: schermo intero (cattura del solo desktop non riuscita)")
            Return TryScreen(vs)
        End Function

        ''' <summary>Salva come JPEG (qualità 85).</summary>
        Public Shared Sub SaveJpeg(image As Bitmap, path As String)
            Dim codec = ImageCodecInfo.GetImageEncoders().FirstOrDefault(Function(c) c.FormatID = ImageFormat.Jpeg.Guid)
            Dim tmp = path & ".tmp"
            If codec Is Nothing Then
                image.Save(tmp, ImageFormat.Jpeg)
            Else
                Using p As New EncoderParameters(1)
                    p.Param(0) = New EncoderParameter(Imaging.Encoder.Quality, 85L)
                    image.Save(tmp, codec, p)
                End Using
            End If
            File.Move(tmp, path, overwrite:=True)
        End Sub

        ''' <summary>Finestre candidate: quella che contiene le icone (SHELLDLL_DefView), poi la finestra della shell.</summary>
        Private Shared Function DesktopWindows() As List(Of IntPtr)
            Dim list As New List(Of IntPtr)()
            EnumWindows(Function(h, l)
                            If FindWindowEx(h, IntPtr.Zero, "SHELLDLL_DefView", Nothing) <> IntPtr.Zero Then list.Add(h)
                            Return True
                        End Function, IntPtr.Zero)
            Dim shell = GetShellWindow()
            If shell <> IntPtr.Zero AndAlso Not list.Contains(shell) Then list.Add(shell)
            Return list
        End Function

        Private Shared Function TryPrintWindow(hwnd As IntPtr, vs As Rectangle) As Bitmap
            Try
                Dim r As RECT
                If Not GetWindowRect(hwnd, r) OrElse r.Right <= r.Left OrElse r.Bottom <= r.Top Then Return Nothing
                Using part As New Bitmap(r.Right - r.Left, r.Bottom - r.Top, PixelFormat.Format32bppArgb)
                    Using g = Graphics.FromImage(part)
                        Dim hdc = g.GetHdc()
                        Dim ok As Boolean
                        Try
                            ok = PrintWindow(hwnd, hdc, PW_RENDERFULLCONTENT)
                        Finally
                            g.ReleaseHdc(hdc)
                        End Try
                        If Not ok Then Return Nothing
                    End Using
                    ' riporta nell'area di tutti i monitor (la finestra del desktop di solito coincide con essa)
                    Dim result As New Bitmap(vs.Width, vs.Height, PixelFormat.Format24bppRgb)
                    Using g = Graphics.FromImage(result)
                        g.Clear(Color.Black)
                        g.DrawImageUnscaled(part, r.Left - vs.Left, r.Top - vs.Top)
                    End Using
                    Return result
                End Using
            Catch ex As Exception
                Log.Error("Cattura della finestra del desktop", ex)
                Return Nothing
            End Try
        End Function

        Private Shared Function TryScreen(vs As Rectangle) As Bitmap
            Try
                Dim bmp As New Bitmap(vs.Width, vs.Height, PixelFormat.Format24bppRgb)
                Using g = Graphics.FromImage(bmp)
                    g.CopyFromScreen(vs.Left, vs.Top, 0, 0, vs.Size, CopyPixelOperation.SourceCopy)
                End Using
                Return bmp
            Catch ex As Exception
                Log.Error("Cattura dello schermo", ex)
                Return Nothing
            End Try
        End Function

        ''' <summary>
        ''' Scarta le catture non riuscite: PrintWindow che fallisce lascia l'immagine nera. Si controlla il nero
        ''' (non "un solo colore"), così uno sfondo a tinta unita non fa scartare una cattura buona.
        ''' </summary>
        Private Shared Function LooksValid(bmp As Bitmap) As Boolean
            Dim samples As Integer = 0, black As Integer = 0
            Dim stepX As Integer = Math.Max(1, bmp.Width \ 40), stepY As Integer = Math.Max(1, bmp.Height \ 30)
            For y As Integer = stepY \ 2 To bmp.Height - 1 Step stepY
                For x As Integer = stepX \ 2 To bmp.Width - 1 Step stepX
                    Dim c = bmp.GetPixel(x, y)
                    If c.R < 6 AndAlso c.G < 6 AndAlso c.B < 6 Then black += 1
                    samples += 1
                Next
            Next
            Return samples > 0 AndAlso black < samples * 0.9
        End Function

    End Class

End Namespace
