Public Class Form1
    Dim p(100) As pt
    Dim p2(100) As pt
    Public Class pt
        Public x, y As Integer
        Public dx, dy As Integer
        Public lx, ly As Integer
        Public g As Graphics
        Public b As Brush
        Public stack As Boolean = True
        Public max As Integer = 284 : Public may As Integer = 262
        Dim ost = 2
        Public Sub use()
            If stack Then
                g.FillEllipse(Brushes.Black, lx, ly, ost, ost)
                lx = x : ly = y
                x += dx : y += dy
                dy += 1
                g.FillEllipse(b, lx, ly, ost, ost)
                If x <= 0 Or x >= max Or y <= 0 Or y >= may Then
                    stack = False
                End If
            Else
                g.FillEllipse(Brushes.Black, lx, ly, ost, ost)
            End If
        End Sub
    End Class
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.TopMost = True
        Call creat(100, 100)
        Call creat2(150, 150)
    End Sub
    Private Sub creat(ByVal x As Integer, ByVal y As Integer)
        For i = 0 To 80
            p(i) = New pt
            p(i).x = x : p(i).y = y
            p(i).dx = Fix(Rnd() * 10) : p(i).dy = Fix(Rnd() * 10)
            p(i).g = PictureBox1.CreateGraphics
            Dim a1 = 0 : Dim a2 = 0 : Dim a3 = 0
            While a1 <= 0 Or a1 > 255
                a1 = Fix(Rnd() * 1000)
            End While
            While a2 <= 0 Or a2 > 255
                a2 = Fix(Rnd() * 1000)
            End While
            While a3 <= 0 Or a3 > 255
                a3 = Fix(Rnd() * 1000)
            End While
            Dim b As Brush = New SolidBrush(Color.FromArgb(a1, a2, a3))
            p(i).b = b
            p(i).max = PictureBox1.Width : p(i).may = PictureBox1.Height
        Next
        For i = 81 To 100
            p(i) = New pt
            p(i).x = x : p(i).y = y
            p(i).dx = -1 * Fix(Rnd() * 10) : p(i).dy = -1 * Fix(Rnd() * 10)
            p(i).g = PictureBox1.CreateGraphics
            Dim a1 = 0 : Dim a2 = 0 : Dim a3 = 0
            While a1 <= 0 Or a1 > 255
                a1 = Fix(Rnd() * 1000)
            End While
            While a2 <= 0 Or a2 > 255
                a2 = Fix(Rnd() * 1000)
            End While
            While a3 <= 0 Or a3 > 255
                a3 = Fix(Rnd() * 1000)
            End While
            Dim b As Brush = New SolidBrush(Color.FromArgb(a1, a2, a3))
            p(i).b = b
            p(i).max = PictureBox1.Width : p(i).may = PictureBox1.Height
        Next
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        For i = 0 To 100
            p(i).use()
            p2(i).use()
        Next
        If check() And check2() Then
            Randomize()
            p(0).g.Clear(Color.Black)
            Dim x = 0 : Dim y = 0
            While x <= 0 Or x > PictureBox1.Width
                x = Fix(Rnd() * 1000)
            End While
            While y <= 0 Or y > PictureBox1.Height
                y = Fix(Rnd() * 1000)
            End While
            Dim x2 = 0 : Dim y2 = 0
            While x2 <= 0 Or x2 > PictureBox1.Width
                x2 = Fix(Rnd() * 1000)
            End While
            While y2 <= 0 Or y2 > PictureBox1.Height
                y2 = Fix(Rnd() * 1000)
            End While
            Timer1.Stop()
            Call creat2(x2, y2)
            Call creat(x, y)
        End If
    End Sub
    Private Function check()
        For i = 0 To 100
            If p(i).stack = True Then
                Return False
            End If
        Next
        Return True
    End Function
    Private Function check2()
        For i = 0 To 100
            If p2(i).stack = True Then
                Return False
            End If
        Next
        Return True
    End Function
    Private Sub creat2(ByVal x As Integer, ByVal y As Integer)
        For i = 0 To 80
            p2(i) = New pt
            p2(i).x = x : p2(i).y = y
            p2(i).dx = Fix(Rnd() * 10) : p2(i).dy = Fix(Rnd() * 10)
            p2(i).g = PictureBox1.CreateGraphics
            Dim a1 = 0 : Dim a2 = 0 : Dim a3 = 0
            While a1 <= 0 Or a1 > 255
                a1 = Fix(Rnd() * 1000)
            End While
            While a2 <= 0 Or a2 > 255
                a2 = Fix(Rnd() * 1000)
            End While
            While a3 <= 0 Or a3 > 255
                a3 = Fix(Rnd() * 1000)
            End While
            Dim b As Brush = New SolidBrush(Color.FromArgb(a1, a2, a3))
            p2(i).b = b
            p2(i).max = PictureBox1.Width : p2(i).may = PictureBox1.Height
        Next
        For i = 81 To 100
            p2(i) = New pt
            p2(i).x = x : p2(i).y = y
            p2(i).dx = -1 * Fix(Rnd() * 10) : p2(i).dy = -1 * Fix(Rnd() * 10)
            p2(i).g = PictureBox1.CreateGraphics
            Dim a1 = 0 : Dim a2 = 0 : Dim a3 = 0
            While a1 <= 0 Or a1 > 255
                a1 = Fix(Rnd() * 1000)
            End While
            While a2 <= 0 Or a2 > 255
                a2 = Fix(Rnd() * 1000)
            End While
            While a3 <= 0 Or a3 > 255
                a3 = Fix(Rnd() * 1000)
            End While
            Dim b As Brush = New SolidBrush(Color.FromArgb(a1, a2, a3))
            p2(i).b = b
            p2(i).max = PictureBox1.Width : p2(i).may = PictureBox1.Height
        Next
    End Sub
End Class
