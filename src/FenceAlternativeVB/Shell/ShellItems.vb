Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.ComTypes
Imports FenceAlternative.Native
Imports FenceAlternative.Util

Namespace Shell

    ''' <summary>Nomi, icone, apertura e oggetti della shell per i file del desktop.</summary>
    Friend NotInheritable Class ShellItems

        Private Sub New()
        End Sub

        Private Shared ReadOnly IconCache As New Dictionary(Of String, Bitmap)(StringComparer.OrdinalIgnoreCase)
        Private Shared ReadOnly ImageLists As New Dictionary(Of Integer, IImageList)()

        Private Shared ReadOnly TypeNames As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

        ''' <summary>
        ''' Nome del tipo come in Esplora file (es. "Documento PDF"), dall'estensione, senza accedere al file;
        ''' "" per le cartelle si usa il nome del tipo cartella. In memoria per estensione.
        ''' </summary>
        Public Shared Function TypeName(extension As String, isDirectory As Boolean) As String
            Dim key = If(isDirectory, "<cartella>", If(extension, ""))
            Dim name As String = Nothing
            If TypeNames.TryGetValue(key, name) Then Return name
            Dim info As New SHFILEINFO()
            Dim attrs = If(isDirectory, ShellNative.FILE_ATTRIBUTE_DIRECTORY, ShellNative.FILE_ATTRIBUTE_NORMAL)
            Dim probe = If(isDirectory, "cartella", "file" & key)
            name = If(ShellNative.SHGetFileInfo(probe, attrs, info, CUInt(Marshal.SizeOf(Of SHFILEINFO)()), ShellNative.SHGFI_TYPENAME Or ShellNative.SHGFI_USEFILEATTRIBUTES) <> IntPtr.Zero,
                      If(info.szTypeName, ""), "")
            If name.Length = 0 Then name = key.TrimStart("."c).ToUpperInvariant()
            TypeNames(key) = name
            Return name
        End Function

        Public Shared Function Exists(path As String) As Boolean
            Return File.Exists(path) OrElse Directory.Exists(path)
        End Function

        ''' <summary>Nome come lo mostra Esplora risorse (es. senza ".lnk").</summary>
        Public Shared Function DisplayName(path As String) As String
            Dim cached As String = Nothing
            If NameCache.TryGetValue(path, cached) Then Return cached
            Dim info As New SHFILEINFO()
            Dim name As String = If(ShellNative.SHGetFileInfo(path, 0UI, info, CUInt(Marshal.SizeOf(Of SHFILEINFO)()), ShellNative.SHGFI_DISPLAYNAME) <> IntPtr.Zero _
                                    AndAlso Not String.IsNullOrEmpty(info.szDisplayName),
                info.szDisplayName,
                IO.Path.GetFileNameWithoutExtension(path))
            NameCache(path) = name
            Return name
        End Function

        Private Shared ReadOnly NameCache As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

        ''' <summary>Dimentica icona e nome memorizzati (il file è cambiato o è stato rinominato).</summary>
        Public Shared Sub InvalidateIcon(path As String)
            NameCache.Remove(path)
            Dim prefix = path & "|"
            Dim keys As New List(Of String)()
            For Each k In IconCache.Keys
                If k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) Then keys.Add(k)
            Next
            For Each k In keys
                IconCache(k).Dispose()
                IconCache.Remove(k)
            Next
        End Sub

        ''' <summary>Icona della shell, con le sovrapposizioni (freccia dei collegamenti), alla dimensione richiesta.</summary>
        ''' <param name="generic">
        ''' Icona generica del tipo di file (dall'estensione; cartella se non ce l'ha) senza accedere al file:
        ''' per gli elementi non raggiungibili o non ancora verificati, che potrebbero bloccare la lettura (rete).
        ''' </param>
        ''' <param name="overlay">False = senza sovrapposizioni (es. la freccia dei collegamenti).</param>
        Public Shared Function GetIcon(path As String, sizePx As Integer, Optional generic As Boolean = False, Optional overlay As Boolean = True) As Bitmap
            Dim key = path & "|" & sizePx & If(generic, "|g", "") & If(overlay, "", "|n")
            Dim cached As Bitmap = Nothing
            If IconCache.TryGetValue(key, cached) Then Return cached
            Dim result As Bitmap = Nothing
            Try
                Dim info As New SHFILEINFO()
                Dim flags As UInteger = ShellNative.SHGFI_SYSICONINDEX Or ShellNative.SHGFI_ICON Or ShellNative.SHGFI_OVERLAYINDEX
                Dim attrs As UInteger = 0UI
                If generic Then
                    flags = flags Or ShellNative.SHGFI_USEFILEATTRIBUTES
                    attrs = If(String.IsNullOrEmpty(IO.Path.GetExtension(path)), ShellNative.FILE_ATTRIBUTE_DIRECTORY, ShellNative.FILE_ATTRIBUTE_NORMAL)
                End If
                If ShellNative.SHGetFileInfo(path, attrs, info, CUInt(Marshal.SizeOf(Of SHFILEINFO)()), flags) = IntPtr.Zero Then
                    Return Nothing
                End If
                If info.hIcon <> IntPtr.Zero Then ShellNative.DestroyIcon(info.hIcon)
                Dim index As Integer = info.iIcon And &HFFFFFF
                Dim overlayIndex As Integer = If(overlay, (info.iIcon >> 24) And &HFF, 0)

                Dim list As Integer = If(sizePx <= 32, ShellNative.SHIL_LARGE, If(sizePx <= 56, ShellNative.SHIL_EXTRALARGE, ShellNative.SHIL_JUMBO))
                Dim bmp = IconFromList(list, index, overlayIndex)
                ' Molti file hanno solo l'icona da 48 px: nella lista "jumbo" appare piccola in un angolo.
                If bmp IsNot Nothing AndAlso list = ShellNative.SHIL_JUMBO AndAlso VisibleExtent(bmp) <= 64 Then
                    bmp.Dispose()
                    bmp = IconFromList(ShellNative.SHIL_EXTRALARGE, index, overlayIndex)
                End If
                If bmp Is Nothing Then Return Nothing
                result = Scale(bmp, sizePx)
                If Not ReferenceEquals(result, bmp) Then bmp.Dispose()
            Catch ex As Exception
                Log.Error($"Icona non disponibile per {path}", ex)
            End Try
            If result IsNot Nothing Then IconCache(key) = result
            Return result
        End Function

        Private Shared Function IconFromList(list As Integer, index As Integer, overlay As Integer) As Bitmap
            Dim il As IImageList = Nothing
            If Not ImageLists.TryGetValue(list, il) Then
                Dim iid = ShellGuids.IID_IImageList
                If ShellNative.SHGetImageList(list, iid, il) <> 0 OrElse il Is Nothing Then Return Nothing
                ImageLists(list) = il
            End If
            Dim hicon As IntPtr
            If il.GetIcon(index, ShellNative.ILD_TRANSPARENT Or (overlay << 8), hicon) <> 0 OrElse hicon = IntPtr.Zero Then Return Nothing
            Try
                Using ico = Icon.FromHandle(hicon)
                    Return ico.ToBitmap()
                End Using
            Finally
                ShellNative.DestroyIcon(hicon)
            End Try
        End Function

        ''' <summary>Dimensione della parte non trasparente dell'immagine.</summary>
        Private Shared Function VisibleExtent(bmp As Bitmap) As Integer
            Dim minX As Integer = bmp.Width, minY As Integer = bmp.Height, maxX As Integer = -1, maxY As Integer = -1
            Dim data = bmp.LockBits(New Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb)
            Try
                Dim row = New Integer(bmp.Width - 1) {}
                For y As Integer = 0 To bmp.Height - 1
                    Marshal.Copy(data.Scan0 + y * data.Stride, row, 0, bmp.Width)
                    For x As Integer = 0 To bmp.Width - 1
                        If ((row(x) >> 24) And &HFF) < 16 Then Continue For
                        If x < minX Then minX = x
                        If x > maxX Then maxX = x
                        If y < minY Then minY = y
                        If y > maxY Then maxY = y
                    Next
                Next
            Finally
                bmp.UnlockBits(data)
            End Try
            Return If(maxX < 0, 0, Math.Max(maxX - minX + 1, maxY - minY + 1))
        End Function

        Private Shared Function Scale(src As Bitmap, size As Integer) As Bitmap
            If src.Width = size AndAlso src.Height = size Then Return src
            Dim dst As New Bitmap(size, size, PixelFormat.Format32bppArgb)
            Using g = Graphics.FromImage(dst)
                g.InterpolationMode = InterpolationMode.HighQualityBicubic
                g.PixelOffsetMode = PixelOffsetMode.HighQuality
                g.DrawImage(src, New Rectangle(0, 0, size, size))
            End Using
            Return dst
        End Function

        Public Shared Sub Open(path As String)
            Try
                Process.Start(New ProcessStartInfo(path) With {.UseShellExecute = True, .WorkingDirectory = If(IO.Path.GetDirectoryName(path), "")})
            Catch ex As Exception
                Log.Error($"Apertura non riuscita: {path}", ex)
            End Try
        End Sub

        ' ---------------------------------------------------------------- PIDL e oggetti della shell

        ''' <summary>
        ''' Ottiene cartella padre e PIDL relativi dei percorsi (tutti nella stessa cartella)
        ''' e li passa all'azione. I PIDL vengono liberati al termine.
        ''' </summary>
        Public Shared Function WithChildren(Of T)(paths As IReadOnlyList(Of String), action As Func(Of IShellFolder, IntPtr(), T)) As T
            Dim absolute As New List(Of IntPtr)()
            Try
                Dim parent As IShellFolder = Nothing
                Dim children As New List(Of IntPtr)()
                ' solo gli elementi nella stessa cartella del primo (desktop dell'utente oppure desktop comune)
                Dim firstDir = If(paths.Count > 0, Path.GetDirectoryName(paths(0)), Nothing)
                For Each p In paths
                    If Not String.Equals(Path.GetDirectoryName(p), firstDir, StringComparison.OrdinalIgnoreCase) Then Continue For
                    Dim pidl As IntPtr
                    Dim attrs As UInteger
                    If ShellNative.SHParseDisplayName(p, IntPtr.Zero, pidl, 0UI, attrs) <> 0 OrElse pidl = IntPtr.Zero Then Continue For
                    absolute.Add(pidl)
                    Dim iid = ShellGuids.IID_IShellFolder
                    Dim folderObj As Object = Nothing
                    Dim last As IntPtr
                    If ShellNative.SHBindToParent(pidl, iid, folderObj, last) <> 0 Then Continue For
                    If parent Is Nothing Then
                        parent = DirectCast(folderObj, IShellFolder)
                    ElseIf Marshal.IsComObject(folderObj) Then
                        Marshal.ReleaseComObject(folderObj)
                    End If
                    children.Add(last)
                Next
                If parent Is Nothing OrElse children.Count = 0 Then Return Nothing
                Try
                    Return action(parent, children.ToArray())
                Finally
                    Marshal.ReleaseComObject(parent)
                End Try
            Finally
                For Each p In absolute
                    Marshal.FreeCoTaskMem(p)
                Next
            End Try
        End Function

        ''' <summary>Oggetto dati per il trascinamento: funziona anche con elementi di cartelle diverse.</summary>
        Public Shared Function GetDataObject(hwnd As IntPtr, paths As IReadOnlyList(Of String)) As IDataObject
            Dim pidls As New List(Of IntPtr)()
            Try
                For Each p In paths
                    Dim pidl As IntPtr
                    Dim attrs As UInteger
                    If ShellNative.SHParseDisplayName(p, IntPtr.Zero, pidl, 0UI, attrs) = 0 AndAlso pidl <> IntPtr.Zero Then pidls.Add(pidl)
                Next
                If pidls.Count = 0 Then Return Nothing
                Dim array As IShellItemArray = Nothing
                If ShellNative.SHCreateShellItemArrayFromIDLists(CUInt(pidls.Count), pidls.ToArray(), array) <> 0 Then Return Nothing
                Try
                    Dim bhid = ShellNative.BHID_DataObject
                    Dim iid = ShellGuids.IID_IDataObject
                    Dim obj As Object = Nothing
                    Return If(array.BindToHandler(IntPtr.Zero, bhid, iid, obj) = 0, TryCast(obj, IDataObject), Nothing)
                Finally
                    Marshal.ReleaseComObject(array)
                End Try
            Catch ex As Exception
                Log.Error("Oggetto dati per il trascinamento", ex)
                Return Nothing
            Finally
                For Each p In pidls
                    Marshal.FreeCoTaskMem(p)
                Next
            End Try
        End Function

    End Class

End Namespace
