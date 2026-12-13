Imports System
Imports System.Drawing
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.ComTypes
Imports System.Text
Imports FenceAlternative.Model
Imports FenceAlternative.Util

Namespace Shell

    ''' <summary>
    ''' Legge un collegamento di Windows (.lnk, tramite IShellLinkW) o un collegamento Internet (.url) e ne ricava una
    ''' voce di collegamenti.json (ProgramLink). I .lnk che non puntano a un percorso (app dello Store, collegamenti
    ''' "pubblicizzati" di Windows Installer, elementi del Pannello di controllo) vengono salvati interi, in base64.
    ''' </summary>
    Friend NotInheritable Class ShellLinkReader

        Private Sub New()
        End Sub

        ''' <summary>Risultato della lettura: la voce e, se serve, l'icona da salvare come personalizzata (da liberare).</summary>
        Public NotInheritable Class Result
            Public Property Program As ProgramLink
            Public Property Icon As Bitmap
        End Class

        ''' <summary>Legge il collegamento; null se il file non si legge.</summary>
        Public Shared Function Read(path As String) As Result
            Try
                If String.Equals(IO.Path.GetExtension(path), ".url", StringComparison.OrdinalIgnoreCase) Then Return ReadUrl(path)
                Return ReadLnk(path)
            Catch ex As Exception
                Log.Error($"Lettura del collegamento {path}", ex)
                Return Nothing
            End Try
        End Function

        ' ---------------------------------------------------------------- .lnk

        Private Const SLGP_RAWPATH As UInteger = &H4UI
        Private Const SLDF_HAS_DARWINID As UInteger = &H1000UI
        Private Const SW_SHOWMAXIMIZED As Integer = 3
        Private Const SW_SHOWMINIMIZED As Integer = 2
        Private Const SW_SHOWMINNOACTIVE As Integer = 7

        Private Shared Function ReadLnk(path As String) As Result
            Dim link = DirectCast(New CShellLink(), IShellLinkW)
            Try
                DirectCast(link, IPersistFile).Load(path, 0)
                Dim name = IO.Path.GetFileNameWithoutExtension(path)

                Dim sb As New StringBuilder(1024)
                link.GetPath(sb, sb.Capacity, IntPtr.Zero, SLGP_RAWPATH)
                Dim target = sb.ToString()
                Dim flags As UInteger = 0UI
                Dim dataList = TryCast(link, IShellLinkDataList)
                If dataList IsNot Nothing Then
                    Try
                        dataList.GetFlags(flags)
                    Catch
                        flags = 0UI
                    End Try
                End If

                If String.IsNullOrWhiteSpace(target) OrElse (flags And SLDF_HAS_DARWINID) <> 0UI Then
                    ' non convertibile: si salva il collegamento intero; icona quella che gli dà Windows
                    Return New Result With {
                        .Program = New ProgramLink With {.Name = name, .ShortcutData = Convert.ToBase64String(File.ReadAllBytes(path))},
                        .Icon = CopyOf(ShellItems.GetIcon(path, 256, overlay:=False))
                    }
                End If

                sb.Clear()
                link.GetArguments(sb, sb.Capacity)
                Dim args = sb.ToString()
                sb.Clear()
                link.GetWorkingDirectory(sb, sb.Capacity)
                Dim workDir = sb.ToString()
                Dim showCmd As Integer
                link.GetShowCmd(showCmd)
                sb.Clear()
                Dim iconIndex As Integer
                link.GetIconLocation(sb, sb.Capacity, iconIndex)
                Dim iconFile = sb.ToString()

                Dim icon As Bitmap = Nothing
                If Not String.IsNullOrWhiteSpace(iconFile) Then
                    Dim expanded = Environment.ExpandEnvironmentVariables(iconFile)
                    If File.Exists(expanded) Then icon = IconPicker.ExtractFrom(expanded, iconIndex)
                End If
                Return New Result With {
                    .Program = New ProgramLink With {
                        .Path = target,
                        .Arguments = args,
                        .WorkingDirectory = workDir,
                        .WindowStyle = If(showCmd = SW_SHOWMAXIMIZED, 2, If(showCmd = SW_SHOWMINIMIZED OrElse showCmd = SW_SHOWMINNOACTIVE, 1, 0)),
                        .Name = name
                    },
                    .Icon = icon
                }
            Finally
                Marshal.FinalReleaseComObject(link)
            End Try
        End Function

        ' ---------------------------------------------------------------- .url

        Private Shared Function ReadUrl(path As String) As Result
            Dim url As String = Nothing, iconFile As String = Nothing
            Dim iconIndex As Integer = 0
            Dim inSection As Boolean = False
            For Each raw In File.ReadAllLines(path)
                Dim line = raw.Trim()
                If line.StartsWith("[", StringComparison.Ordinal) Then
                    inSection = String.Equals(line, "[InternetShortcut]", StringComparison.OrdinalIgnoreCase)
                    Continue For
                End If
                If Not inSection Then Continue For
                Dim eq = line.IndexOf("="c)
                If eq <= 0 Then Continue For
                Dim key = line.Substring(0, eq).Trim()
                Dim value = line.Substring(eq + 1).Trim()
                If String.Equals(key, "URL", StringComparison.OrdinalIgnoreCase) Then url = value
                If String.Equals(key, "IconFile", StringComparison.OrdinalIgnoreCase) Then iconFile = value
                If String.Equals(key, "IconIndex", StringComparison.OrdinalIgnoreCase) Then Integer.TryParse(value, iconIndex)
            Next
            If String.IsNullOrWhiteSpace(url) Then Return Nothing
            Dim icon As Bitmap = Nothing
            If Not String.IsNullOrWhiteSpace(iconFile) AndAlso Not iconFile.Contains("://") Then
                Dim expanded = Environment.ExpandEnvironmentVariables(iconFile)
                If File.Exists(expanded) Then icon = IconPicker.ExtractFrom(expanded, iconIndex)
            End If
            ' altrimenti l'icona che Windows mostra per il file (es. quella del browser)
            If icon Is Nothing Then icon = CopyOf(ShellItems.GetIcon(path, 256, overlay:=False))
            Return New Result With {
                .Program = New ProgramLink With {.Path = url, .Name = IO.Path.GetFileNameWithoutExtension(path)},
                .Icon = icon
            }
        End Function

        ''' <summary>Copia di un'immagine della cache delle icone (che non va liberata da chi la riceve).</summary>
        Private Shared Function CopyOf(cached As Bitmap) As Bitmap
            Return If(cached Is Nothing, Nothing, New Bitmap(cached))
        End Function

        ' ---------------------------------------------------------------- Interop

        <ComImport, Guid("00021401-0000-0000-C000-000000000046")>
        Private Class CShellLink
        End Class

        <ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("000214F9-0000-0000-C000-000000000046")>
        Private Interface IShellLinkW
            Sub GetPath(<Out, MarshalAs(UnmanagedType.LPWStr)> pszFile As StringBuilder, cch As Integer, pfd As IntPtr, fFlags As UInteger)
            Sub GetIDList(ByRef ppidl As IntPtr)
            Sub SetIDList(pidl As IntPtr)
            Sub GetDescription(<Out, MarshalAs(UnmanagedType.LPWStr)> pszName As StringBuilder, cch As Integer)
            Sub SetDescription(<MarshalAs(UnmanagedType.LPWStr)> pszName As String)
            Sub GetWorkingDirectory(<Out, MarshalAs(UnmanagedType.LPWStr)> pszDir As StringBuilder, cch As Integer)
            Sub SetWorkingDirectory(<MarshalAs(UnmanagedType.LPWStr)> pszDir As String)
            Sub GetArguments(<Out, MarshalAs(UnmanagedType.LPWStr)> pszArgs As StringBuilder, cch As Integer)
            Sub SetArguments(<MarshalAs(UnmanagedType.LPWStr)> pszArgs As String)
            Sub GetHotkey(ByRef pwHotkey As UShort)
            Sub SetHotkey(wHotkey As UShort)
            Sub GetShowCmd(ByRef piShowCmd As Integer)
            Sub SetShowCmd(iShowCmd As Integer)
            Sub GetIconLocation(<Out, MarshalAs(UnmanagedType.LPWStr)> pszIconPath As StringBuilder, cch As Integer, ByRef piIcon As Integer)
            Sub SetIconLocation(<MarshalAs(UnmanagedType.LPWStr)> pszIconPath As String, iIcon As Integer)
            Sub SetRelativePath(<MarshalAs(UnmanagedType.LPWStr)> pszPathRel As String, dwReserved As UInteger)
            Sub Resolve(hwnd As IntPtr, fFlags As UInteger)
            Sub SetPath(<MarshalAs(UnmanagedType.LPWStr)> pszFile As String)
        End Interface

        <ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("45E2B4AE-B1C3-11D0-B92F-00A0C90312E1")>
        Private Interface IShellLinkDataList
            Sub AddDataBlock(pDataBlock As IntPtr)
            Sub CopyDataBlock(dwSig As UInteger, ByRef ppDataBlock As IntPtr)
            Sub RemoveDataBlock(dwSig As UInteger)
            Sub GetFlags(ByRef pdwFlags As UInteger)
            Sub SetFlags(dwFlags As UInteger)
        End Interface

    End Class

End Namespace
