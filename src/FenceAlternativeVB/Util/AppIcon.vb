Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Reflection

Namespace Util

    ''' <summary>Icona del programma (app.ico incluso come risorsa), alla dimensione richiesta.</summary>
    Friend NotInheritable Class AppIcon

        Private Sub New()
        End Sub

        Private Shared ReadOnly Cache As New Dictionary(Of Integer, Icon)()

        Public Shared Function [Get](size As Integer) As Icon
            Dim result As Icon = Nothing
            If Cache.TryGetValue(size, result) Then Return result
            Try
                Using stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("App.ico")
                    If stream IsNot Nothing Then
                        result = New Icon(stream, size, size)
                        Cache(size) = result
                        Return result
                    End If
                End Using
            Catch ex As Exception
                Log.Error("Icona del programma non leggibile", ex)
            End Try
            Return SystemIcons.Application
        End Function

        Public Shared Function [Get](size As Size) As Icon
            Return [Get](Math.Max(size.Width, size.Height))
        End Function

        Public Shared Function Bitmap(size As Integer) As Bitmap
            Return [Get](size).ToBitmap()
        End Function

    End Class

End Namespace
