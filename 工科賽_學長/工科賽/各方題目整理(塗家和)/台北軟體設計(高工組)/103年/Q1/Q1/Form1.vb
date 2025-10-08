Public Class Form1
    Dim x
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        x = Val(TextBox1.Text)
        Try
            Call trangle(TextBox2.Text, TextBox3.Text, TextBox4.Text)
        Catch ex As Exception

        End Try
        Try
            Call sta(TextBox7.Text, TextBox6.Text, TextBox5.Text, TextBox8.Text)
        Catch ex As Exception

        End Try
    End Sub
    Sub trangle(ByVal a As Integer, ByVal m As Integer, ByVal b As Integer)
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.Clear(Color.White)
        g.DrawLine(Pens.Black, 20, 0, 20, 240)
        g.DrawLine(Pens.Black, 20, 240, 285, 240)
        For i = 0 To 10
            If i <> 10 Then
                g.DrawLine(Pens.Black, 20, CInt(240 * i / 10) + 5, 25, CInt(240 * i / 10) + 5)
            End If
            g.DrawString((10 - i) / 10, Label1.Font, Brushes.Black, 0, CInt(240 * i / 10))
        Next
        For i = 0 To 10
            If i <> 0 Then
                g.DrawLine(Pens.Black, CInt(265 * i / 10) + 19, 240, CInt(265 * i / 10) + 19, 235)
            End If
            If i <> 10 Then
                g.DrawString(x * i / 10, Label1.Font, Brushes.Black, CInt(265 * i / 10) + 15, 245)
            Else
                g.DrawString(x * i / 10, Label1.Font, Brushes.Black, CInt(265 * i / 10) + 7, 245)
            End If
        Next
        Dim lastx, lasty, r
        lastx = 19 : lasty = 240 : r = 240
        For i = 0 To x
            If i <= a Or i >= b Then
                g.DrawLine(Pens.Blue, CInt(lastx), CInt(lasty), CInt((265 * i / x) + 19), 240)
                lastx = (265 * i / x) + 19
                lasty = 240
            ElseIf i > a And i <= m Then
                Dim k = (i - a) / (m - a)
                g.DrawLine(Pens.Blue, CInt(lastx), CInt(lasty), CInt(19 + (265 * i / x)), CInt(240 - (k * r)))
                lastx = (265 * i / x) + 19
                lasty = 240 - (k * r)
            Else
                Dim k = (b - i) / (b - m)
                g.DrawLine(Pens.Blue, CInt(lastx), CInt(lasty), CInt(19 + (265 * i / x)), CInt(240 - (k * r)))
                lasty = 240 - (k * r)
                lastx = (265 * i / x) + 19
            End If
        Next
    End Sub
    Private Sub sta(ByVal a As Integer, ByVal b As Integer, ByVal c As Integer, ByVal d As Integer)
        Dim g As Graphics = PictureBox2.CreateGraphics
        g.Clear(Color.White)
        g.DrawLine(Pens.Black, 20, 0, 20, 240)
        g.DrawLine(Pens.Black, 20, 240, 285, 240)
        For i = 0 To 10
            If i <> 10 Then
                g.DrawLine(Pens.Black, 20, CInt(240 * i / 10) + 5, 25, CInt(240 * i / 10) + 5)
            End If
            g.DrawString((10 - i) / 10, Label1.Font, Brushes.Black, 0, CInt(240 * i / 10))
        Next
        For i = 0 To 10
            If i <> 0 Then
                g.DrawLine(Pens.Black, CInt(265 * i / 10) + 19, 240, CInt(265 * i / 10) + 19, 235)
            End If
            If i <> 10 Then
                g.DrawString(x * i / 10, Label1.Font, Brushes.Black, CInt(265 * i / 10) + 15, 245)
            Else
                g.DrawString(x * i / 10, Label1.Font, Brushes.Black, CInt(265 * i / 10) + 7, 245)
            End If
        Next
        Dim lastx, lasty, r
        lastx = 19 : lasty = 240 : r = 240
        For i = 0 To x
            If i < a Or i > d Then
                g.DrawLine(Pens.Red, CInt(lastx), CInt(lasty), CInt((265 * i / x) + 19), 240)
                lastx = (265 * i / x) + 19
                lasty = 240
            ElseIf i >= a And i <= b Then
                Dim k = (i - a) / (b - a)
                g.DrawLine(Pens.Red, CInt(lastx), CInt(lasty), CInt((265 * i / x) + 19), CInt(240 - (k * r)))
                lastx = (265 * i / x) + 19
                lasty = 240 - (k * r)
            ElseIf i >= b And i <= c Then
                g.DrawLine(Pens.Red, CInt(lastx), CInt(lasty), CInt((265 * i / x) + 19), 0)
                lastx = (265 * i / x) + 19
                lasty = 0
            Else
                Dim k = 1 - ((i - c) / (d - c))
                g.DrawLine(Pens.Red, CInt(lastx), CInt(lasty), CInt((265 * i / x) + 19), CInt(240 - (k * r)))
                lastx = (265 * i / x) + 19
                lasty = 240 - (k * r)
            End If
        Next
    End Sub
End Class
