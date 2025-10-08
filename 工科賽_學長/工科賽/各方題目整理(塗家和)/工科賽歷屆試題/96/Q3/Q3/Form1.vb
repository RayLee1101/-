Public Class Form1
    Dim mode = 1
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If mode = 1 Then
            mode = 0
        Else
            mode = 1
        End If
        If mode = 1 Then
            TextBox4.Text = "R" : TextBox5.Text = "G" : TextBox6.Text = "B"
            TextBox8.Text = "H" : TextBox7.Text = "S" : TextBox2.Text = "I"
        Else
            TextBox4.Text = "H" : TextBox5.Text = "S" : TextBox6.Text = "I"
            TextBox8.Text = "R" : TextBox7.Text = "G" : TextBox2.Text = "B"
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim R(3), G(3), B(3), H(3), S(3), I(3)
        If mode = 1 Then
            R(1) = Val(TextBox17.Text) : R(2) = Val(TextBox31.Text) : R(3) = Val(TextBox24.Text)
            G(1) = Val(TextBox16.Text) : G(2) = Val(TextBox30.Text) : G(3) = Val(TextBox23.Text)
            B(1) = Val(TextBox15.Text) : B(2) = Val(TextBox29.Text) : B(3) = Val(TextBox22.Text)
        Else
            H(1) = Val(TextBox17.Text) : H(2) = Val(TextBox31.Text) : H(3) = Val(TextBox24.Text)
            S(1) = Val(TextBox16.Text) : S(2) = Val(TextBox30.Text) : S(3) = Val(TextBox23.Text)
            I(1) = Val(TextBox15.Text) : I(2) = Val(TextBox29.Text) : I(3) = Val(TextBox22.Text)
        End If
        If mode = 1 Then
            For ss = 1 To 3
                Dim r1, g1, b1, h1, s1, i1
                r1 = R(ss) / (R(ss) + G(ss) + B(ss))
                g1 = G(ss) / (R(ss) + G(ss) + B(ss))
                b1 = B(ss) / (R(ss) + G(ss) + B(ss))
                If b1 <= g1 Then
                    h1 = Math.Acos((0.5 * (r1 + r1 - g1 - b1)) / Math.Sqrt((r1 - g1) ^ 2 + ((r1 - b1) * (g1 - b1))))
                Else
                    h1 = 2 * Math.PI - Math.Acos((0.5 * (r1 + r1 - g1 - b1)) / Math.Sqrt((r1 - g1) ^ 2 + ((r1 - b1) * (g1 - b1))))
                End If
                s1 = 1 - (3 * Math.Min(r1, Math.Min(g1, b1)))
                i1 = (R(ss) + G(ss) + B(ss)) / (3 * 255)
                H(ss) = h1 * (180 / Math.PI)
                S(ss) = s1 * 255
                I(ss) = i1 * 255
            Next
            TextBox14.Text = H(1) : TextBox13.Text = S(1) : TextBox12.Text = I(1)
            TextBox28.Text = H(2) : TextBox27.Text = S(2) : TextBox26.Text = I(2)
            TextBox21.Text = H(3) : TextBox20.Text = S(3) : TextBox19.Text = I(3)
        Else
            For ss = 1 To 3
                Dim x, y, z, h1, s1, i1
                h1 = H(ss) * (Math.PI / 180)
                s1 = S(ss) / 255
                i1 = I(ss) / 255
                If h1 < (2 * Math.PI) / 3 Then
                    x = i1 * (1 - s1)
                    y = i1 * (1 + ((s1 * Math.Cos(h1)) / (Math.Cos(Math.PI / (3 - h1)))))
                    z = (3 * i1) - (x + y)
                    B(ss) = x : R(ss) = y : G(ss) = z
                ElseIf h1 >= (2 * Math.PI) / 3 And h1 < (4 * Math.PI) / 3 Then
                    h1 -= (2 * Math.PI) / 3
                    x = i1 * (1 - s1)
                    y = i1 * (1 + ((s1 * Math.Cos(h1)) / (Math.Cos(Math.PI / (3 - h1)))))
                    z = (3 * i1) - (x + y)
                    R(ss) = x : G(ss) = y : B(ss) = z
                ElseIf h1 >= (4 * Math.PI) / 3 And h1 < 2 * Math.PI Then
                    h1 -= (4 * Math.PI) / 3
                    x = i1 * (1 - s1)
                    y = i1 * (1 + ((s1 * Math.Cos(h1)) / (Math.Cos(Math.PI / (3 - h1)))))
                    z = (3 * i1) - (x + y)
                    G(ss) = x : B(ss) = y : R(ss) = z
                End If
            Next
            TextBox14.Text = R(1) : TextBox13.Text = G(1) : TextBox12.Text = B(1)
            TextBox28.Text = R(2) : TextBox27.Text = G(2) : TextBox26.Text = B(2)
            TextBox21.Text = R(3) : TextBox20.Text = G(3) : TextBox19.Text = B(3)
        End If

    End Sub
End Class
