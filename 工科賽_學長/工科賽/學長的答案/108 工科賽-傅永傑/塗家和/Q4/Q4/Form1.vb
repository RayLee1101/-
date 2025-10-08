Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim r() = Split(T1.Text, " ")
        Dim data(8)
        For i = 0 To 3
            Dim ps = Split(r(i), ",")
            data(i * 2 + 1) = ps(0)
            data(i * 2 + 2) = ps(1)
        Next
        Dim L1(2), L2(2) As Point
        L1(1) = New Point(Val(data(1)), Val(data(2)))
        L1(2) = New Point(Val(data(3)), Val(data(4)))
        L2(1) = New Point(Val(data(5)), Val(data(6)))
        L2(2) = New Point(Val(data(7)), Val(data(8)))
        Dim m1, m2
        Dim a1, a2
        Dim b1, b2
        Dim c1, c2
        If (L1(2).X - L1(1).X) <> 0 Then
            m1 = (L1(2).Y - L1(1).Y) / (L1(2).X - L1(1).X)
            a1 = m1
            b1 = -1
            c1 = -(L1(1).X * m1 - L1(1).Y)
        Else
            a1 = 1
            b1 = 0
            c1 = (-L1(1).X)
            m1 = "不存在"
        End If
        If (L2(2).X - L2(1).X) <> 0 Then
            m2 = (L2(2).Y - L2(1).Y) / (L2(2).X - L2(1).X)
            a2 = m2
            b2 = -1
            c2 = -(L2(1).X * m2 - L2(1).Y)
        Else
            a2 = 1
            b2 = 0
            c2 = (-L2(1).X)
            m2 = "不存在"
        End If
        Dim g As Graphics = P1.CreateGraphics
        g.Clear(Color.White)
        g.DrawLine(Pens.Black, 30, 400, 30, 0)
        g.DrawLine(Pens.Black, 30, 400, 430, 400)
        For i = -10 To 10
            g.DrawLine(Pens.Black, 30, CInt(400 - ((i + 10) / 20 * 400)), 25, CInt(400 - ((i + 10) / 20 * 400)))
            g.DrawLine(Pens.Black, 30 + CInt((((i + 10) / 20) * 400)), 400, CInt(30 + (((i + 10) / 20) * 400)), 405)
            If i Mod 5 = 0 Then
                g.DrawString(i, Label1.Font, Brushes.Black, 5, CInt(400 - ((i + 10) / 20 * 400)))
                g.DrawString(i, Label1.Font, Brushes.Black, 10 + CInt((((i + 10) / 20) * 400)), 410)
            End If
        Next
        If IsNumeric(m1) Then
            Dim sy1 = (-10 * a1 + c1) / (-1 * b1) : Dim sy2 = (10 * a1 + c1) / (-1 * b1)
            g.DrawLine(Pens.Red, 30, CInt(200 - (sy1 / 10 * 200)), 430, CInt(200 - (sy2 / 10 * 200)))
        Else
            g.DrawLine(Pens.Red, 230 + CInt((-c1 / 10 * 200)), 400, CInt(230 + (-c1 / 10 * 200)), 0)
        End If
        If IsNumeric(m2) Then
            Dim sy3 = (-10 * a2 + c2) / (-1 * b2) : Dim sy4 = (10 * a2 + c2) / (-1 * b2)
            g.DrawLine(Pens.Orange, 30, CInt(200 - (sy3 / 10 * 200)), 430, CInt(200 - (sy4 / 10 * 200)))
        Else
            g.DrawLine(Pens.Red, 230 + CInt((-c2 / 10 * 200)), 400, CInt(230 + (-c2 / 10 * 200)), 0)
        End If
        If IsNumeric(m1) And IsNumeric(m2) Then
            If a2 <> 0 And b2 <> 0 And c2 <> 0 Then
                If (a1 / a2) <> (b1 / b2) Then
                    Ls1.Text = "交於一點"
                ElseIf (a1 / a2) = (b1 / b2) And (a1 / a2) = (c1 / c2) Then
                    Ls1.Text = "重合"
                ElseIf (a1 / a2) = (b1 / b2) And (a1 / a2) <> (c1 / c2) Then
                    Ls1.Text = "平行"
                End If
            Else
                If (a2 = 0 And a1 <> 0) Or (a2 <> 0 And a1 = 0) Then
                    Ls1.Text = "交於一點"
                Else
                    If c1 = c2 Then
                        Ls1.Text = "重合"
                    Else
                        Ls1.Text = "平行"
                    End If
                End If
            End If
        Else
            If (IsNumeric(m1) And (Not IsNumeric(m2))) Or (IsNumeric(m2) And (Not IsNumeric(m1))) Then
                Ls1.Text = "交於一點"
            ElseIf (Not IsNumeric(m1)) And (Not IsNumeric(m2)) Then
                If c1 = c2 Then
                    Ls1.Text = "重合"
                Else
                    Ls1.Text = "平行"
                End If
            End If
        End If
        Ls1.Visible = True
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
