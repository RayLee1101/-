Public Class Form1
    Dim bt As New Bitmap(340, 340)
    Dim G As Graphics = Graphics.FromImage(bt)
    Dim N As Single = 300 / 20
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        PIC()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim P(3) As PX
        P(1).X = Val(TextBox1.Text) : P(1).Y = Val(TextBox2.Text)
        P(2).X = Val(TextBox3.Text) : P(2).Y = Val(TextBox4.Text)
        P(3).X = Val(TextBox5.Text) : P(3).Y = Val(TextBox6.Text)

        G.FillEllipse(Brushes.Red, 170 + (P(1).X * N) - 2, 170 - (P(1).Y * N) - 2, 4, 4)
        G.FillEllipse(Brushes.Green, 170 + (P(2).X * N) - 2, 170 - (P(2).Y * N) - 2, 4, 4)
        G.FillEllipse(Brushes.Blue, 170 + (P(3).X * N) - 2, 170 - (P(3).Y * N) - 2, 4, 4)

        G.DrawString("A", Me.Font, Brushes.Black, 170 + (P(1).X * N), 170 - (P(1).Y * N))
        G.DrawString("B", Me.Font, Brushes.Black, 170 + (P(2).X * N), 170 - (P(2).Y * N))
        G.DrawString("C", Me.Font, Brushes.Black, 170 + (P(3).X * N), 170 - (P(3).Y * N))
        PictureBox1.Image = bt
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim P(3) As PX
        P(1).X = Val(TextBox1.Text) : P(1).Y = Val(TextBox2.Text)
        P(2).X = Val(TextBox3.Text) : P(2).Y = Val(TextBox4.Text)
        P(3).X = Val(TextBox5.Text) : P(3).Y = Val(TextBox6.Text)
        G.DrawLine(Pens.Yellow, 170 + (P(1).X * N), 170 - (P(1).Y * N), 170 + (P(2).X * N), 170 - (P(2).Y * N))
        G.DrawLine(Pens.Blue, 170 + (P(2).X * N), 170 - (P(2).Y * N), 170 + (P(3).X * N), 170 - (P(3).Y * N))
        G.DrawLine(Pens.Black, 170 + (P(1).X * N), 170 - (P(1).Y * N), 170 + (P(3).X * N), 170 - (P(3).Y * N))
        PictureBox1.Image = bt
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click

        PIC()
    End Sub
    Sub PIC()
        G.Clear(Color.White)
        'X 20,320 Y 20,320
        'x
        G.DrawLine(Pens.Black, 20, 170, 320, 170)
        G.DrawString("X", Me.Font, Brushes.Black, 3, 170)
        'For I = 0 To 20
        '    G.DrawLine(Pens.Black, 20 + (I * N), 168, 20 + (I * N), 172)
        'Next
        'y
        G.DrawLine(Pens.Black, 170, 20, 170, 320)
        G.DrawString("Y", Me.Font, Brushes.Black, 170, 320)
        'For I = 0 To 20
        '    G.DrawLine(Pens.Black, 168, 20 + (I * N), 172, 20 + (I * N))
        'Next
        PictureBox1.Image = bt
    End Sub
    Structure PX
        Dim X As Single
        Dim Y As Single
    End Structure

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Dim P(3) As PX
        P(1).X = Val(TextBox1.Text) : P(1).Y = Val(TextBox2.Text)
        P(2).X = Val(TextBox3.Text) : P(2).Y = Val(TextBox4.Text)
        P(3).X = Val(TextBox5.Text) : P(3).Y = Val(TextBox6.Text)
        Label14.Text = ""
        Label14.Text = (1 / 2) * Math.Abs(P(1).X * P(2).Y + P(2).X * P(3).Y + P(3).X * P(1).Y - P(2).X * P(1).Y - P(3).X * P(2).Y - P(1).X * P(3).Y)
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Dim P(3) As PX
        P(1).X = Val(TextBox1.Text) : P(1).Y = Val(TextBox2.Text)
        P(2).X = Val(TextBox3.Text) : P(2).Y = Val(TextBox4.Text)
        P(3).X = Val(TextBox5.Text) : P(3).Y = Val(TextBox6.Text)
        Dim a, b, c As Double
        a = Math.Sqrt((P(2).X - P(3).X) ^ 2 + (P(2).Y - P(3).Y) ^ 2)
        b = Math.Sqrt((P(1).X - P(3).X) ^ 2 + (P(1).Y - P(3).Y) ^ 2)
        c = Math.Sqrt((P(2).X - P(1).X) ^ 2 + (P(2).Y - P(1).Y) ^ 2)
        Label15.Text = ""
        Label15.Text = Format(Math.Acos((b ^ 2 + c ^ 2 - a ^ 2) / (2 * b * c)) * (180 / Math.PI), "0")
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        Dim P(3) As PX
        P(1).X = Val(TextBox1.Text) : P(1).Y = Val(TextBox2.Text)
        P(2).X = Val(TextBox3.Text) : P(2).Y = Val(TextBox4.Text)
        P(3).X = Val(TextBox5.Text) : P(3).Y = Val(TextBox6.Text)
        Dim a, b, c As Double
        a = Math.Sqrt((P(2).X - P(3).X) ^ 2 + (P(2).Y - P(3).Y) ^ 2)
        b = Math.Sqrt((P(1).X - P(3).X) ^ 2 + (P(1).Y - P(3).Y) ^ 2)
        c = Math.Sqrt((P(2).X - P(1).X) ^ 2 + (P(2).Y - P(1).Y) ^ 2)
        Label16.Text = ""
        Label16.Text = Format(Math.Acos((a ^ 2 + c ^ 2 - b ^ 2) / (2 * c * a)) * (180 / Math.PI), "0")
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        Dim P(3) As PX
        P(1).X = Val(TextBox1.Text) : P(1).Y = Val(TextBox2.Text)
        P(2).X = Val(TextBox3.Text) : P(2).Y = Val(TextBox4.Text)
        P(3).X = Val(TextBox5.Text) : P(3).Y = Val(TextBox6.Text)
        Dim a, b, c As Double
        a = Math.Sqrt((P(2).X - P(3).X) ^ 2 + (P(2).Y - P(3).Y) ^ 2)
        b = Math.Sqrt((P(1).X - P(3).X) ^ 2 + (P(1).Y - P(3).Y) ^ 2)
        c = Math.Sqrt((P(2).X - P(1).X) ^ 2 + (P(2).Y - P(1).Y) ^ 2)
        Label17.Text = ""
        Label17.Text = Format(Math.Acos((a ^ 2 + b ^ 2 - c ^ 2) / (2 * a * b)) * (180 / Math.PI), "0")
    End Sub
End Class
