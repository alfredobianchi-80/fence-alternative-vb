Imports System
Imports System.IO
Imports System.Linq

Namespace Util

    ''' <summary>Scelta quando la cartella di destinazione contiene già dei dati.</summary>
    Friend Enum DataConflictChoice
        ''' <summary>I dati attuali vincono: quelli già presenti vanno in una sottocartella "Backup …".</summary>
        ReplaceExisting

        ''' <summary>Si usano i dati già presenti: quelli attuali vanno in "Backup …" e il programma si riavvia.</summary>
        UseExisting

        Cancel
    End Enum

    Friend Enum DataMoveResult
        Unchanged
        Moved
        MovedNeedsRestart
        Cancelled
        NotWritable
        Failed
    End Enum

    ''' <summary>
    ''' Cartella dati in %AppData% oppure "portatile" (Dati accanto all'exe), con lo spostamento dei file
    ''' da una all'altra. La modalità si riconosce dalla presenza della cartella Dati: per questo, tornando
    ''' ad %AppData%, la cartella Dati viene rimossa.
    ''' </summary>
    Friend NotInheritable Class DataFolder

        Private Sub New()
        End Sub

        Private Const BackupPrefix As String = "Backup "

        ''' <summary>La cartella contiene dati del programma (stato o istantanee)?</summary>
        Public Shared Function HasData(dir As String) As Boolean
            Return Directory.Exists(dir) AndAlso
                (File.Exists(Path.Combine(dir, "stato.json")) OrElse File.Exists(Path.Combine(dir, "contenitori.json")) OrElse
                 File.Exists(Path.Combine(dir, "impostazioni.json")) OrElse File.Exists(Path.Combine(dir, "elenco.json")) OrElse
                 (Directory.Exists(Path.Combine(dir, "Istantanee")) AndAlso Directory.EnumerateFileSystemEntries(Path.Combine(dir, "Istantanee")).Any()))
        End Function

        ''' <summary>Si può scrivere nella cartella? Se la crea solo per la prova e non va, la toglie di nuovo.</summary>
        Public Shared Function CanWrite(dir As String) As Boolean
            Dim existed As Boolean = Directory.Exists(dir)
            Try
                Directory.CreateDirectory(dir)
                Dim probe = Path.Combine(dir, ".prova-scrittura-" & Guid.NewGuid().ToString("N"))
                File.WriteAllText(probe, "ok")
                File.Delete(probe)
                Return True
            Catch ex As Exception
                Log.Info($"Cartella non scrivibile: {dir} ({ex.GetType().Name}: {ex.Message})")
                If Not existed Then
                    Try
                        Directory.Delete(dir, recursive:=False)
                    Catch
                        ' niente da fare
                    End Try
                End If
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Passa alla cartella dati portatile (true) o a quella in %AppData% (false), spostando i file.
        ''' Lo stato va salvato prima di chiamarlo.
        ''' </summary>
        Public Shared Function Switch(portable As Boolean, askConflict As Func(Of String, DataConflictChoice)) As DataMoveResult
            Dim source = Path.GetFullPath(AppPaths.DataDir)
            Dim target = Path.GetFullPath(If(portable, AppPaths.PortableDataDir, AppPaths.RoamingDataDir))
            If String.Equals(source, target, StringComparison.OrdinalIgnoreCase) Then Return DataMoveResult.Unchanged

            Dim conflict As Boolean = HasData(target)
            Dim choice = If(conflict, askConflict(target), DataConflictChoice.ReplaceExisting)
            If choice = DataConflictChoice.Cancel Then Return DataMoveResult.Cancelled
            If Not CanWrite(target) Then Return DataMoveResult.NotWritable

            Dim backup = Path.Combine(target, BackupPrefix & DateTime.Now.ToString("yyyyMMdd-HHmmss"))
            Try
                SyncLock Log.Gate
                    If choice = DataConflictChoice.ReplaceExisting Then
                        If conflict Then MoveContents(target, backup, skipBackups:=True)
                        MoveContents(source, target, skipBackups:=False)
                    Else
                        MoveContents(source, backup, skipBackups:=False)
                    End If
                    RemoveOldFolder(source)
                    AppPaths.SetDataDir(target)
                End SyncLock
                Log.Info($"Cartella dati spostata: {source} → {target} ({choice})")
                Return If(choice = DataConflictChoice.UseExisting, DataMoveResult.MovedNeedsRestart, DataMoveResult.Moved)
            Catch ex As Exception
                Log.Error($"Spostamento della cartella dati da {source} a {target}", ex)
                Return DataMoveResult.Failed
            End Try
        End Function

        Private Shared Sub MoveContents(from As String, [to] As String, skipBackups As Boolean)
            If Not Directory.Exists(from) Then Return
            Directory.CreateDirectory([to])
            For Each entry In Directory.GetFileSystemEntries(from)
                Dim name = Path.GetFileName(entry)
                If skipBackups AndAlso name.StartsWith(BackupPrefix, StringComparison.OrdinalIgnoreCase) Then Continue For
                If String.Equals(Path.GetFullPath(entry), Path.GetFullPath([to]), StringComparison.OrdinalIgnoreCase) Then Continue For
                Dim dest = Unique(Path.Combine([to], name))
                If Directory.Exists(entry) Then
                    MoveDirectory(entry, dest)
                Else
                    MoveFile(entry, dest)
                End If
            Next
        End Sub

        Private Shared Sub MoveFile(from As String, [to] As String)
            Try
                File.Move(from, [to])
            Catch ex As IOException
                ' dischi diversi o file in uso: copia e poi cancella
                File.Copy(from, [to], overwrite:=False)
                File.Delete(from)
            End Try
        End Sub

        Private Shared Sub MoveDirectory(from As String, [to] As String)
            Try
                Directory.Move(from, [to])
            Catch ex As IOException
                Directory.CreateDirectory([to])
                For Each f In Directory.GetFiles(from)
                    MoveFile(f, Path.Combine([to], Path.GetFileName(f)))
                Next
                For Each d In Directory.GetDirectories(from)
                    MoveDirectory(d, Path.Combine([to], Path.GetFileName(d)))
                Next
                Directory.Delete(from, recursive:=False)
            End Try
        End Sub

        Private Shared Function Unique(path As String) As String
            If Not File.Exists(path) AndAlso Not Directory.Exists(path) Then Return path
            Dim dir = IO.Path.GetDirectoryName(path)
            Dim name = IO.Path.GetFileNameWithoutExtension(path)
            Dim ext = IO.Path.GetExtension(path)
            Dim i As Integer = 2
            Do
                Dim p = IO.Path.Combine(dir, $"{name} ({i}){ext}")
                If Not File.Exists(p) AndAlso Not Directory.Exists(p) Then Return p
                i += 1
            Loop
        End Function

        ''' <summary>
        ''' Toglie la cartella lasciata vuota. Se è la cartella portatile e non si riesce a toglierla
        ''' (file rimasti), la rinomina: altrimenti al prossimo avvio verrebbe di nuovo usata.
        ''' </summary>
        Private Shared Sub RemoveOldFolder(dir As String)
            If Not Directory.Exists(dir) Then Return
            Try
                If Not Directory.EnumerateFileSystemEntries(dir).Any() Then
                    Directory.Delete(dir, recursive:=False)
                    Return
                End If
            Catch ex As Exception
                Log.Error($"Rimozione della vecchia cartella dati {dir}", ex)
            End Try
            If String.Equals(Path.GetFullPath(dir), Path.GetFullPath(AppPaths.PortableDataDir), StringComparison.OrdinalIgnoreCase) Then
                Dim renamed = Unique(dir & " (non più usata " & DateTime.Now.ToString("yyyyMMdd-HHmmss") & ")")
                Directory.Move(dir, renamed)
                Log.Info($"Vecchia cartella Dati rinominata in {renamed}")
            End If
        End Sub

    End Class

End Namespace
