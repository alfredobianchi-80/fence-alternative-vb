Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text.RegularExpressions
Imports Microsoft.Win32

Namespace Util

    ''' <summary>
    ''' Icona dell'area di notifica sempre visibile accanto all'orologio.
    ''' Windows non offre un'API ufficiale: su Windows 11 (22H2+) ogni icona ha una voce in
    ''' HKCU\Control Panel\NotifyIconSettings\&lt;n&gt; con il percorso dell'exe (ExecutablePath) e il valore
    ''' IsPromoted (1 = sulla barra, 0 = nella freccia "Mostra icone nascoste"); è la stessa impostazione
    ''' scritta dal pannello di Windows. Non documentata: se manca (Windows 10, o icona non ancora registrata)
    ''' si apre la pagina delle impostazioni della barra delle applicazioni.
    ''' </summary>
    Friend NotInheritable Class TrayIconPromotion

        Private Sub New()
        End Sub

        Private Const RootKey As String = "Control Panel\NotifyIconSettings"
        Private Shared ReadOnly KnownFolderPrefix As New Regex("^\{([0-9A-Fa-f-]{36})\}(.*)$", RegexOptions.Compiled)

        <DllImport("shell32.dll")>
        Private Shared Function SHGetKnownFolderPath(<MarshalAs(UnmanagedType.LPStruct)> rfid As Guid, flags As UInteger, token As IntPtr, <Out> ByRef path As IntPtr) As Integer
        End Function

        Private Shared ReadOnly Property ExePath As String
            Get
                Return Path.GetFullPath(If(Environment.ProcessPath, System.Windows.Forms.Application.ExecutablePath))
            End Get
        End Property

        ''' <summary>Stato attuale per il nostro exe: true/false, oppure null se Windows non ha (ancora) una voce.</summary>
        Public Shared Function IsPromoted() As Boolean?
            Dim result As Boolean? = Nothing
            For Each name In MatchingKeys()
                Using key = Registry.CurrentUser.OpenSubKey(RootKey & "\" & name)
                    Dim value = key?.GetValue("IsPromoted")
                    If TypeOf value Is Integer Then
                        result = result.GetValueOrDefault(False) OrElse DirectCast(value, Integer) <> 0
                    ElseIf Not result.HasValue Then
                        result = False
                    End If
                End Using
            Next
            Return result
        End Function

        ''' <summary>Imposta la visibilità. Restituisce false se la voce di Windows non c'è (Windows 10 o icona non registrata).</summary>
        Public Shared Function TrySet(promoted As Boolean) As Boolean
            Dim any As Boolean = False
            Try
                For Each name In MatchingKeys()
                    Using key = Registry.CurrentUser.OpenSubKey(RootKey & "\" & name, writable:=True)
                        If key Is Nothing Then Continue For
                        key.SetValue("IsPromoted", If(promoted, 1, 0), RegistryValueKind.DWord)
                        any = True
                    End Using
                Next
            Catch ex As Exception
                Log.Error("Impostazione della visibilità dell'icona", ex)
                Return False
            End Try
            If any Then Log.Info($"Icona accanto all'orologio: {If(promoted, "sempre visibile", "nella freccia")}")
            Return any
        End Function

        ''' <summary>Apre Impostazioni → Personalizzazione → Barra delle applicazioni.</summary>
        Public Shared Sub OpenTaskbarSettings()
            Try
                Process.Start(New ProcessStartInfo("ms-settings:taskbar") With {.UseShellExecute = True})
            Catch ex As Exception
                Log.Error("Apertura delle impostazioni della barra delle applicazioni", ex)
            End Try
        End Sub

        ''' <summary>Nomi delle sottochiavi il cui ExecutablePath è il nostro exe (anche più di una, da versioni precedenti).</summary>
        Private Shared Function MatchingKeys() As List(Of String)
            Dim list As New List(Of String)()
            Try
                Using root = Registry.CurrentUser.OpenSubKey(RootKey)
                    If root Is Nothing Then Return list
                    Dim exe = ExePath
                    For Each name In root.GetSubKeyNames()
                        Using key = root.OpenSubKey(name)
                            Dim path = TryCast(key?.GetValue("ExecutablePath"), String)
                            If path Is Nothing Then Continue For
                            If String.Equals(Resolve(path), exe, StringComparison.OrdinalIgnoreCase) Then list.Add(name)
                        End Using
                    Next
                End Using
            Catch ex As Exception
                Log.Error("Lettura delle impostazioni delle icone di notifica", ex)
            End Try
            Return list
        End Function

        ''' <summary>Windows può scrivere il percorso come "{GUID cartella nota}\resto": lo traduce in percorso completo.</summary>
        Private Shared Function Resolve(path As String) As String
            Dim m = KnownFolderPrefix.Match(path)
            Dim id As Guid
            Dim p As IntPtr
            If m.Success AndAlso Guid.TryParse(m.Groups(1).Value, id) AndAlso SHGetKnownFolderPath(id, 0UI, IntPtr.Zero, p) = 0 Then
                Try
                    Dim folder = If(Marshal.PtrToStringUni(p), "")
                    path = folder & m.Groups(2).Value
                Finally
                    Marshal.FreeCoTaskMem(p)
                End Try
            End If
            Try
                Return IO.Path.GetFullPath(path)
            Catch
                Return path
            End Try
        End Function

    End Class

End Namespace
