Public Class Form1
    Dim m, c
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim g As Graphics = P1.CreateGraphics
        g.DrawLine(Pens.Black, 30, 390, 30, 30)
        g.DrawLine(Pens.Black, 30, 390, 450, 390)
        For i = 0 To 60
            g.DrawLine(Pens.Black, 30 + (i * 7), 385, 30 + (i * 7), 395)
            g.DrawLine(Pens.Black, 25, 390 - (i * 6), 35, 390 - (i * 6))
            If i Mod 10 = 0 Then
                g.DrawString(i, Label1.Font, Brushes.Black, 25 + (i * 7), 400)
                g.DrawString(i, Label1.Font, Brushes.Black, 10, 385 - (i * 6))
            End If
        Next

        Dim x1, x2, x3, y1, y2, y3
        x1 = Val(T1.Text) : y1 = Val(T2.Text)
        x2 = Val(T3.Text) : y2 = Val(T4.Text)
        x3 = Val(T5.Text) : y3 = Val(T6.Text)
        g.DrawEllipse(Pens.Red, CInt((x1 * 7) + 28), CInt(388 - (y1 * 6)), 5, 5)
        g.DrawEllipse(Pens.Red, CInt((x2 * 7) + 28), CInt(388 - (y2 * 6)), 5, 5)
        g.DrawEllipse(Pens.Red, CInt((x3 * 7) + 28), CInt(388 - (y3 * 6)), 5, 5)
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim x1, x2, x3, y1, y2, y3
        x1 = Val(T1.Text) : y1 = Val(T2.Text)
        x2 = Val(T3.Text) : y2 = Val(T4.Text)
        x3 = Val(T5.Text) : y3 = Val(T6.Text)
        Dim k1, k2, k3, k4
        k1 = x1 + x2 + x3
        k2 = y1 + y2 + y3
        k3 = x1 * y1 + x2 * y2 + x3 * y3
        k4 = x1 ^ 2 + x2 ^ 2 + x3 ^ 2
        m = ((3 * k3) - (k1 * k2)) / ((3 * k4) - (k1 ^ 2))
        c = ((k4 * k2) - (k1 * k3)) / ((3 * k4) - (k1 ^ 2))
        L1.Text = "m=" & m
        L2.Text = "c=" & c
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim x1, y1, x2, y2
        x1 = 0 : x2 = 60
        y1 = CInt(c) : y2 = CInt(60 * m + c)
        Dim g As Graphics = P1.CreateGraphics
        g.DrawLine(Pens.Blue, 30 + (x1 * 7), 390 - (y1 * 6), 30 + (x2 * 7), 390 - (y2 * 6))
    End Sub
End Class
