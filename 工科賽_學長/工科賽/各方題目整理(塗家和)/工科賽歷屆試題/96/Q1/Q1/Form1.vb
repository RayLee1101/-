Public Class Form1
    Dim a, b, k, x(3), y(3)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.Clear(Color.White)
        x(1) = Fix(Rnd() * 60) + 30 : y(1) = Fix(Rnd() * 30) + 10
        x(2) = Fix(Rnd() * 60) + 60 : y(2) = Fix(Rnd() * 30) + 40
        x(3) = Fix(Rnd() * 60) + 120 : y(3) = Fix(Rnd() * 30) + 70
        For i = 1 To 3
            g.FillEllipse(Brushes.Black, x(i) - 4, y(i) - 4, 8, 8)
        Next
        k = Val(Mid(check(y(1), y(2), y(3)), 1, 1))
        a = Val(Mid(check(y(1), y(2), y(3)), 2, 1))
        b = Val(Mid(check(y(1), y(2), y(3)), 3, 1))
        g.DrawLine(Pens.Black, x(a), y(k), x(k), y(k)) : g.DrawLine(Pens.Black, x(b), y(k), x(k), y(k))
        g.DrawLine(Pens.Black, x(a), y(a), x(a), y(k)) : g.DrawLine(Pens.Black, x(b), y(b), x(b), y(k))
        Dim len = Math.Abs(x(a) - x(k)) + Math.Abs(x(b) - x(k)) + Math.Abs(y(a) - y(k)) + Math.Abs(y(b) - y(k))
        TextBox6.Text = len
        g.Dispose()
    End Sub
    Function check(ByVal a1 As Integer, ByVal a2 As Integer, ByVal a3 As Integer)
        If (a1 > a2 And a1 < a3) Or (a1 < a2 And a1 > a3) Then
            Return 123
        ElseIf (a2 > a1 And a2 < a3) Or (a2 < a1 And a2 > a3) Then
            Return 213
        Else
            Return 312
        End If
    End Function

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.Clear(Color.White)
        Dim nw = 0
        For i = 1 To 3
            g.FillEllipse(Brushes.Black, x(i) - 4, y(i) - 4, 8, 8)
        Next
        If Math.Abs(x(a) - x(k)) > Math.Abs(y(a) - y(k)) Then
            If x(a) > x(k) Then
                g.DrawLine(Pens.Black, x(a), y(a), x(a) - Math.Abs(y(a) - y(k)), y(k)) : g.DrawLine(Pens.Black, x(a) - Math.Abs(y(a) - y(k)), y(k), x(k), y(k))
                nw += Math.Sqrt(((Math.Abs(y(a) - y(k))) ^ 2) + ((y(k) - y(a)) ^ 2))
                nw += Math.Abs(x(a) - Math.Abs(y(a) - y(k)) - x(k))
            Else
                g.DrawLine(Pens.Black, x(a), y(a), x(a) + Math.Abs(y(a) - y(k)), y(k)) : g.DrawLine(Pens.Black, x(a) + Math.Abs(y(a) - y(k)), y(k), x(k), y(k))
                nw += Math.Sqrt(((Math.Abs(y(a) - y(k))) ^ 2) + ((y(k) - y(a)) ^ 2))
                nw += Math.Abs(x(a) + Math.Abs(y(a) - y(k)) - x(k))
            End If
        Else
            g.DrawLine(Pens.Black, x(a), y(k), x(k), y(k)) : g.DrawLine(Pens.Black, x(a), y(a), x(a), y(k))
            nw += Math.Abs(x(a) - x(k)) + Math.Abs(y(k) - y(a))
        End If
        If Math.Abs(x(b) - x(k)) > Math.Abs(y(b) - y(k)) Then
            If x(b) > x(k) Then
                g.DrawLine(Pens.Black, x(b), y(b), x(b) - Math.Abs(y(b) - y(k)), y(k)) : g.DrawLine(Pens.Black, x(b) - Math.Abs(y(b) - y(k)), y(k), x(k), y(k))
                nw += Math.Sqrt(((Math.Abs(y(b) - y(k))) ^ 2) + ((y(k) - y(b)) ^ 2))
                nw += Math.Abs(x(b) - Math.Abs(y(b) - y(k)) - x(k))
            Else
                g.DrawLine(Pens.Black, x(b), y(b), x(b) - Math.Abs(y(b) - y(k)), y(k)) : g.DrawLine(Pens.Black, x(b) - Math.Abs(y(b) - y(k)), y(k), x(k), y(k))
                nw += Math.Sqrt(((Math.Abs(y(b) - y(k))) ^ 2) + ((y(k) - y(b)) ^ 2))
                nw += Math.Abs(x(b) + Math.Abs(y(b) - y(k)) - x(k))
            End If
        Else
            g.DrawLine(Pens.Black, x(b), y(k), x(k), y(k)) : g.DrawLine(Pens.Black, x(b), y(b), x(b), y(k))
            nw += Math.Abs(x(b) - x(k)) + Math.Abs(y(k) - y(b))
        End If
        TextBox5.Text = nw
        Dim ow = Val(TextBox6.Text)
        TextBox4.Text = Format((ow - nw) / ow * 100%, "0.#") & "%"
    End Sub
End Class
