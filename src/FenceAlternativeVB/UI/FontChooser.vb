Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports FenceAlternative.Localization
Imports FenceAlternative.Model

Namespace UI

    ''' <summary>Scelta del carattere (finestra "Carattere" di Windows) e sua descrizione per i pulsanti delle impostazioni.</summary>
    Friend NotInheritable Class FontChooser

        Private Sub New()
        End Sub

        ''' <summary>Finestra "Carattere" di Windows; restituisce il carattere scelto o null se annullata.</summary>
        Public Shared Function Pick(owner As IWin32Window, current As FontSpec, minSize As Integer, maxSize As Integer) As FontSpec
            Using start = PointFont(current, current.Size)
                Using dlg As New FontDialog With {
                    .Font = start,
                    .ShowEffects = True,
                    .ShowColor = False,
                    .MinSize = minSize,
                    .MaxSize = maxSize,
                    .FontMustExist = True,
                    .AllowVerticalFonts = False,
                    .AllowScriptChange = False
                }
                    If dlg.ShowDialog(owner) <> DialogResult.OK OrElse dlg.Font Is Nothing Then Return Nothing
                    Dim size = Math.Round(dlg.Font.SizeInPoints * 2, MidpointRounding.AwayFromZero) / 2
                    Return New FontSpec(dlg.Font.FontFamily.Name, Math.Clamp(size, CDbl(minSize), CDbl(maxSize)), CInt(dlg.Font.Style))
                End Using
            End Using
        End Function

        ''' <summary>Descrizione leggibile, es. "Segoe UI, 9,5 pt, grassetto".</summary>
        Public Shared Function Describe(spec As FontSpec) As String
            Dim parts As New List(Of String) From {spec.Family, spec.Size.ToString("0.#") & " pt"}
            If (spec.Style And CInt(FontStyle.Bold)) <> 0 Then parts.Add(L.T("font.bold"))
            If (spec.Style And CInt(FontStyle.Italic)) <> 0 Then parts.Add(L.T("font.italic"))
            If (spec.Style And CInt(FontStyle.Underline)) <> 0 Then parts.Add(L.T("font.underline"))
            If (spec.Style And CInt(FontStyle.Strikeout)) <> 0 Then parts.Add(L.T("font.strikeout"))
            Return String.Join(", ", parts)
        End Function

        ''' <summary>
        ''' Mostra il carattere sul pulsante: testo descrittivo scritto con quel tipo e stile (a una dimensione
        ''' leggibile nel pulsante). Il carattere precedente del pulsante viene liberato.
        ''' </summary>
        Public Shared Sub ShowOn(button As Button, spec As FontSpec)
            Dim old = button.Font
            button.Font = PointFont(spec, 9.0)
            button.Text = Describe(spec)
            If old IsNot Nothing AndAlso old IsNot button.Parent?.Font AndAlso old IsNot Control.DefaultFont Then old.Dispose()
        End Sub

        ''' <summary>Carattere in punti (per i controlli); se il tipo non è installato usa Segoe UI.</summary>
        Private Shared Function PointFont(spec As FontSpec, size As Double) As Font
            Dim style = CType(spec.Style And &HF, FontStyle)
            Try
                Using family As New FontFamily(spec.Family)
                    Return New Font(family, CSng(size), If(family.IsStyleAvailable(style), style, FontStyle.Regular), GraphicsUnit.Point)
                End Using
            Catch ex As ArgumentException
                Return New Font(FontSpec.DefaultFamily, CSng(size), style, GraphicsUnit.Point)
            End Try
        End Function

    End Class

End Namespace
