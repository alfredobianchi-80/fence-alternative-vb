Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Windows.Forms
Imports FenceAlternative.Localization
Imports FenceAlternative.Util

Namespace Shell

    ''' <summary>
    ''' Icone personalizzate mostrate nei contenitori: scelta (finestra "Cambia icona" di Windows o immagine),
    ''' copia nella cartella Icone come PNG e lettura con cache. Il file a cui si applica non viene mai modificato.
    ''' </summary>
    Friend NotInheritable Class IconPicker

        Private Sub New()
        End Sub

        ''' <summary>Dimensione massima salvata (lato, in pixel).</summary>
        Private Const StoredSize As Integer = 256

        Private Shared ReadOnly Originals As New Dictionary(Of String, Bitmap)(StringComparer.OrdinalIgnoreCase)
        Private Shared ReadOnly Scaled As New Dictionary(Of (String, Integer), Bitmap)()

        <DllImport("shell32.dll", EntryPoint:="PickIconDlg", CharSet:=CharSet.Unicode)>
        Private Shared Function PickIconDlg(hwnd As IntPtr, iconPath As StringBuilder, cchIconPath As UInteger, ByRef iconIndex As Integer) As Integer
        End Function

        <DllImport("shell32.dll", EntryPoint:="SHDefExtractIconW", CharSet:=CharSet.Unicode)>
        Private Shared Function SHDefExtractIcon(iconFile As String, index As Integer, flags As UInteger, <Out> ByRef large As IntPtr, <Out> ByRef small As IntPtr, iconSize As UInteger) As Integer
        End Function

        <DllImport("user32.dll")>
        Private Shared Function DestroyIcon(hIcon As IntPtr) As Boolean
        End Function

        ' ---------------------------------------------------------------- Scelta

        ''' <summary>
        ''' Finestra "Cambia icona" di Windows: icone contenute in file .ico, .exe, .dll.
        ''' Restituisce l'immagine scelta o null se annullata.
        ''' </summary>
        Public Shared Function PickFromIconFile(owner As IntPtr, itemPath As String) As Bitmap
            Dim start As String = Environment.ExpandEnvironmentVariables("%SystemRoot%\System32\shell32.dll")
            If itemPath IsNot Nothing Then
                Dim ext = Path.GetExtension(itemPath).ToLowerInvariant()
                If (ext = ".exe" OrElse ext = ".dll" OrElse ext = ".ico") AndAlso File.Exists(itemPath) Then start = itemPath
            End If
            Dim sb As New StringBuilder(start, 1024)
            Dim index As Integer = 0
            Try
                If PickIconDlg(owner, sb, CUInt(sb.Capacity), index) = 0 Then Return Nothing
            Catch ex As Exception
                Log.Error("Finestra Cambia icona", ex)
                Return Nothing
            End Try
            Dim iconFile = Environment.ExpandEnvironmentVariables(sb.ToString())
            Dim bmp = ExtractIcon(iconFile, index)
            If bmp Is Nothing Then
                Log.Info($"Icona {index} di {iconFile} non estratta")
                ShowLoadFailed()
            End If
            Return bmp
        End Function

        ''' <summary>Scelta di un'immagine (.png, .jpg, .bmp, .gif, .ico). Restituisce null se annullata o non leggibile.</summary>
        Public Shared Function PickImage(owner As IWin32Window) As Bitmap
            Using dlg As New OpenFileDialog With {
                .Title = L.T("icon.pickImageTitle"),
                .Filter = L.T("icon.imageFilter") & "|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.ico",
                .CheckFileExists = True,
                .Multiselect = False
            }
                If If(owner Is Nothing, dlg.ShowDialog(), dlg.ShowDialog(owner)) <> DialogResult.OK Then Return Nothing
                Dim bmp = LoadImageFile(dlg.FileName)
                If bmp Is Nothing Then ShowLoadFailed()
                Return bmp
            End Using
        End Function

        Private Shared Sub ShowLoadFailed()
            MessageBox.Show(L.T("icon.loadFailed"), Program.DisplayName, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Sub

        Private Shared Function LoadImageFile(file As String) As Bitmap
            Try
                If String.Equals(Path.GetExtension(file), ".ico", StringComparison.OrdinalIgnoreCase) Then
                    Using ico As New Icon(file, StoredSize, StoredSize)
                        Return ico.ToBitmap()
                    End Using
                End If
                Using fs = IO.File.OpenRead(file)
                    Using img = Image.FromStream(fs)
                        Return New Bitmap(img)
                    End Using
                End Using
            Catch ex As Exception
                Log.Error($"Immagine non leggibile: {file}", ex)
                Return Nothing
            End Try
        End Function

        ''' <summary>Icona numero index (o con identificatore -index) di un file .ico, .exe, .dll; null se non c'è.</summary>
        Public Shared Function ExtractFrom(file As String, index As Integer) As Bitmap
            Return ExtractIcon(file, index)
        End Function

        Private Shared Function ExtractIcon(file As String, index As Integer) As Bitmap
            ' prima la dimensione grande, poi dimensioni via via più piccole se il file non le ha
            For Each iconSize As UInteger In New UInteger() {256UI, 128UI, 64UI, 48UI, 32UI}
                Dim large As IntPtr = IntPtr.Zero, small As IntPtr = IntPtr.Zero
                Try
                    If SHDefExtractIcon(file, index, 0UI, large, small, iconSize) <> 0 OrElse large = IntPtr.Zero Then Continue For
                    Using ico = Icon.FromHandle(large)
                        Return ico.ToBitmap()
                    End Using
                Catch ex As Exception
                    Log.Error($"Estrazione icona da {file}", ex)
                Finally
                    If large <> IntPtr.Zero Then DestroyIcon(large)
                    If small <> IntPtr.Zero Then DestroyIcon(small)
                End Try
            Next
            Return Nothing
        End Function

        ' ---------------------------------------------------------------- Archivio

        ''' <summary>Salva l'immagine (ridotta a 256 px, quadrata, con trasparenza) e restituisce il nome del file.</summary>
        Public Shared Function Store(source As Bitmap) As String
            Try
                Directory.CreateDirectory(AppPaths.IconsDir)
                Using square = Fit(source, Math.Min(StoredSize, Math.Max(source.Width, source.Height)))
                    Dim name = Guid.NewGuid().ToString("N") & ".png"
                    square.Save(Path.Combine(AppPaths.IconsDir, name), ImageFormat.Png)
                    Return name
                End Using
            Catch ex As Exception
                Log.Error("Salvataggio dell'icona personalizzata", ex)
                Return Nothing
            End Try
        End Function

        ''' <summary>Immagine salvata, adattata alla dimensione richiesta (null se il file manca).</summary>
        Public Shared Function [Get](name As String, sizePx As Integer) As Bitmap
            If sizePx <= 0 Then Return Nothing
            Dim cached As Bitmap = Nothing
            If Scaled.TryGetValue((name, sizePx), cached) Then Return cached
            Dim original As Bitmap = Nothing
            If Not Originals.TryGetValue(name, original) Then
                original = Nothing
                Dim file = Path.Combine(AppPaths.IconsDir, name)
                Try
                    If IO.File.Exists(file) Then
                        Using fs = IO.File.OpenRead(file)
                            Using img = Image.FromStream(fs)
                                original = New Bitmap(img)
                            End Using
                        End Using
                    End If
                Catch ex As Exception
                    Log.Error($"Icona personalizzata non leggibile: {file}", ex)
                End Try
                Originals(name) = original
            End If
            If original Is Nothing Then Return Nothing
            Dim result = Fit(original, sizePx)
            Scaled((name, sizePx)) = result
            Return result
        End Function

        ''' <summary>
        ''' Cancella dalla cartella Icone le immagini non più usate né dalla disposizione corrente
        ''' né da alcuna istantanea (così ripristinare un'istantanea ritrova le sue icone).
        ''' </summary>
        Public Shared Sub Cleanup(referenced As IEnumerable(Of String))
            Try
                If Not Directory.Exists(AppPaths.IconsDir) Then Return
                Dim keep As New HashSet(Of String)(referenced, StringComparer.OrdinalIgnoreCase)
                For Each file In Directory.GetFiles(AppPaths.IconsDir, "*.png")
                    Dim name = Path.GetFileName(file)
                    If keep.Contains(name) Then Continue For
                    ' margine di sicurezza: mai cancellare file appena creati
                    If DateTime.Now - IO.File.GetLastWriteTime(file) < TimeSpan.FromMinutes(10) Then Continue For
                    IO.File.Delete(file)
                    Originals.Remove(name)
                Next
            Catch ex As Exception
                Log.Error("Pulizia della cartella Icone", ex)
            End Try
        End Sub

        ''' <summary>Immagine in PNG base64 (ridotta a 256 px, quadrata), per salvarla dentro un file JSON; null se non riesce.</summary>
        Public Shared Function ToPngBase64(source As Bitmap) As String
            Try
                Using square = Fit(source, Math.Min(StoredSize, Math.Max(source.Width, source.Height)))
                    Using ms As New MemoryStream()
                        square.Save(ms, ImageFormat.Png)
                        Return Convert.ToBase64String(ms.ToArray())
                    End Using
                End Using
            Catch ex As Exception
                Log.Error("Conversione dell'icona in PNG", ex)
                Return Nothing
            End Try
        End Function

        ''' <summary>Immagine da PNG base64, adattata alla dimensione richiesta (nuova, da liberare); null se non valida.</summary>
        Public Shared Function FromPngBase64(data As String, sizePx As Integer) As Bitmap
            If String.IsNullOrEmpty(data) OrElse sizePx <= 0 Then Return Nothing
            Try
                Using ms As New MemoryStream(Convert.FromBase64String(data))
                    Using img = Image.FromStream(ms)
                        Using bmp As New Bitmap(img)
                            Return Fit(bmp, sizePx)
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                Log.Error("Icona dell'elenco non leggibile", ex)
                Return Nothing
            End Try
        End Function

        ''' <summary>Copia quadrata della dimensione indicata, con l'immagine centrata e proporzionata.</summary>
        Private Shared Function Fit(src As Bitmap, size As Integer) As Bitmap
            size = Math.Max(1, size)
            Dim dst As New Bitmap(size, size, PixelFormat.Format32bppArgb)
            Using g = Graphics.FromImage(dst)
                g.Clear(Color.Transparent)
                g.InterpolationMode = InterpolationMode.HighQualityBicubic
                g.PixelOffsetMode = PixelOffsetMode.HighQuality
                g.SmoothingMode = SmoothingMode.HighQuality
                Dim scale As Double = Math.Min(size / CDbl(src.Width), size / CDbl(src.Height))
                Dim w As Integer = Math.Max(1, CInt(Math.Round(src.Width * scale))), h As Integer = Math.Max(1, CInt(Math.Round(src.Height * scale)))
                g.DrawImage(src, New Rectangle((size - w) \ 2, (size - h) \ 2, w, h))
            End Using
            Return dst
        End Function

        ''' <summary>Elenco dei nomi dei file immagine usati in una mappa di icone personalizzate.</summary>
        Public Shared Function Names(map As IReadOnlyDictionary(Of String, String)) As IEnumerable(Of String)
            Return map.Values.Distinct(StringComparer.OrdinalIgnoreCase)
        End Function

    End Class

End Namespace
