Public Class Form1
    Dim t As turtle = New turtle
    Dim p() As Point
    Dim ip = 0
    Private Class turtle
        Public x As Integer
        Public y As Integer
        Public angel As Integer
        Public g As Graphics
        Public c As Pen
        Public Overridable Sub FD(ByVal site As Integer)
            Dim nx As Integer = x + (Math.Cos(angel * Math.PI / 180) * site)
            Dim ny As Integer = y - (Math.Sin(angel * Math.PI / 180) * site)
            g.DrawLine(Pens.Black, x, y, nx, ny)
            x = nx
            y = ny
        End Sub
        Public Overloads Sub BK(ByVal site As Integer)
            Dim nx As Integer = x - (Math.Cos(angel * Math.PI / 180) * site)
            Dim ny As Integer = y + (Math.Sin(angel * Math.PI / 180) * site)
            g.DrawLine(c, x, y, nx, ny)
            x = nx
            y = ny
        End Sub
        Public Overridable Sub RT(ByVal r As Integer)
            angel -= r
        End Sub
        Public Overloads Sub LT(ByVal r As Integer)
            angel += r
        End Sub
    End Class
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
       
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        t.x = 150
        t.y = 150
        t.angel = 3
        t.g = PictureBox1.CreateGraphics
        t.c = Pens.Black
        t.g.Clear(Color.White)
        ip = -1 : ReDim p(0)
        For i = 1 To 3
            Call vks(Val(T1.Text))
            t.RT(120)
        Next
        't.g.FillPolygon(Brushes.Blue, p)
    End Sub
    Private Sub vks(ByVal n As Integer)
        If n < 6 Then
            t.FD(5)
            ip += 1
            ReDim Preserve p(ip)
            p(ip).X = t.x : p(ip).Y = t.y
        Else
            Call vks(n / 3)
            t.LT(60)
            Call vks(n / 3)
            t.RT(120)
            Call vks(n / 3)
            t.LT(60)
            Call vks(n / 3)
        End If
    End Sub
End Class
