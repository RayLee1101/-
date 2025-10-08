Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim p(4, 2)
        Dim obt(4) As TextBox
        obt(1) = T1 : obt(2) = T2 : obt(3) = T3 : obt(4) = T4
        For i = 1 To 4
            Dim org() = Split(obt(i).Text, ",")
            p(i, 1) = Val(org(0))
            p(i, 2) = Val(org(1))
        Next
        Dim m1 = (p(2, 2) - p(1, 2)) / (p(2, 1) - p(1, 1))
        Dim m2 = (p(4, 2) - p(3, 2)) / (p(4, 1) - p(3, 1))
        If m1 <> m2 Then
            Dim o As Boolean = False
            Dim k1 = m1 * p(1, 1) - p(1, 2)
            Dim k2 = m2 * p(3, 1) - p(3, 2)
            Dim ax = (k2 - k1) / (m2 - m1)
            Dim ay = m1 * ax - k1
            If ax >= Math.Min(p(1, 1), p(2, 1)) And ax <= Math.Max(p(1, 1), p(2, 1)) Then
                If ay >= Math.Min(p(1, 2), p(2, 2)) And ay <= Math.Max(p(1, 2), p(2, 2)) Then
                    o = True
                End If
            End If
            If o = True Then
                T5.Text = "相交"
                T6.Text = Math.Round(ax, 3) & "," & Math.Round(ay, 3)
            Else
                T5.Text = "未相交"
            End If
        Else
            T5.Text = "未相交"
        End If
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.DrawLine(Pens.Black, 0, 150, 400, 150)
        g.DrawLine(Pens.Black, 200, 0, 200, 300)
        For i = 0 To 8
            g.FillEllipse(Brushes.Black, 50 * i - 2, 148, 5, 5)
        Next
        For i = 0 To 6
            g.FillEllipse(Brushes.Black, 198, 50 * i - 2, 5, 5)
        Next
        g.DrawLine(Pens.Black, CInt(p(1, 1) * 5 + 200), CInt(150 - (p(1, 2) * 5)), CInt(p(2, 1) * 5 + 200), CInt(150 - (p(2, 2) * 5)))
        g.DrawLine(Pens.Black, CInt(p(3, 1) * 5 + 200), CInt(150 - (p(3, 2) * 5)), CInt(p(4, 1) * 5 + 200), CInt(150 - (p(4, 2) * 5)))
    End Sub

    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox1.Click

    End Sub
End Class
