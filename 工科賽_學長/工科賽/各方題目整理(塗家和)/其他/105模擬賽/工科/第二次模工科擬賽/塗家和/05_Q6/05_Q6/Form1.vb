Public Class Form1
    Dim x(3), y(3), a, b, c
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.DrawLine(Pens.Black, 20, 270, 520, 270)
        g.DrawLine(Pens.Black, 270, 20, 270, 520)
        For i = -10 To 10
            g.DrawLine(Pens.Black, 270 + (i * 25), 270, 270 + (i * 25), 275)
            g.DrawLine(Pens.Black, 265, 270 - (i * 25), 275, 270 - (i * 25))
            If i Mod 2 = 0 Then
                g.DrawString(i, Label1.Font, Brushes.Black, 260 + (i * 25), 275)
            End If
            g.DrawString(i, Label1.Font, Brushes.Black, 250, 265 - (i * 25))
        Next
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Call creat()
        Dim ans = Math.Abs(x(1) * y(2) + x(2) * y(3) + x(3) * y(1) - x(2) * y(1) - x(3) * y(2) - x(1) * y(3)) / 2
        Label2.Text = ans
        Label2.Visible = True
    End Sub
    Sub creat()
        Dim data = TextBox1.Text
        Dim r() = Split(data, vbCrLf)
        For i = 0 To 2
            Dim k() = Split(r(i), ",")
            x(i + 1) = k(0)
            y(i + 1) = k(1)
        Next
        a = ck(x(2), y(2), x(3), y(3))
        b = ck(x(1), y(1), x(3), y(3))
        c = ck(x(1), y(1), x(2), y(2))
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Call creat()
        Dim g As Graphics = PictureBox1.CreateGraphics
        For i = 1 To 3

            Select Case i
                Case 1
                    g.FillEllipse(Brushes.Red, CInt(270 + (x(i) * 25)), CInt(270 - (y(i) * 25)), 5, 5)
                    g.DrawString("A", Label1.Font, Brushes.Black, CInt(270 + (x(i) * 25)), CInt(270 - (y(i) * 25)) - 15)
                Case 2
                    g.FillEllipse(Brushes.Blue, CInt(270 + (x(i) * 25)), CInt(270 - (y(i) * 25)), 5, 5)
                    g.DrawString("B", Label1.Font, Brushes.Black, CInt(270 + (x(i) * 25)), CInt(270 - (y(i) * 25)) - 15)
                Case 3
                    g.FillEllipse(Brushes.Black, CInt(270 + (x(i) * 25)), CInt(270 - (y(i) * 25)), 5, 5)
                    g.DrawString("C", Label1.Font, Brushes.Black, CInt(270 + (x(i) * 25)), CInt(270 - (y(i) * 25)) - 15)
            End Select
        Next
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Call creat()
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.DrawLine(Pens.Red, CInt(270 + (x(1) * 25) + 2.5), CInt(270 - (y(1) * 25) + 2.5), CInt(270 + (x(2) * 25) + 2.5), CInt(270 - (y(2) * 25) + 2.5))
        g.DrawLine(Pens.Blue, CInt(270 + (x(2) * 25) + 2.5), CInt(270 - (y(2) * 25) + 2.5), CInt(270 + (x(3) * 25) + 2.5), CInt(270 - (y(3) * 25) + 2.5))
        g.DrawLine(Pens.Black, CInt(270 + (x(3) * 25) + 2.5), CInt(270 - (y(3) * 25) + 2.5), CInt(270 + (x(1) * 25) + 2.5), CInt(270 - (y(1) * 25) + 2.5))

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.Clear(Color.White)
        g.DrawLine(Pens.Black, 20, 270, 520, 270)
        g.DrawLine(Pens.Black, 270, 20, 270, 520)
        For i = -10 To 10
            g.DrawLine(Pens.Black, 270 + (i * 25), 270, 270 + (i * 25), 275)
            g.DrawLine(Pens.Black, 265, 270 - (i * 25), 275, 270 - (i * 25))
            If i Mod 2 = 0 Then
                g.DrawString(i, Label1.Font, Brushes.Black, 260 + (i * 25), 275)
            End If
            g.DrawString(i, Label1.Font, Brushes.Black, 250, 265 - (i * 25))
        Next
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Call creat()
        Dim k = (b ^ 2 + c ^ 2 - a ^ 2) / (2 * b * c)
        Label3.Text = CInt(Math.Acos(k) * 180 / Math.PI)
        Label3.Visible = True
    End Sub
    Function ck(ByVal x1 As Double, ByVal y1 As Double, ByVal x2 As Double, ByVal y2 As Double)
        Return Math.Sqrt((x1 - x2) ^ 2 + (y1 - y2) ^ 2)
    End Function

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        Call creat()
        Dim k = (c ^ 2 + a ^ 2 - b ^ 2) / (2 * a * c)
        Label4.Text = Math.Acos(k) * 180 / Math.PI
        Label4.Visible = True
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        Call creat()
        If IsNumeric(Label3.Text) And IsNumeric(Label4.Text) Then
            Label5.Text = 180 - Val(Label3.Text) - Val(Label4.Text)
            Label5.Visible = True
        Else
            Dim k = (b ^ 2 + a ^ 2 - c ^ 2) / (2 * a * b)
            Label5.Text = CInt(Math.Acos(k) * 180 / Math.PI)
            Label5.Visible = True
        End If
    End Sub
End Class
