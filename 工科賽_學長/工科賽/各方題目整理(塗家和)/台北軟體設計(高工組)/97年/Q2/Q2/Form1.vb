Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim R1, R2, V, Vr, t
        R1 = Val(T1.Text) ' 最小
        R2 = Val(T2.Text) ' 最大
        t = Val(T3.Text)
        V = Val(T4.Text)
        Vr = Val(T5.Text)
        Dim g As Graphics = P1.CreateGraphics
        g.Clear(Color.White)
        g.DrawLine(Pens.Black, 30, 420, 430, 420)
        g.DrawLine(Pens.Black, 30, 20, 30, 420)
        For i = 0 To 100 Step 10
            Dim k As Pen = New Pen(Brushes.Black)
            k.DashStyle = Drawing2D.DashStyle.Dash
            g.DrawLine(Pens.Black, CInt(30 + ((i / 100) * 400)), 410, CInt(30 + ((i / 100) * 400)), 420)
            g.DrawLine(k, CInt(30 + ((i / 100) * 400)), 420, CInt(30 + ((i / 100) * 400)), 20)
            g.DrawString(i, Label1.Font, Brushes.Black, CInt(25 + ((i / 100) * 400)), 422)
        Next
        For i = 0 To 80 Step 10
            Dim k As Pen = New Pen(Brushes.Black)
            k.DashStyle = Drawing2D.DashStyle.Dash
            g.DrawLine(Pens.Black, 30, CInt(420 - ((i / 80) * 400)), 40, CInt(420 - ((i / 80) * 400)))
            g.DrawLine(k, 30, CInt(420 - ((i / 80) * 400)), 430, CInt(420 - ((i / 80) * 400)))
            g.DrawString(i, Label1.Font, Brushes.Black, 15, CInt(415 - ((i / 80) * 400)))
        Next
        Dim lastx, lasty, y
        y = (V / (Vr + R1)) ^ 2 * R1
        lastx = CInt(30 + (R1 * 4))
        lasty = CInt(420 - (y * 5))
        Dim maxx, maxy, max
        max = 0
        For i = R1 To R2 Step t
            y = (V / (Vr + i)) ^ 2 * i
            g.DrawLine(Pens.Blue, lastx, lasty, CInt(30 + ((i / 100) * 400)), CInt(420 - ((y / 80) * 400)))
            lastx = CInt(30 + ((i / 100) * 400))
            lasty = CInt(420 - ((y / 80) * 400))
            If y > max Then
                max = y
                maxx = lastx
                maxy = lasty
            End If
        Next
        g.FillRectangle(Brushes.Red, maxx - 2, maxy - 2, 5, 5)
    End Sub
End Class
