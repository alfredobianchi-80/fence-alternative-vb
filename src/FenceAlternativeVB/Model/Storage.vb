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

        Public Shared Function LoadState() As AppState
            Try
                If File.Exists(AppPaths.StateFile) Then
                    Dim state = JsonSerializer.Deserialize(Of AppState)(File.ReadAllText(AppPaths.StateFile, Encoding.UTF8), Options)
                    If state IsNot Nothing Then Return Normalize(state)
                End If
            Catch ex As Exception
                Log.Error("Lettura di stato.json non riuscita, ne conservo una copia e riparto da zero", ex)
                TryBackupCorrupt(AppPaths.StateFile)
            End Try
            Return New AppState()
        End Function

        Public Shared Sub SaveState(state As AppState)
            WriteAtomic(AppPaths.StateFile, JsonSerializer.Serialize(state, Options))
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
            For Each old In LoadAutoSnapshots().Skip(keep)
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
