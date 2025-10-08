Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim g As Graphics = P1.CreateGraphics
        g.DrawLine(Pens.Black, 25, 375, 25, 25)
        g.DrawLine(Pens.Black, 25, 375, 475, 375)
        Dim k As Pen = New Pen(Brushes.Black)
        k.DashStyle = Drawing2D.DashStyle.Dash
        For i = 0 To 45 Step 5
            g.DrawString(i, Button1.Font, Brushes.Black, 20 + (i * 10), 380)
            g.DrawLine(k, 25 + (i * 10), 375, 25 + (i * 10), 25)
        Next
        For i = 0 To 25 Step 5
            g.DrawString(i, Button1.Font, Brushes.Black, 5, 372 - (i * 14))
            g.DrawLine(k, 25, 375 - (i * 14), 475, 375 - (i * 14))
        Next
        For i = 5 To 85 Step 10
            creat(g, i)
        Next
        Dim w = "角度   距離" & vbNewLine
        For i = 0 To 90
            w = w & i & "       " & Format(maxd(i), "#0.0000") & vbNewLine
        Next
        w = w & "最大水平飛行距離是" & Format(maxd(45), "#0.0000") & " at 45度"
        RichTextBox1.Text = w
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
    Sub creat(ByVal g As Graphics, ByVal theta As Integer)
        Dim vy = 20 * Math.Sin(theta * Math.PI / 180)
        Dim vx = 20 * Math.Cos(theta * Math.PI / 180)
        Dim t = 0.1
        Dim x, y : Dim k As Pen
        If theta = 45 Then
            k = New Pen(Brushes.Red)
            k.Width = 5
        Else
            k = New Pen(Brushes.Blue)
        End If
        y = 1
        Dim lastx = 25 : Dim lasty = 375
        While y > 0
            y = vy * t + (0.5 * (-9.81) * ((t) ^ 2))
            x = vx * t
            If y > 0 Then
                g.DrawLine(k, lastx, lasty, CInt(25 + (x * 10)), CInt(375 - (y * 14)))
            End If
            lastx = CInt(25 + (x * 10))
            lasty = CInt(375 - (y * 14))
            t += 0.001
        End While
    End Sub
    Function maxd(ByVal theta As Integer)
        Dim vy = 20 * Math.Sin(theta * Math.PI / 180)
        Dim vx = 20 * Math.Cos(theta * Math.PI / 180)
        Dim t = 0.01
        Dim x, y
        y = vy * t + (0.5 * (-9.81) * ((t) ^ 2)) : x = 0
        Dim lastx = 25 : Dim lasty = 375
        While y > 0
            y = vy * t + (0.5 * (-9.81) * ((t) ^ 2))
            x = vx * t
            t += 0.001
        End While
        Return x
    End Function
End Class
