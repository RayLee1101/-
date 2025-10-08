Public Class Form1
    Dim t As turtle = New turtle
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        t.x = 300
        t.y = 300
        t.angel = 0
        t.g = P1.CreateGraphics
        t.c = Pens.Green
    End Sub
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

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        For i = 1 To 3600
            t.FD(3)
            t.RT(0.1)
        Next
    End Sub
    Private Sub draw(ByVal size As Integer)
        If size >= 5 Then
            t.FD(size / 25)
            t.RT(80) : draw(size * 0.3)
            t.LT(82) : t.FD(size / 25)
            t.LT(80) : draw(size * 0.3)
            t.RT(78) : draw(size * 0.9)
            t.RT(2) : t.BK(size / 25)
            t.RT(2) : t.BK(size / 25)
        End If
    End Sub
    Private Sub star(ByVal size As Integer)
        Dim k = 6
        If size <= 20 Then
            k = 5
        End If
        For i = 1 To k
            t.LT(60)
            If size > 20 Then
                Call star(size - 20)
            Else
                t.FD(size)
            End If
            t.RT(120)
            If size > 20 Then
                Call star(size - 20)
            Else
                t.FD(size)
            End If
        Next
    End Sub
End Class
