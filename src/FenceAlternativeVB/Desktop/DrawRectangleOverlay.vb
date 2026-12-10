Imports System
Imports System.Drawing
Imports System.Windows.Forms

Namespace Desktop

    ''' <summary>
    ''' Rettangolo semitrasparente mostrato mentre si disegna un nuovo contenitore col tasto destro sul desktop.
    ''' Non prende il fuoco, non compare nella barra delle applicazioni e lascia passare i clic.
    ''' </summary>
    Friend NotInheritable Class DrawRectangleOverlay
        Inherits Form

        Private Const WS_EX_TRANSPARENT As Integer = &H20
        Private Const WS_EX_TOOLWINDOW As Integer = &H80
        Private Const WS_EX_NOACTIVATE As Integer = &H8000000

        Public Sub New(fill As Color)
            FormBorderStyle = FormBorderStyle.None
            ShowInTaskbar = False
            TopMost = True
            StartPosition = FormStartPosition.Manual
            AutoScaleMode = AutoScaleMode.None
            BackColor = Color.FromArgb(255, fill)
            Opacity = 0.4
            DoubleBuffered = True
        End Sub

        Protected Overrides ReadOnly Property ShowWithoutActivation As Boolean
            Get
                Return True
            End Get
        End Property

        Protected Overrides ReadOnly Property CreateParams As CreateParams
            Get
                Dim cp = MyBase.CreateParams
                cp.ExStyle = cp.ExStyle Or WS_EX_TRANSPARENT Or WS_EX_TOOLWINDOW Or WS_EX_NOACTIVATE
                Return cp
            End Get
        End Property

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Using pen As New Pen(Color.White, 2)
                e.Graphics.DrawRectangle(pen, 1, 1, Math.Max(0, ClientSize.Width - 2), Math.Max(0, ClientSize.Height - 2))
            End Using
        End Sub

        ''' <summary>Mostra il rettangolo (coordinate schermo) senza togliere il fuoco alla finestra attiva.</summary>
        Public Sub ShowAt(r As Rectangle)
            Bounds = New Rectangle(r.X, r.Y, Math.Max(2, r.Width), Math.Max(2, r.Height))
            If Not Visible Then Show()
            Invalidate()
        End Sub

    End Class

End Namespace
