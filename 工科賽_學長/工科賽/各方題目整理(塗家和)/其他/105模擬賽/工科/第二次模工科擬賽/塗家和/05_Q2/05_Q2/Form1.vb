Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim t = Val(TextBox1.Text)
        Dim f1 = Val(TextBox2.Text)
        Dim f2 = Val(TextBox3.Text)
        Dim A = Val(TextBox4.Text)
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.Clear(Color.White)
        g.DrawLine(Pens.Black, 20, 60, 420, 60)
        g.DrawLine(Pens.Black, 20, 0, 20, 120)
        Dim lastx, lasty
        lastx = 20
        lasty = 0
        For i = 0 To 2 Step t
            Dim y = Math.Cos(Math.PI * 2 * i * f1) * A * Math.Cos(Math.PI * 2 * f2 * i)
            g.DrawLine(Pens.Black, lastx, lasty, CInt(i * 200 + 20), 60 - CInt(y * (60 / A)))
            lastx = CInt(i * 200 + 20)
            lasty = 60 - CInt(y * (60 / A))
        Next
    End Sub
End Class
