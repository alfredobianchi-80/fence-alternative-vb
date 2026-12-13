Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.IO
Imports System.Threading.Tasks
Imports FenceAlternative.Model
Imports System.Linq
Imports FenceAlternative.Util

Namespace Fences

    ''' <summary>
    ''' Funzioni per gli elementi dei contenitori di collegamenti: voci di collegamenti.json (programmi, indirizzi,
    ''' collegamenti salvati interi), copie .lnk/.url della cartella Collegamenti (fino alla 0.7, ora convertite in voci),
    ''' riconoscimento dei percorsi di rete, nome da mostrare senza accedere al file.
    ''' </summary>
    Friend NotInheritable Class LinkItems

        Private Sub New()
        End Sub

        ''' <summary>Prefisso degli identificatori dei programmi (ProgramLink) negli elementi dei contenitori.</summary>
        Public Const ProgramPrefix As String = "programma:"

        ''' <summary>Elemento che è una voce di collegamenti.json, non un percorso.</summary>
        Public Shared Function IsProgram(item As String) As Boolean
            Return item IsNot Nothing AndAlso item.StartsWith(ProgramPrefix, StringComparison.OrdinalIgnoreCase)
        End Function

        Public Shared Function NewProgramId() As String
            Return ProgramPrefix & Guid.NewGuid().ToString("N")
        End Function

        ''' <summary>Indirizzo Internet o altro URI non di file (https://…, mailto:…), non un percorso.</summary>
        Public Shared Function IsUrl(path As String) As Boolean
            If String.IsNullOrWhiteSpace(path) Then Return False
            Dim u As Uri = Nothing
            Return Uri.TryCreate(path.Trim(), UriKind.Absolute, u) AndAlso Not u.IsFile AndAlso u.Scheme.Length > 1
        End Function

        ''' <summary>
        ''' Voce che non corrisponde a un file da verificare (indirizzo Internet o collegamento salvato intero):
        ''' è sempre considerata disponibile.
        ''' </summary>
        Public Shared Function IsAlwaysAvailable(pl As ProgramLink) As Boolean
            Return pl IsNot Nothing AndAlso (Not String.IsNullOrEmpty(pl.ShortcutData) OrElse IsUrl(pl.Path))
        End Function

        ' cartella temporanea per i collegamenti salvati interi, ricreati al momento dell'avvio
        Private Shared ReadOnly Property TempDir As String
            Get
                Return IO.Path.Combine(IO.Path.GetTempPath(), "FenceAlternativeVB-collegamenti")
            End Get
        End Property

        ''' <summary>Ricrea il collegamento salvato in una cartella temporanea, lo apre e lo cancella dopo un minuto.</summary>
        Public Shared Sub LaunchStoredShortcut(pl As ProgramLink)
            Directory.CreateDirectory(TempDir)
            Dim file = IO.Path.Combine(TempDir, Guid.NewGuid().ToString("N") & ".lnk")
            IO.File.WriteAllBytes(file, Convert.FromBase64String(pl.ShortcutData))
            Process.Start(New ProcessStartInfo(file) With {.UseShellExecute = True})?.Dispose()
            Task.Delay(60000).ContinueWith(Sub(t)
                                                Try
                                                    IO.File.Delete(file)
                                                Catch
                                                End Try
                                            End Sub, TaskScheduler.Default)
        End Sub

        ''' <summary>All'avvio: cancella i collegamenti temporanei rimasti (es. programma chiuso prima della pulizia).</summary>
        Public Shared Sub CleanupTemp()
            Try
                If Not Directory.Exists(TempDir) Then Return
                For Each file In Directory.GetFiles(TempDir, "*.lnk")
                    Try
                        IO.File.Delete(file)
                    Catch
                    End Try
                Next
            Catch ex As Exception
                Log.Error("Pulizia dei collegamenti temporanei", ex)
            End Try
        End Sub

        ''' <summary>File di collegamento di Windows (.lnk) o collegamento Internet (.url).</summary>
        Public Shared Function IsShortcutFile(path As String) As Boolean
            Dim ext = IO.Path.GetExtension(path)
            Return String.Equals(ext, ".lnk", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(ext, ".url", StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>Il percorso è una copia nella cartella Collegamenti dei dati?</summary>
        Public Shared Function IsStoredCopy(path As String) As Boolean
            Return String.Equals(IO.Path.GetDirectoryName(path)?.TrimEnd("\"c), AppPaths.LinksDir.TrimEnd("\"c), StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>
        ''' Copia salvata con un'altra cartella dati (es. dopo il passaggio alla modalità portatile o una copia
        ''' del programma su un altro PC): se nella cartella Collegamenti attuale c'è un file con lo stesso nome,
        ''' restituisce quello; altrimenti il percorso com'è.
        ''' </summary>
        Public Shared Function Remap(path As String) As String
            If IsProgram(path) Then Return path
            Try
                Dim dir = IO.Path.GetDirectoryName(path)
                If dir Is Nothing OrElse IsStoredCopy(path) Then Return path
                If Not String.Equals(IO.Path.GetFileName(dir.TrimEnd("\"c)), AppPaths.LinksDirName, StringComparison.OrdinalIgnoreCase) Then Return path
                If Not IsNetworkPath(path) AndAlso File.Exists(path) Then Return path
                Dim local = IO.Path.Combine(AppPaths.LinksDir, IO.Path.GetFileName(path))
                Return If(File.Exists(local), local, path)
            Catch
                Return path
            End Try
        End Function

        ''' <summary>
        ''' Percorso di rete (\\server\… oppure unità di rete): verificarlo può richiedere molti secondi
        ''' se la rete non risponde, quindi va fatto fuori dal thread dell'interfaccia.
        ''' </summary>
        Public Shared Function IsNetworkPath(path As String) As Boolean
            If String.IsNullOrEmpty(path) Then Return False
            If path.StartsWith("\\", StringComparison.Ordinal) Then Return True
            Try
                Dim root = IO.Path.GetPathRoot(path)
                If String.IsNullOrEmpty(root) Then Return False
                Dim t = New DriveInfo(root).DriveType
                Return t = DriveType.Network OrElse t = DriveType.NoRootDirectory OrElse t = DriveType.Unknown
            Catch
                Return True
            End Try
        End Function

        ''' <summary>Nome da mostrare senza accedere al file (elementi non raggiungibili o non ancora verificati).</summary>
        Public Shared Function FallbackName(path As String) As String
            Dim trimmed = path.TrimEnd("\"c)
            Dim name = If(IsShortcutFile(trimmed), IO.Path.GetFileNameWithoutExtension(trimmed), IO.Path.GetFileName(trimmed))
            Return If(String.IsNullOrEmpty(name), trimmed, name)
        End Function

        ''' <summary>
        ''' All'avvio: cancella dalla cartella Collegamenti le copie che non usa più nessuno
        ''' (né la disposizione corrente né le istantanee).
        ''' </summary>
        Public Shared Sub Cleanup(used As IEnumerable(Of String))
            Try
                If Not Directory.Exists(AppPaths.LinksDir) Then Return
                Dim keep As New HashSet(Of String)(used.Select(Function(p) IO.Path.GetFileName(p)), StringComparer.OrdinalIgnoreCase)
                For Each file In Directory.GetFiles(AppPaths.LinksDir)
                    If keep.Contains(IO.Path.GetFileName(file)) Then Continue For
                    Try
                        IO.File.Delete(file)
                    Catch ex As Exception
                        Log.Error($"Eliminazione della copia non usata {file}", ex)
                    End Try
                Next
            Catch ex As Exception
                Log.Error("Pulizia della cartella Collegamenti", ex)
            End Try
        End Sub

    End Class

End Namespace
