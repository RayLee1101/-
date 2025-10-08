Public Class Form1
    Dim data(9, 25), ip(9)
    Dim p(9) As PictureBox
    Dim time = 0
    Dim mode = 0
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        mode = 0
        For i = 0 To 9
            ip(i) = -1
        Next
        Dim k(10), w
        For i = 1 To 10
A:
            k(i) = Fix(Rnd() * 100)
            For j = 1 To i - 1
                If k(i) = k(j) Then
                    GoTo A
                End If
            Next
            w = w & k(i) & ","
        Next
        w = Mid(w, 1, Len(w) - 1)
        TextBox1.Text = w
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        time = 0
        mode = 0
        For i = 0 To 9
            ip(i) = -1
        Next
        Timer1.Start()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        time = 0
        mode = 0
        For i = 0 To 9
            ip(i) = -1
        Next
        Call ans()
    End Sub
    Sub sort()
        Dim g() = Split(TextBox1.Text, ",")
        For i = 0 To UBound(g)
            If Len(g(i)) > mode Then
                mode = Len(g(i))
            End If
            ip(Val(g(i)) Mod 10) += 1
            data(Val(g(i)) Mod 10, ip(Val(g(i)) Mod 10)) = g(i)
        Next
    End Sub
    Sub sort2()
        For i = 0 To 9
            For j = ip(i) To 0 Step -1
                Dim k = data(i, j)
                ip(i) -= 1
                For s = j To 9
                    data(i, s) = data(i, s + 1)
                Next
                ip(Fix(k / (10 ^ (time - 1))) Mod 10) += 1
                data(Fix(k / (10 ^ (time - 1)) Mod 10), ip(Fix(k / (10 ^ (time - 1))) Mod 10)) = k
                Next
            Next
    End Sub
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        mode = 0
        For i = 0 To 9
            ip(i) = -1
        Next
        p(0) = P0 : p(1) = P1 : p(2) = P2 : p(3) = P3 : p(4) = P4 : p(5) = P5
        p(6) = P6 : p(7) = P7 : p(8) = P8 : p(9) = P9
    End Sub
    Sub draw(ByVal g As Graphics, ByVal num As Integer)
        g.Clear(Color.White)
        g.DrawEllipse(Pens.Black, 10, 15, 60, 30)
        g.DrawString(num, Label1.Font, Brushes.Red, 35, 25)
        If ip(num) >= 0 Then
            g.DrawLine(Pens.Black, 40, 45, 40, 55)
            For i = 0 To ip(num)
                g.DrawRectangle(Pens.Black, 10, 55 + ((i) * 32), 60, 30)
                g.DrawString(data(num, i), Label1.Font, Brushes.Red, 30, 65 + ((i) * 32))
            Next
        End If
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        time += 1
        If time = 1 Then
            Call sort()
            For i = 0 To 9
                Dim g As Graphics = p(i).CreateGraphics
                Call draw(g, i)
            Next
        ElseIf time = mode + 1 Then
            Call ans()
            time = 0
            Timer1.Stop()
        Else
            Call sort2()
            For i = 0 To 9
                Dim g As Graphics = p(i).CreateGraphics
                Call draw(g, i)
            Next
        End If
    End Sub
    Sub ans()
        Dim rd() = Split(TextBox1.Text, ",")
        For i = 0 To UBound(rd)
            For j = i + 1 To UBound(rd)
                If Val(rd(i)) > Val(rd(j)) Then
                    Dim k = rd(i)
                    rd(i) = rd(j)
                    rd(j) = k
                End If
            Next
        Next
        TextBox2.Text = Join(rd, ",")
    End Sub
End Class
