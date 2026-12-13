Imports System
Imports System.IO

Namespace Util

    ''' <summary>Registro diagnostico semplice: registro.log nella cartella dati.</summary>
    Friend NotInheritable Class Log

        Private Sub New()
        End Sub

        ''' <summary>Blocco del registro: chi sposta la cartella dati lo tiene per non scrivere a metà spostamento.</summary>
        Friend Shared ReadOnly Gate As New Object()
        Private Const MaxBytes As Long = 1_000_000

        Public Shared ReadOnly Property FilePath As String
            Get
                Return Path.Combine(AppPaths.DataDir, "registro.log")
            End Get
        End Property

        Public Shared Sub Info(message As String)
            Write("INFO", message)
        End Sub

        Public Shared Sub [Error](message As String, Optional ex As Exception = Nothing)
            Write("ERRORE", If(ex Is Nothing, message, $"{message}: {ex.GetType().Name}: {ex.Message}"))
        End Sub

        Private Shared Sub Write(level As String, message As String)
            Try
                SyncLock Gate
                    Directory.CreateDirectory(AppPaths.DataDir)
                    Dim fi As New FileInfo(FilePath)
                    If fi.Exists AndAlso fi.Length > MaxBytes Then
                        Dim old = FilePath & ".1"
                        If File.Exists(old) Then File.Delete(old)
                        File.Move(FilePath, old)
                    End If
                    File.AppendAllText(FilePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}{Environment.NewLine}")
                End SyncLock
            Catch
                ' il registro non deve mai bloccare il programma
            End Try
        End Sub

    End Class

    Friend NotInheritable Class AppPaths

        Private Sub New()
        End Sub

        ''' <summary>Cartella dati normale: %AppData%\FenceAlternativeVB.</summary>
        Public Shared ReadOnly Property RoamingDataDir As String =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FenceAlternativeVB")

        ''' <summary>Cartella dati "portatile": Dati accanto all'exe. Se esiste, viene usata al posto di quella normale.</summary>
        Public Shared ReadOnly Property PortableDataDir As String = Path.Combine(AppContext.BaseDirectory, "Dati")

        Private Shared _dataDir As String = If(Directory.Exists(PortableDataDir), PortableDataDir, RoamingDataDir)

        Public Shared Property DataDir As String
            Get
                Return _dataDir
            End Get
            Private Set(value As String)
                _dataDir = value
            End Set
        End Property

        Public Shared ReadOnly Property IsPortable As Boolean
            Get
                Return String.Equals(Path.GetFullPath(DataDir), Path.GetFullPath(PortableDataDir), StringComparison.OrdinalIgnoreCase)
            End Get
        End Property

        ''' <summary>Cambia la cartella dati in uso (dopo che i file sono stati spostati).</summary>
        Public Shared Sub SetDataDir(dir As String)
            DataDir = dir
            Model.Storage.ResetWriteCache() ' i file della nuova cartella vanno riscritti al prossimo salvataggio
        End Sub

        ''' <summary>File unico dei dati fino alla versione 0.7 (letto solo per il passaggio ai tre file).</summary>
        Public Shared ReadOnly Property StateFile As String
            Get
                Return Path.Combine(DataDir, "stato.json")
            End Get
        End Property

        ''' <summary>Copia del vecchio stato.json lasciata dopo il passaggio ai tre file.</summary>
        Public Shared ReadOnly Property LegacyStateBackupFile As String
            Get
                Return Path.Combine(DataDir, "stato-0.7.json")
            End Get
        End Property

        ''' <summary>Configurazione del programma (impostazioni).</summary>
        Public Shared ReadOnly Property SettingsFile As String
            Get
                Return Path.Combine(DataDir, "impostazioni.json")
            End Get
        End Property

        ''' <summary>Contenitori, posizioni delle icone, nomi e icone personalizzati, file nascosti dal programma.</summary>
        Public Shared ReadOnly Property FencesFile As String
            Get
                Return Path.Combine(DataDir, "contenitori.json")
            End Get
        End Property

        ''' <summary>Elenco dei collegamenti predefiniti ("Nuovo collegamento da elenco…").</summary>
        Public Shared ReadOnly Property CatalogFile As String
            Get
                Return Path.Combine(DataDir, "elenco.json")
            End Get
        End Property

        ''' <summary>Voci dei contenitori di collegamenti (programmi, collegamenti convertiti).</summary>
        Public Shared ReadOnly Property LinksFile As String
            Get
                Return Path.Combine(DataDir, "collegamenti.json")
            End Get
        End Property

        Public Shared ReadOnly Property SnapshotsDir As String
            Get
                Return Path.Combine(DataDir, "Istantanee")
            End Get
        End Property

        Public Shared ReadOnly Property AutoSnapshotsDir As String
            Get
                Return Path.Combine(SnapshotsDir, "Automatiche")
            End Get
        End Property

        Public Shared ReadOnly Property IconsDir As String
            Get
                Return Path.Combine(DataDir, "Icone")
            End Get
        End Property

        ''' <summary>Copie dei collegamenti (.lnk, .url) messi nei contenitori di collegamenti.</summary>
        Public Shared ReadOnly Property LinksDir As String
            Get
                Return Path.Combine(DataDir, LinksDirName)
            End Get
        End Property

        Public Const LinksDirName As String = "Collegamenti"

    End Class

End Namespace
