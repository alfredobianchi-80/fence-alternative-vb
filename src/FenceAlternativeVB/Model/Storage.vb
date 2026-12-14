Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Text.Json
Imports FenceAlternative.Util

Namespace Model

    ''' <summary>Lettura e scrittura di stato e istantanee in JSON.</summary>
    Friend NotInheritable Class Storage

        Private Sub New()
        End Sub

        Private Shared ReadOnly Options As New JsonSerializerOptions() With {
            .WriteIndented = True,
            .PropertyNameCaseInsensitive = True
        }

        ' ---------------------------------------------------------------- Stato in tre file
        '
        ' Dalla versione 0.8 i dati stanno in tre file della cartella dati:
        '   impostazioni.json  configurazione del programma (AppSettings)
        '   contenitori.json   disposizione (senza le voci dei collegamenti), file nascosti dal programma
        '   collegamenti.json  voci dei contenitori di collegamenti (LayoutData.Programs)
        ' In memoria resta un unico AppState. Ogni file viene riscritto solo se il suo contenuto è cambiato.
        ' Fino alla 0.7 c'era un solo stato.json: al primo avvio viene diviso e rinominato stato-0.7.json.

        ' ultimo contenuto scritto o letto di ogni file (per non riscrivere quelli che non cambiano)
        Private Shared _lastSettings As String
        Private Shared _lastFences As String
        Private Shared _lastLinks As String

        Public Shared Function LoadState() As AppState
            If Not File.Exists(AppPaths.FencesFile) AndAlso Not File.Exists(AppPaths.SettingsFile) AndAlso File.Exists(AppPaths.StateFile) Then
                Return MigrateLegacyState()
            End If
            Dim state As New AppState With {.Settings = LoadSettings()}
            Try
                If File.Exists(AppPaths.FencesFile) Then
                    Dim text = File.ReadAllText(AppPaths.FencesFile, Encoding.UTF8)
                    Dim fences = JsonSerializer.Deserialize(Of FencesFileData)(text, Options)
                    If fences IsNot Nothing Then
                        state.Current = If(fences.Current, New LayoutData())
                        state.HiddenByApp = If(fences.HiddenByApp, New List(Of String)())
                        state.ShowHiddenDisabledByApp = fences.ShowHiddenDisabledByApp
                    End If
                    _lastFences = text
                End If
            Catch ex As Exception
                Log.Error("Lettura di contenitori.json non riuscita, ne conservo una copia e riparto senza contenitori", ex)
                TryBackupCorrupt(AppPaths.FencesFile)
                _lastFences = Nothing
            End Try
            ' le voci dei collegamenti: se il file manca o è danneggiato gli elementi restano nei contenitori
            ' (mostrati come non disponibili), non vengono tolti
            Dim programs As New Dictionary(Of String, ProgramLink)(StringComparer.OrdinalIgnoreCase)
            Try
                If File.Exists(AppPaths.LinksFile) Then
                    Dim text = File.ReadAllText(AppPaths.LinksFile, Encoding.UTF8)
                    Dim links = JsonSerializer.Deserialize(Of LinksFileData)(text, Options)
                    If links?.Links IsNot Nothing Then
                        For Each kv In links.Links
                            If kv.Value IsNot Nothing Then programs(kv.Key) = kv.Value
                        Next
                    End If
                    _lastLinks = text
                End If
            Catch ex As Exception
                Log.Error("Lettura di collegamenti.json non riuscita, ne conservo una copia", ex)
                TryBackupCorrupt(AppPaths.LinksFile)
                _lastLinks = Nothing
            End Try
            state = Normalize(state)
            state.Current.Programs = programs
            Return state
        End Function

        ''' <summary>
        ''' Solo le impostazioni (es. la lingua, prima di avviare il programma): da impostazioni.json, oppure
        ''' dal vecchio stato.json se il passaggio ai tre file non è ancora avvenuto. Non scrive niente.
        ''' </summary>
        Public Shared Function LoadSettings() As AppSettings
            Try
                If File.Exists(AppPaths.SettingsFile) Then
                    Dim text = File.ReadAllText(AppPaths.SettingsFile, Encoding.UTF8)
                    Dim data = JsonSerializer.Deserialize(Of SettingsFileData)(text, Options)
                    _lastSettings = text
                    Return If(data?.Settings, New AppSettings())
                End If
                If File.Exists(AppPaths.StateFile) Then
                    Dim legacy = JsonSerializer.Deserialize(Of AppState)(File.ReadAllText(AppPaths.StateFile, Encoding.UTF8), Options)
                    Return If(legacy?.Settings, New AppSettings())
                End If
            Catch ex As Exception
                Log.Error("Lettura delle impostazioni non riuscita, uso quelle predefinite", ex)
                If File.Exists(AppPaths.SettingsFile) Then TryBackupCorrupt(AppPaths.SettingsFile)
                _lastSettings = Nothing
            End Try
            Return New AppSettings()
        End Function

        ''' <summary>Passaggio dalla 0.7: legge stato.json, scrive i tre file e lo rinomina stato-0.7.json.</summary>
        Private Shared Function MigrateLegacyState() As AppState
            Dim state As AppState = Nothing
            Try
                state = JsonSerializer.Deserialize(Of AppState)(File.ReadAllText(AppPaths.StateFile, Encoding.UTF8), Options)
            Catch ex As Exception
                Log.Error("Lettura di stato.json non riuscita, ne conservo una copia e riparto da zero", ex)
                TryBackupCorrupt(AppPaths.StateFile)
            End Try
            state = Normalize(If(state, New AppState()))
            Try
                SaveState(state)
                If File.Exists(AppPaths.StateFile) Then
                    Dim backup = AppPaths.LegacyStateBackupFile
                    If File.Exists(backup) Then backup = Path.Combine(AppPaths.DataDir, $"stato-0.7-{DateTime.Now:yyyyMMdd-HHmmss}.json")
                    File.Move(AppPaths.StateFile, backup)
                    Log.Info($"Dati divisi in impostazioni.json, contenitori.json e collegamenti.json; il vecchio stato.json è ora {Path.GetFileName(backup)}")
                End If
            Catch ex As Exception
                Log.Error("Passaggio ai tre file dei dati non riuscito (resta stato.json)", ex)
            End Try
            Return state
        End Function

        ''' <summary>
        ''' Salva lo stato nei tre file, riscrivendo solo quelli cambiati: prima i collegamenti, poi i contenitori
        ''' (che citano le voci dei collegamenti), infine le impostazioni.
        ''' </summary>
        Public Shared Sub SaveState(state As AppState)
            Dim layout = If(state.Current, New LayoutData())
            Dim links As New LinksFileData With {
                .Links = New Dictionary(Of String, ProgramLink)(If(layout.Programs, New Dictionary(Of String, ProgramLink)()), StringComparer.OrdinalIgnoreCase)
            }
            WriteIfChanged(AppPaths.LinksFile, JsonSerializer.Serialize(links, Options), _lastLinks)
            Dim withoutLinks As New LayoutData With {
                .Fences = layout.Fences,
                .Icons = layout.Icons,
                .CustomIcons = layout.CustomIcons,
                .CustomNames = layout.CustomNames,
                .Programs = New Dictionary(Of String, ProgramLink)(StringComparer.OrdinalIgnoreCase)
            }
            Dim fences As New FencesFileData With {
                .Current = withoutLinks,
                .HiddenByApp = If(state.HiddenByApp, New List(Of String)()),
                .ShowHiddenDisabledByApp = state.ShowHiddenDisabledByApp
            }
            WriteIfChanged(AppPaths.FencesFile, JsonSerializer.Serialize(fences, Options), _lastFences)
            SaveSettings(state.Settings)
        End Sub

        ''' <summary>Salva solo le impostazioni (impostazioni.json), se sono cambiate.</summary>
        Public Shared Sub SaveSettings(settings As AppSettings)
            Dim data As New SettingsFileData With {.Settings = If(settings, New AppSettings())}
            WriteIfChanged(AppPaths.SettingsFile, JsonSerializer.Serialize(data, Options), _lastSettings)
        End Sub

        Private Shared Sub WriteIfChanged(path As String, content As String, ByRef last As String)
            If last IsNot Nothing AndAlso String.Equals(last, content, StringComparison.Ordinal) AndAlso File.Exists(path) Then Return
            WriteAtomic(path, content)
            last = content
        End Sub

        ''' <summary>Elenco dei collegamenti predefiniti (elenco.json); vuoto se il file manca o non si legge.</summary>
        Public Shared Function LoadCatalog() As CatalogFileData
            Try
                If File.Exists(AppPaths.CatalogFile) Then
                    Dim data = JsonSerializer.Deserialize(Of CatalogFileData)(File.ReadAllText(AppPaths.CatalogFile, Encoding.UTF8), Options)
                    If data IsNot Nothing Then
                        data.Entries = If(data.Entries, New List(Of CatalogEntry)()).Where(Function(e) e IsNot Nothing).ToList()
                        For Each e In data.Entries
                            If String.IsNullOrEmpty(e.Id) Then e.Id = Guid.NewGuid().ToString("N")
                            If e.Link Is Nothing Then e.Link = New ProgramLink()
                            If e.Category Is Nothing Then e.Category = ""
                            If e.Description Is Nothing Then e.Description = ""
                            If e.IconPng Is Nothing Then e.IconPng = ""
                        Next
                        Return data
                    End If
                End If
            Catch ex As Exception
                Log.Error("Lettura di elenco.json non riuscita, ne conservo una copia", ex)
                TryBackupCorrupt(AppPaths.CatalogFile)
            End Try
            Return New CatalogFileData()
        End Function

        Public Shared Sub SaveCatalog(data As CatalogFileData)
            WriteAtomic(AppPaths.CatalogFile, JsonSerializer.Serialize(data, Options))
        End Sub

        ''' <summary>Scrive un elenco in un file scelto dall'utente ("Esporta…"), nello stesso formato di elenco.json.</summary>
        Public Shared Sub ExportCatalog(data As CatalogFileData, path As String)
            WriteAtomic(path, JsonSerializer.Serialize(data, Options))
        End Sub

        ''' <summary>
        ''' Legge un elenco scaricato (elenco di base). Errore se il testo non è JSON o non ha la proprietà Entries:
        ''' un file sbagliato non deve svuotare l'elenco locale.
        ''' </summary>
        Public Shared Function ParseCatalog(text As String) As CatalogFileData
            Using doc = JsonDocument.Parse(text)
                Dim hasEntries As Boolean = False
                If doc.RootElement.ValueKind = JsonValueKind.Object Then
                    For Each p In doc.RootElement.EnumerateObject()
                        If String.Equals(p.Name, "Entries", StringComparison.OrdinalIgnoreCase) AndAlso p.Value.ValueKind = JsonValueKind.Array Then hasEntries = True
                    Next
                End If
                If Not hasEntries Then Throw New InvalidDataException("Il file non è un elenco di collegamenti (manca Entries).")
            End Using
            Dim data = JsonSerializer.Deserialize(Of CatalogFileData)(text, Options)
            data.Entries = data.Entries.Where(Function(e) e IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(e.Id)).ToList()
            For Each e In data.Entries
                If e.Link Is Nothing Then e.Link = New ProgramLink()
                e.Link.SourceId = ""
                If e.Category Is Nothing Then e.Category = ""
                If e.Description Is Nothing Then e.Description = ""
                If e.IconPng Is Nothing Then e.IconPng = ""
            Next
            Return data
        End Function

        ''' <summary>Dimentica i contenuti ricordati (dopo un cambio di cartella dati i file vanno riscritti).</summary>
        Public Shared Sub ResetWriteCache()
            _lastSettings = Nothing
            _lastFences = Nothing
            _lastLinks = Nothing
        End Sub

        ''' <summary>Istantanee salvate dall'utente (con un nome), dalla più recente.</summary>
        Public Shared Function LoadSnapshots() As List(Of Snapshot)
            Return LoadFrom(AppPaths.SnapshotsDir, automatic:=False)
        End Function

        ''' <summary>Salvataggi automatici, dal più recente.</summary>
        Public Shared Function LoadAutoSnapshots() As List(Of Snapshot)
            Return LoadFrom(AppPaths.AutoSnapshotsDir, automatic:=True)
        End Function

        ''' <summary>Tutte le istantanee, manuali e automatiche, dalla più recente.</summary>
        Public Shared Function LoadAllSnapshots() As List(Of Snapshot)
            Return LoadSnapshots().Concat(LoadAutoSnapshots()).OrderByDescending(Function(s) s.Created).ToList()
        End Function

        Private Shared Function LoadFrom(dir As String, automatic As Boolean) As List(Of Snapshot)
            Dim list As New List(Of Snapshot)()
            If Not Directory.Exists(dir) Then Return list
            For Each file In Directory.GetFiles(dir, "*.json")
                Dim s = ReadSnapshot(file)
                If s Is Nothing Then Continue For
                s.IsAutomatic = automatic
                list.Add(s)
            Next
            Return list.OrderByDescending(Function(x) x.Created).ToList()
        End Function

        ''' <summary>
        ''' Salva un salvataggio automatico e cancella i più vecchi oltre il numero da conservare.
        ''' </summary>
        Public Shared Sub SaveAutoSnapshot(s As Snapshot, keep As Integer, Optional image As System.Drawing.Bitmap = Nothing)
            Directory.CreateDirectory(AppPaths.AutoSnapshotsDir)
            s.IsAutomatic = True
            If s.FilePath Is Nothing Then s.FilePath = UniquePath(AppPaths.AutoSnapshotsDir, $"auto-{s.Created:yyyyMMdd-HHmmss}")
            WriteAtomic(s.FilePath, JsonSerializer.Serialize(s, Options))
            SaveImage(s, image)
            PruneAutoSnapshots(keep)
        End Sub

        ''' <summary>Istantanea di base (file nella cartella Istantanee); null se non è impostata o non esiste più.</summary>
        Public Shared Function FindBaseSnapshot(fileName As String) As Snapshot
            If String.IsNullOrWhiteSpace(fileName) Then Return Nothing
            Dim file = Path.Combine(AppPaths.SnapshotsDir, Path.GetFileName(fileName))
            If Not IO.File.Exists(file) Then Return Nothing
            Return ReadSnapshot(file)
        End Function

        ' ---- Copia prima del ripristino ----

        ''' <summary>Nome del file della copia salvata prima di ogni ripristino, nella cartella dei salvataggi automatici.</summary>
        Public Const BeforeRestoreFileName As String = "prima-del-ripristino.json"

        ''' <summary>Nome usato fino alla 0.11.1, nella cartella delle istantanee manuali.</summary>
        Private Const LegacyBeforeRestoreFileName As String = "_automatica-prima-del-ripristino.json"

        ''' <summary>È la copia salvata prima dell'ultimo ripristino?</summary>
        Public Shared Function IsBeforeRestore(s As Snapshot) As Boolean
            Return s?.FilePath IsNot Nothing AndAlso String.Equals(Path.GetFileName(s.FilePath), BeforeRestoreFileName, StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>
        ''' Salva la copia prima del ripristino tra i salvataggi automatici, sempre nello stesso file (sovrascritto);
        ''' non viene cancellata dalla pulizia dei salvataggi automatici.
        ''' </summary>
        Public Shared Sub SaveBeforeRestoreSnapshot(s As Snapshot, Optional image As System.Drawing.Bitmap = Nothing)
            Directory.CreateDirectory(AppPaths.AutoSnapshotsDir)
            s.IsAutomatic = True
            s.FilePath = Path.Combine(AppPaths.AutoSnapshotsDir, BeforeRestoreFileName)
            WriteAtomic(s.FilePath, JsonSerializer.Serialize(s, Options))
            If image Is Nothing Then
                ' niente immagine nuova: non lasciare quella del ripristino precedente
                Try
                    If File.Exists(s.ImagePath) Then File.Delete(s.ImagePath)
                Catch ex As Exception
                    Log.Error($"Cancellazione dell'immagine {s.ImagePath}", ex)
                End Try
            Else
                SaveImage(s, image)
            End If
        End Sub

        ''' <summary>
        ''' Passaggio dalla 0.11.1: la copia prima del ripristino stava fra le istantanee manuali; viene spostata fra i
        ''' salvataggi automatici (se ce n'è già una, resta la più recente).
        ''' </summary>
        Public Shared Sub MigrateBeforeRestoreSnapshot()
            Try
                Dim oldJson = Path.Combine(AppPaths.SnapshotsDir, LegacyBeforeRestoreFileName)
                If Not File.Exists(oldJson) Then Return
                Dim oldJpg = Path.ChangeExtension(oldJson, ".jpg")
                Dim newJson = Path.Combine(AppPaths.AutoSnapshotsDir, BeforeRestoreFileName)
                Dim newJpg = Path.ChangeExtension(newJson, ".jpg")
                If File.Exists(newJson) AndAlso File.GetLastWriteTimeUtc(newJson) >= File.GetLastWriteTimeUtc(oldJson) Then
                    File.Delete(oldJson) ' quella nuova è più recente
                    If File.Exists(oldJpg) Then File.Delete(oldJpg)
                    Return
                End If
                Directory.CreateDirectory(AppPaths.AutoSnapshotsDir)
                File.Move(oldJson, newJson, overwrite:=True)
                If File.Exists(oldJpg) Then
                    File.Move(oldJpg, newJpg, overwrite:=True)
                ElseIf File.Exists(newJpg) Then
                    File.Delete(newJpg)
                End If
                Log.Info("Copia prima del ripristino spostata fra i salvataggi automatici")
            Catch ex As Exception
                Log.Error("Spostamento della copia prima del ripristino", ex)
            End Try
        End Sub

        ''' <summary>Salva l'immagine del desktop accanto all'istantanea (se c'è).</summary>
        Private Shared Sub SaveImage(s As Snapshot, image As System.Drawing.Bitmap)
            If image Is Nothing OrElse s.ImagePath Is Nothing Then Return
            Try
                FenceAlternative.Desktop.DesktopCapture.SaveJpeg(image, s.ImagePath)
            Catch ex As Exception
                Log.Error($"Salvataggio dell'immagine {s.ImagePath}", ex)
            End Try
        End Sub

        ''' <summary>Tiene solo i salvataggi automatici più recenti.</summary>
        Public Shared Sub PruneAutoSnapshots(keep As Integer)
            keep = Math.Clamp(keep, 1, 200)
            ' la copia prima del ripristino non conta e non si cancella: è una sola, sovrascritta a ogni ripristino
            For Each old In LoadAutoSnapshots().Where(Function(x) Not IsBeforeRestore(x)).Skip(keep)
                Try
                    DeleteSnapshot(old)
                Catch ex As Exception
                    Log.Error($"Cancellazione del salvataggio automatico {old.FilePath}", ex)
                End Try
            Next
        End Sub

        ''' <summary>
        ''' "Impronta" di una disposizione, per riconoscere due disposizioni identiche
        ''' (le icone vengono ordinate, così l'ordine interno del dizionario non conta).
        ''' </summary>
        Public Shared Function Fingerprint(layout As LayoutData) As String
            Return JsonSerializer.Serialize(New With {
                layout.Fences,
                .Icons = layout.Icons.OrderBy(Function(kv) kv.Key, StringComparer.OrdinalIgnoreCase) _
                                     .Select(Function(kv) New String() {kv.Key, kv.Value.Monitor, kv.Value.X.ToString(), kv.Value.Y.ToString()}),
                .CustomIcons = layout.CustomIcons.OrderBy(Function(kv) kv.Key, StringComparer.OrdinalIgnoreCase).Select(Function(kv) New String() {kv.Key, kv.Value}),
                .CustomNames = layout.CustomNames.OrderBy(Function(kv) kv.Key, StringComparer.OrdinalIgnoreCase).Select(Function(kv) New String() {kv.Key, kv.Value}),
                .Programs = If(layout.Programs, New Dictionary(Of String, ProgramLink)()).OrderBy(Function(kv) kv.Key, StringComparer.OrdinalIgnoreCase) _
                                .Select(Function(kv) New String() {kv.Key, kv.Value.Path, kv.Value.Arguments, kv.Value.WorkingDirectory, kv.Value.WindowStyle.ToString(), kv.Value.Name})
            })
        End Function

        Public Shared Function ReadSnapshot(file As String) As Snapshot
            Try
                Dim s = JsonSerializer.Deserialize(Of Snapshot)(IO.File.ReadAllText(file, Encoding.UTF8), Options)
                If s Is Nothing OrElse s.Layout Is Nothing Then Return Nothing
                s.Layout = Normalize(s.Layout)
                s.FilePath = file
                If String.IsNullOrWhiteSpace(s.Name) Then s.Name = Path.GetFileNameWithoutExtension(file)
                Return s
            Catch ex As Exception
                Log.Error($"Istantanea non leggibile: {file}", ex)
                Return Nothing
            End Try
        End Function

        ''' <summary>Salva l'istantanea nella cartella Istantanee (nuovo file se non ne ha già uno).</summary>
        ''' <param name="image">Immagine del desktop da salvare accanto (null = lascia quella che c'è).</param>
        Public Shared Sub SaveSnapshot(s As Snapshot, Optional image As System.Drawing.Bitmap = Nothing)
            Directory.CreateDirectory(AppPaths.SnapshotsDir)
            If s.FilePath Is Nothing Then s.FilePath = UniquePath(AppPaths.SnapshotsDir, SafeFileName(s.Name))
            WriteAtomic(s.FilePath, JsonSerializer.Serialize(s, Options))
            SaveImage(s, image)
        End Sub

        ''' <summary>Esporta il file dell'istantanea e, se c'è, l'immagine con lo stesso nome (.jpg).</summary>
        Public Shared Sub ExportSnapshot(s As Snapshot, destination As String)
            WriteAtomic(destination, JsonSerializer.Serialize(s, Options))
            If s.ImagePath IsNot Nothing AndAlso File.Exists(s.ImagePath) Then
                File.Copy(s.ImagePath, Path.ChangeExtension(destination, ".jpg"), overwrite:=True)
            End If
        End Sub

        ''' <summary>Importa un'istantanea (e la sua immagine .jpg, se si trova accanto). False se il file non è valido.</summary>
        Public Shared Function ImportSnapshot(file As String) As Boolean
            Dim s = ReadSnapshot(file)
            If s Is Nothing Then Return False
            s.FilePath = Nothing ' copia nella cartella delle istantanee
            SaveSnapshot(s)
            Dim image = Path.ChangeExtension(file, ".jpg")
            Try
                If IO.File.Exists(image) AndAlso s.ImagePath IsNot Nothing Then IO.File.Copy(image, s.ImagePath, overwrite:=True)
            Catch ex As Exception
                Log.Error($"Importazione dell'immagine {image}", ex)
            End Try
            Return True
        End Function

        ''' <summary>Elimina il file dell'istantanea e la sua immagine.</summary>
        Public Shared Sub DeleteSnapshot(s As Snapshot)
            If s.FilePath IsNot Nothing AndAlso File.Exists(s.FilePath) Then File.Delete(s.FilePath)
            If s.ImagePath IsNot Nothing AndAlso File.Exists(s.ImagePath) Then File.Delete(s.ImagePath)
        End Sub

        Private Shared Function Normalize(s As AppState) As AppState
            If s.Settings Is Nothing Then s.Settings = New AppSettings()
            If s.HiddenByApp Is Nothing Then s.HiddenByApp = New List(Of String)()
            s.Current = Normalize(If(s.Current, New LayoutData()))
            Return s
        End Function

        Private Shared Function Normalize(l As LayoutData) As LayoutData
            If l.Fences Is Nothing Then l.Fences = New List(Of FenceData)()
            l.Icons = New Dictionary(Of String, IconPosition)(If(l.Icons, New Dictionary(Of String, IconPosition)()), StringComparer.OrdinalIgnoreCase)
            l.CustomIcons = New Dictionary(Of String, String)(If(l.CustomIcons, New Dictionary(Of String, String)()), StringComparer.OrdinalIgnoreCase)
            l.CustomNames = New Dictionary(Of String, String)(If(l.CustomNames, New Dictionary(Of String, String)()), StringComparer.OrdinalIgnoreCase)
            l.Programs = New Dictionary(Of String, ProgramLink)(If(l.Programs, New Dictionary(Of String, ProgramLink)()), StringComparer.OrdinalIgnoreCase)
            For Each f In l.Fences
                If f.Items Is Nothing Then f.Items = New List(Of String)()
                If f.Bounds Is Nothing Then f.Bounds = New RectData()
                If f.Title Is Nothing Then f.Title = "Contenitore"
                If f.Monitor Is Nothing Then f.Monitor = ""
                f.Opacity = Math.Clamp(f.Opacity, 0.05, 1.0)
            Next
            Return l
        End Function

        Private Shared Sub WriteAtomic(path As String, content As String)
            Dim dir = IO.Path.GetDirectoryName(path)
            If Not String.IsNullOrEmpty(dir) Then Directory.CreateDirectory(dir)
            Dim tmp = path & ".tmp"
            File.WriteAllText(tmp, content, New UTF8Encoding(False))
            If File.Exists(path) Then
                File.Replace(tmp, path, Nothing)
            Else
                File.Move(tmp, path)
            End If
        End Sub

        Private Shared Sub TryBackupCorrupt(path As String)
            Try
                File.Copy(path, path & $".danneggiato-{DateTime.Now:yyyyMMdd-HHmmss}", True)
            Catch
            End Try
        End Sub

        Private Shared Function SafeFileName(name As String) As String
            Dim invalid = Path.GetInvalidFileNameChars()
            Dim clean = New String(name.Select(Function(c) If(invalid.Contains(c), "_"c, c)).ToArray()).Trim()
            Return If(String.IsNullOrEmpty(clean), "istantanea", clean)
        End Function

        Private Shared Function UniquePath(dir As String, baseName As String) As String
            Dim result = Path.Combine(dir, baseName & ".json")
            Dim i As Integer = 2
            While File.Exists(result)
                result = Path.Combine(dir, $"{baseName} ({i}).json")
                i += 1
            End While
            Return result
        End Function

    End Class

End Namespace
