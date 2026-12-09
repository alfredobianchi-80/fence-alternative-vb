Imports System
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

Namespace Desktop

    ''' <summary>
    ''' Conversione fra coordinate schermo assolute e coordinate relative a un monitor.
    ''' Salvare le posizioni relative al monitor permette di ritrovarle anche se cambia la disposizione dei monitor.
    ''' </summary>
    Friend NotInheritable Class MonitorHelper

        Private Sub New()
        End Sub

        Public Shared Function ScreenAt(p As Point) As Screen
            Return Screen.FromPoint(p)
        End Function

        Public Shared Function FindByName(deviceName As String) As Screen
            Return If(String.IsNullOrEmpty(deviceName), Nothing,
                Screen.AllScreens.FirstOrDefault(Function(s) String.Equals(s.DeviceName, deviceName, StringComparison.OrdinalIgnoreCase)))
        End Function

        ''' <summary>Da rettangolo assoluto a (monitor, rettangolo relativo all'angolo del monitor).</summary>
        Public Shared Function ToRelative(abs As Rectangle) As (Monitor As String, Relative As Rectangle)
            Dim center As New Point(abs.Left + abs.Width \ 2, abs.Top + abs.Height \ 2)
            Dim s = ScreenAt(center)
            Return (s.DeviceName, New Rectangle(abs.X - s.Bounds.X, abs.Y - s.Bounds.Y, abs.Width, abs.Height))
        End Function

        Public Shared Function ToRelative(abs As Point) As (Monitor As String, Relative As Point)
            Dim s = ScreenAt(abs)
            Return (s.DeviceName, New Point(abs.X - s.Bounds.X, abs.Y - s.Bounds.Y))
        End Function

        ''' <summary>
        ''' Da relativo ad assoluto. Se il monitor non c'è più usa quello principale
        ''' e tiene il rettangolo dentro l'area di lavoro.
        ''' </summary>
        Public Shared Function ToAbsolute(monitor As String, rel As Rectangle) As Rectangle
            Dim s = FindByName(monitor)
            If s IsNot Nothing Then
                Dim abs As New Rectangle(s.Bounds.X + rel.X, s.Bounds.Y + rel.Y, rel.Width, rel.Height)
                Return ClampTo(abs, s.WorkingArea)
            End If
            Dim p = If(Screen.PrimaryScreen, Screen.AllScreens(0))
            Return ClampTo(New Rectangle(p.Bounds.X + rel.X, p.Bounds.Y + rel.Y, rel.Width, rel.Height), p.WorkingArea)
        End Function

        ''' <summary>Restituisce null se il monitor non è presente (l'icona allora resta dove l'ha messa Windows).</summary>
        Public Shared Function ToAbsolute(monitor As String, rel As Point) As Point?
            Dim s = FindByName(monitor)
            If s Is Nothing Then Return Nothing
            Return New Point(s.Bounds.X + rel.X, s.Bounds.Y + rel.Y)
        End Function

        Public Shared Function ClampTo(r As Rectangle, area As Rectangle) As Rectangle
            Dim w As Integer = Math.Min(r.Width, area.Width)
            Dim h As Integer = Math.Min(r.Height, area.Height)
            Dim x As Integer = Math.Max(area.Left, Math.Min(r.X, area.Right - w))
            Dim y As Integer = Math.Max(area.Top, Math.Min(r.Y, area.Bottom - h))
            Return New Rectangle(x, y, w, h)
        End Function

        Public Shared Function Describe() As String
            Return String.Join(", ", Screen.AllScreens.Select(Function(s) $"{s.Bounds.Width}x{s.Bounds.Height}{If(s.Primary, " (principale)", "")}"))
        End Function

    End Class

End Namespace
