Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim t = Val(TextBox1.Text)
        Dim f1 = Val(TextBox2.Text)
        Dim f2 = Val(TextBox3.Text)
        Dim A = Val(TextBox4.Text)
        Dim x = PictureBox1.Width : Dim y = PictureBox1.Height
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.Clear(Color.White)
        g.DrawLine(Pens.Black, 20, 110, 400, 110)
        g.DrawLine(Pens.Black, 20, 0, 20, 110)
        Dim lastx, lasty
        lastx = 20 : lasty = CInt(55 - (55 / A * (Math.Cos(0) * A * Math.Cos(0))))
        For i = 0 To 10 Step t
            Dim k = Math.Cos(f1 * i) * A * Math.Cos(f2 * i)
            g.DrawLine(Pens.Black, lastx, lasty, CInt(380 * i / 10 + 20), CInt(55 - (55 / A * k)))
            lastx = CInt(380 * i / 10 + 20)
            lasty = CInt(55 - (55 / A * k))
        Next
    End Sub
End Class
