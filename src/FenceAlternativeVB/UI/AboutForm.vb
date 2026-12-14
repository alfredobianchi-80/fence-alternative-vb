Imports System
Imports System.IO
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports FenceAlternative.Localization
Imports FenceAlternative.Util

Namespace UI

    ''' <summary>Finestra "Informazioni": versione, data di compilazione, ambiente .NET, cartella dati.</summary>
    ''' <remarks>Controlli e disposizione in AboutForm.Designer.vb (modificabile con l'editor grafico).</remarks>
    Friend NotInheritable Class AboutForm

        Public Sub New()
            InitializeComponent()
            ApplyTexts()
            Icon = AppIcon.Get(SystemInformation.SmallIconSize)
            ' l'immagine alla risoluzione dello schermo; la dimensione del riquadro la adatta l'editor grafico (scala DPI)
            iconPictureBox.Image = AppIcon.Bitmap(LogicalToDeviceUnits(64))
            dataPathLabel.Text = AppPaths.DataDir
        End Sub

        ''' <summary>Testi nella lingua scelta (quelli nell'editor grafico sono solo di prova).</summary>
        Private Sub ApplyTexts()
            Dim vi = VersionInfo()
            Text = L.T("about.title")
            titleLabel.Text = Program.DisplayName
            versionLabel.Text = L.F("about.version", vi.Version)
            builtLabel.Visible = vi.Built.HasValue
            If vi.Built.HasValue Then builtLabel.Text = L.F("about.built", vi.Built.Value)
            runtimeLabel.Text = L.F("about.runtime", RuntimeInformation.FrameworkDescription)
            descriptionLabel.Text = L.T("about.description")
            dataFolderLabel.Text = L.T("about.dataFolder")
            openButton.Text = L.T("about.open")
            buttonOk.Text = L.T("common.ok")
        End Sub

        Private Sub openButton_Click(sender As Object, e As EventArgs) Handles openButton.Click
            Try
                Directory.CreateDirectory(AppPaths.DataDir)
                System.Diagnostics.Process.Start(New System.Diagnostics.ProcessStartInfo(AppPaths.DataDir) With {.UseShellExecute = True})
            Catch ex As Exception
                Log.Error("Apertura della cartella dati", ex)
            End Try
        End Sub

        ''' <summary>Versione (es. 0.11.3) e data di compilazione, ricavata da "0.11.3+aaaammgghhmm".</summary>
        Private Shared Function VersionInfo() As (Version As String, Built As DateTime?)
            Dim asm = GetType(AboutForm).Assembly
            Dim info = asm.GetCustomAttribute(Of AssemblyInformationalVersionAttribute)()?.InformationalVersion
            Dim v = asm.GetName().Version
            Dim version As String = If(v IsNot Nothing, $"{v.Major}.{v.Minor}.{v.Build}", "?")
            Dim built As DateTime? = Nothing
            If info IsNot Nothing Then
                Dim plus As Integer = info.IndexOf("+"c)
                If plus >= 0 Then
                    Dim tail = info.Substring(plus + 1)
                    Dim d As DateTime
                    If tail.Length >= 12 AndAlso DateTime.TryParseExact(tail.Substring(0, 12), "yyyyMMddHHmm",
                            System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, d) Then
                        built = d
                    End If
                Else
                    version = info
                End If
            End If
            Return (version, built)
        End Function

    End Class

End Namespace
