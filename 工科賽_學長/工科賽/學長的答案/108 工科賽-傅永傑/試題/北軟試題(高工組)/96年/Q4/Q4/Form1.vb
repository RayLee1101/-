Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.Clear(Color.White)
        g.DrawLine(Pens.Black, 50, 50, 50, 250)
        g.DrawLine(Pens.Black, 50, 250, 550, 250)
        For i = -30 To 30 Step 1
            If (i Mod 10) = 0 Or Math.Abs(i Mod 10) = 5 Then
                g.DrawLine(Pens.Black, CInt(50 + (((i / 10) + 3) * (500 / 6))), 250, CInt(50 + (((i / 10) + 3) * (500 / 6))), 260)
                g.DrawString(Format(i / 10, "#0.0"), Label1.Font, Brushes.Black, CInt(41 + (((i / 10) + 3) * (500 / 6))), 263)
            Else
                g.DrawLine(Pens.Black, CInt(50 + (((i / 10) + 3) * (500 / 6))), 250, CInt(50 + (((i / 10) + 3) * (500 / 6))), 255)
            End If
        Next
        For i = -5 To 15
            If i Mod 10 = 0 Or Math.Abs(i Mod 10) = 5 Then
                g.DrawLine(Pens.Black, 50, CInt(250 - (((i / 10) + 0.5) * 100)), 40, CInt(250 - (((i / 10) + 0.5) * 100)))
                g.DrawString(Format(i / 10, "#0.0"), Label1.Font, Brushes.Black, 20, CInt(245 - (((i / 10) + 0.5) * 100)))
            Else
                g.DrawLine(Pens.Black, 50, CInt(250 - (((i / 10) + 0.5) * 100)), 45, CInt(250 - (((i / 10) + 0.5) * 100)))
            End If
        Next
        Dim o As Boolean = False
        For i = 50 To 550 Step 5
            If o = False Then
                o = True
                g.DrawLine(Pens.Black, i, 200, CInt(i + 5), 200)
            Else
                o = False
            End If
        Next
        Dim N = Val(TextBox1.Text)
        Dim t = Val(TextBox2.Text)
        Dim lastx, lasty
        lastx = CInt(50 + ((-3 + 3) * 500 / 6))
        lasty = CInt(250 - (0.5) * 100)
        For i = -3 To 3 Step t
            Dim y, k : k = 0
            For j = 1 To (N - 1) Step 2
                k += (2 / (j * Math.PI)) * Math.Cos(j * Math.PI * i + ((-1) ^ ((j - 1) / 2) - 1) * Math.PI / 2)
            Next
            y = 0.5 + k
            g.DrawLine(Pens.Blue, lastx, lasty, CInt(50 + ((i + 3) * 500 / 6)), CInt(250 - (y + 0.5) * 100))
            lastx = CInt(50 + ((i + 3) * 500 / 6))
            lasty = CInt(250 - (y + 0.5) * 100)
        Next
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
