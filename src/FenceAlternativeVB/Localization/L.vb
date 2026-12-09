Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Reflection
Imports System.Text.Json
Imports FenceAlternative.Util

Namespace Localization

    ''' <summary>
    ''' Testi dell'interfaccia nelle varie lingue.
    '''
    ''' - L'italiano è incluso nel programma (Localization/it.json): funziona anche senza la cartella "Lingue".
    ''' - Inglese e altre lingue: un file "codice.json" (en.json, fr.json…) nella cartella "Lingue" accanto
    '''   al programma oppure nella cartella dati (Lingue). Un file esterno "it.json" sostituisce quello incluso,
    '''   ereditandone i testi mancanti.
    ''' - Se in una lingua manca un testo si usa l'inglese (se c'è), poi l'italiano incluso, poi la chiave.
    ''' </summary>
    Friend NotInheritable Class L

        Private Sub New()
        End Sub

        Public Const Auto As String = ""
        Private Const Fallback As String = "en"
        Private Const BuiltIn As String = "it"

        Private Shared _current As New Dictionary(Of String, String)()
        Private Shared _fallback As New Dictionary(Of String, String)()
        Private Shared _builtIn As New Dictionary(Of String, String)()
        Private Shared _all As Dictionary(Of String, Dictionary(Of String, String))

        Private Shared _code As String = Fallback

        ''' <summary>Codice della lingua in uso (es. "it").</summary>
        Public Shared Property Code As String
            Get
                Return _code
            End Get
            Private Set(value As String)
                _code = value
            End Set
        End Property

        ''' <summary>La lingua è cambiata: chi mostra testi deve aggiornarli.</summary>
        Public Shared Event Changed As Action

        ''' <summary>Testo per la chiave.</summary>
        Public Shared Function T(key As String) As String
            Dim s As String = Nothing
            If _current.TryGetValue(key, s) Then Return s
            If _fallback.TryGetValue(key, s) Then Return s
            If _builtIn.TryGetValue(key, s) Then Return s
            Return key
        End Function

        ''' <summary>Testo con parti variabili ({0}, {1}…).</summary>
        Public Shared Function F(key As String, ParamArray args As Object()) As String
            Try
                Return String.Format(CultureInfo.CurrentCulture, T(key), args)
            Catch ex As FormatException
                Return T(key)
            End Try
        End Function

        ''' <summary>Lingue disponibili: codice e nome nella lingua stessa.</summary>
        Public Shared Function Available() As IReadOnlyList(Of (Code As String, Name As String))
            Return Languages().Select(Function(kv)
                                          Dim n As String = Nothing
                                          Return (Code:=kv.Key, Name:=If(kv.Value.TryGetValue("_language", n), n, kv.Key))
                                      End Function) _
                              .OrderBy(Function(x) x.Name, StringComparer.CurrentCultureIgnoreCase).ToList()
        End Function

        ''' <summary>
        ''' Applica la lingua scelta ("" = quella di Windows, se disponibile, altrimenti inglese,
        ''' o italiano se manca anche il file dell'inglese).
        ''' </summary>
        Public Shared Sub Apply(setting As String)
            Dim langs = Languages()
            Dim selected As String = If(String.IsNullOrEmpty(setting), CultureInfo.CurrentUICulture.TwoLetterISOLanguageName, setting)
            If Not langs.ContainsKey(selected) Then selected = If(langs.ContainsKey(Fallback), Fallback, BuiltIn)
            Dim isChanged As Boolean = selected <> Code OrElse _current.Count = 0
            Code = selected
            Dim fb As Dictionary(Of String, String) = Nothing
            Dim bi As Dictionary(Of String, String) = Nothing
            Dim cur As Dictionary(Of String, String) = Nothing
            _fallback = If(langs.TryGetValue(Fallback, fb), fb, New Dictionary(Of String, String)())
            _builtIn = If(langs.TryGetValue(BuiltIn, bi), bi, New Dictionary(Of String, String)())
            _current = If(langs.TryGetValue(selected, cur), cur, _builtIn)
            If isChanged Then
                Log.Info($"Lingua dell'interfaccia: {selected}")
                RaiseEvent Changed()
            End If
        End Sub

        ''' <summary>Rilegge i file di lingua (es. dopo lo spostamento della cartella dati).</summary>
        Public Shared Sub Reload(setting As String)
            _all = Nothing
            _current = New Dictionary(Of String, String)()
            Apply(setting)
        End Sub

        Private Shared Function Languages() As Dictionary(Of String, Dictionary(Of String, String))
            If _all IsNot Nothing Then Return _all
            Dim all As New Dictionary(Of String, Dictionary(Of String, String))(StringComparer.OrdinalIgnoreCase)

            Dim asm = Assembly.GetExecutingAssembly()
            For Each name In asm.GetManifestResourceNames().Where(Function(n) n.StartsWith("Lang.") AndAlso n.EndsWith(".json"))
                Using stream = asm.GetManifestResourceStream(name)
                    If stream Is Nothing Then Continue For
                    Dim dict = Parse(stream, name)
                    If dict IsNot Nothing Then all(name.Substring(5, name.Length - 10)) = dict
                End Using
            Next

            For Each dir As String In {Path.Combine(AppContext.BaseDirectory, "Lingue"), Path.Combine(AppPaths.DataDir, "Lingue")}
                If Not Directory.Exists(dir) Then Continue For
                For Each file In Directory.GetFiles(dir, "*.json")
                    Using stream = IO.File.OpenRead(file)
                        Dim dict = Parse(stream, file)
                        If dict Is Nothing Then Continue For
                        Dim langCode = Path.GetFileNameWithoutExtension(file)
                        If langCode.Length < 2 OrElse langCode.Length > 10 OrElse langCode.Contains("."c) Then Continue For ' non un codice di lingua
                        ' una lingua esterna incompleta eredita i testi mancanti da quella inclusa con lo stesso codice
                        Dim included As Dictionary(Of String, String) = Nothing
                        If all.TryGetValue(langCode, included) Then
                            For Each kv In included
                                dict.TryAdd(kv.Key, kv.Value)
                            Next
                        End If
                        all(langCode) = dict
                    End Using
                Next
            Next
            _all = all
            Return _all
        End Function

        Private Shared Function Parse(stream As Stream, source As String) As Dictionary(Of String, String)
            Try
                Dim dict = JsonSerializer.Deserialize(Of Dictionary(Of String, String))(stream, New JsonSerializerOptions With {
                    .ReadCommentHandling = JsonCommentHandling.Skip,
                    .AllowTrailingCommas = True
                })
                Return If(dict Is Nothing, Nothing, New Dictionary(Of String, String)(dict, StringComparer.Ordinal))
            Catch ex As Exception
                Log.Error($"File di lingua non valido: {source}", ex)
                Return Nothing
            End Try
        End Function

    End Class

End Namespace
