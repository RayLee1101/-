Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim sx = CInt(PictureBox1.Width / 2) : Dim sy = CInt(PictureBox1.Height / 2)
        Dim p() As Point : Dim ip = -1 : Dim tt
        Dim min = Val(TextBox1.Text) : Dim max = Val(TextBox2.Text)
        tt = Math.Abs(min) + max
        For i = min To max Step 1 / 100
            Dim x As Single = ((i + Math.Abs(min)) / tt) * sx * 2
            Dim y As Single = sy - ((Math.Sin(i) / i) * 100)
            ip += 1 : ReDim Preserve p(ip) : p(ip).X = x : p(ip).Y = y
        Next
        Dim g As Graphics = PictureBox1.CreateGraphics
        PictureBox1.Refresh()
        g.DrawLines(Pens.Red, p)
        g.DrawLine(Pens.Black, 0, sy, sx * 2, sy)
        g.DrawLine(Pens.Black, CInt(Math.Abs(min) / tt * sx * 2), 0, CInt(Math.Abs(min) / tt * sx * 2), sy * 2)
        Dim num As Single = 1
        For i = 0 To 6
            If num <> 0 Then
                g.DrawString(num, Font, Brushes.Black, CInt(Math.Abs(min) / tt * sx * 2) - 22, i * 20)
            End If
            num = FormatNumber(num - 0.2)
        Next
        For i = min To max
            If i Mod 10 = 0 And i <> 0 Then
                g.DrawString(i, Font, Brushes.Black, CInt((i + Math.Abs(min)) / tt * sx * 2), sy - 15)
            End If
        Next
    End Sub
    Function sinc(ByVal x As Integer)
        If x = 0 Then
            Return 1
        Else
            Return Math.Sin(x) / x
        End If
    End Function
End Class
