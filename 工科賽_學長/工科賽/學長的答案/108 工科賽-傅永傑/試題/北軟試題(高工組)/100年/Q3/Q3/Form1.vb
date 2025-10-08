Public Class Form1
    Dim pen As Pen = New Pen(Color.Blue)
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim x1 = Val(TextBox1.Text)
        Dim x2 = Val(TextBox2.Text)
        Dim m = Val(TextBox3.Text)
        Dim o = Val(TextBox4.Text)
        PictureBox1.Refresh()
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.DrawLine(Pens.Black, 30, 30, 30, 470)
        g.DrawLine(Pens.Black, 30, 470, 530, 470)
        For i = -1 To 10
            g.DrawLine(Pens.Black, 30, 30 + CInt(400 * ((i / 10) + 0.1)), 35, 30 + CInt(400 * ((i / 10) + 0.1)))
            g.DrawString((9 - i) / 10, Label1.Font, Brushes.Black, 10, 25 + CInt(400 * ((i / 10) + 0.1)))
        Next
        Dim ip As Double = 0
        For i = x1 To x2
            g.DrawLine(Pens.Black, 30 + CInt(500 * Math.Abs(ip / (x2 - x1))), 470, 30 + CInt(500 * Math.Abs(ip / (x2 - x1))), 465)
            g.DrawString(i, Label1.Font, Brushes.Black, 25 + CInt(500 * Math.Abs(ip / (x2 - x1))), 475)
            ip += 1
        Next
        Dim k = 1 / (Math.Sqrt(2 * Math.PI) * Math.Sqrt(o))
        ip = 0
        Dim y = k * Math.Exp(-1 * ((x1 - m) ^ 2) / (2 * o))
        Dim lastx = 30, lasty = CInt(400 - (y * 400)) + 30
        Dim sp = 0.1 ' 精準度
        For i = x1 To x2 Step sp
            y = k * Math.Exp(-1 * ((i - m) ^ 2) / (2 * o))
            g.DrawLine(pen, lastx, lasty, 30 + CInt(500 * Math.Abs(ip / (x2 - x1))), CInt(400 - (y * 400)) + 30)
            lastx = 30 + CInt(500 * Math.Abs(ip / (x2 - x1)))
            lasty = CInt(400 - (y * 400)) + 30
            ip += sp
        Next
    End Sub

    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked = True Then
            pen.Color = Color.Blue
        Else
            pen.Color = Color.Red
        End If
    End Sub
End Class
