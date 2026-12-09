Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports FenceAlternative.Native
Imports FenceAlternative.Util

Namespace Shell

    ''' <summary>Operazioni sui file: attributo "nascosto", cestino, sposta/copia sul desktop, rinomina.</summary>
    Friend NotInheritable Class FileOps

        Private Sub New()
        End Sub

        Public Shared Function IsHidden(path As String) As Boolean
            Try
                Return (File.GetAttributes(path) And FileAttributes.Hidden) <> 0
            Catch
                Return False
            End Try
        End Function

        ''' <summary>Imposta o toglie l'attributo "nascosto". Restituisce false se non è possibile.</summary>
        Public Shared Function SetHidden(path As String, hidden As Boolean) As Boolean
            Try
                Dim attrs = File.GetAttributes(path)
                Dim nextAttrs = If(hidden, attrs Or FileAttributes.Hidden, attrs And Not FileAttributes.Hidden)
                If nextAttrs <> attrs Then File.SetAttributes(path, nextAttrs)
                Return True
            Catch ex As Exception
                Log.Error($"Attributo nascosto non modificabile su {path}", ex)
                Return False
            End Try
        End Function

        ''' <summary>Sposta nel Cestino (con la conferma e l'annullamento di Windows).</summary>
        Public Shared Sub Recycle(owner As IntPtr, paths As IReadOnlyList(Of String))
            If paths.Count = 0 Then Return
            Dim op As New SHFILEOPSTRUCT With {
                .hwnd = owner,
                .wFunc = ShellNative.FO_DELETE,
                .pFrom = String.Join(ControlChars.NullChar, paths) & ControlChars.NullChar & ControlChars.NullChar,
                .fFlags = ShellNative.FOF_ALLOWUNDO Or ShellNative.FOF_WANTNUKEWARNING
            }
            Dim r As Integer = ShellNative.SHFileOperation(op)
            If r <> 0 Then Log.Info($"Eliminazione: codice {r}")
        End Sub

        ''' <summary>
        ''' Sposta o copia i file sul desktop dell'utente (con le finestre di Windows per i conflitti).
        ''' Restituisce i percorsi sul desktop che esistono al termine.
        ''' </summary>
        Public Shared Function BringToDesktop(owner As IntPtr, paths As IReadOnlyList(Of String), move As Boolean) As List(Of String)
            Dim result As New List(Of String)()
            If paths.Count = 0 Then Return result
            Dim op As New SHFILEOPSTRUCT With {
                .hwnd = owner,
                .wFunc = If(move, ShellNative.FO_MOVE, ShellNative.FO_COPY),
                .pFrom = String.Join(ControlChars.NullChar, paths) & ControlChars.NullChar & ControlChars.NullChar,
                .pTo = DesktopFolders.UserDesktop & ControlChars.NullChar & ControlChars.NullChar,
                .fFlags = ShellNative.FOF_ALLOWUNDO
            }
            Dim r As Integer = ShellNative.SHFileOperation(op)
            If r <> 0 Then Log.Info($"Copia/spostamento sul desktop: codice {r}")
            For Each p In paths
                Dim dest = Path.Combine(DesktopFolders.UserDesktop, Path.GetFileName(Path.TrimEndingDirectorySeparator(p)))
                If ShellItems.Exists(dest) Then result.Add(dest)
            Next
            Return result
        End Function

        ''' <summary>Rinomina come Esplora risorse (l'estensione nascosta resta invariata). Restituisce il nuovo percorso.</summary>
        Public Shared Function Rename(owner As IntPtr, path As String, newName As String) As String
            Dim before = SnapshotDir()
            Dim ok As Boolean = ShellItems.WithChildren({path}, Function(folder, children)
                                                                    Dim newPidl As IntPtr
                                                                    Dim hr As Integer = folder.SetNameOf(owner, children(0), newName, ShellNative.SHGDN_INFOLDER Or ShellNative.SHGDN_FOREDITING, newPidl)
                                                                    If newPidl <> IntPtr.Zero Then Marshal.FreeCoTaskMem(newPidl)
                                                                    If hr <> 0 Then Log.Info($"Rinomina: codice 0x{hr:X}")
                                                                    Return hr = 0
                                                                End Function)
            If Not ok OrElse ShellItems.Exists(path) Then Return Nothing
            ' il nuovo nome è l'unico elemento comparso nella cartella
            Dim added = SnapshotDir().Except(before, StringComparer.OrdinalIgnoreCase).ToList()
            Return If(added.Count = 1, added(0), Nothing)
        End Function

        Private Shared Function SnapshotDir() As HashSet(Of String)
            Try
                Return New HashSet(Of String)(Directory.EnumerateFileSystemEntries(DesktopFolders.UserDesktop), StringComparer.OrdinalIgnoreCase)
            Catch
                Return New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            End Try
        End Function

    End Class

End Namespace
