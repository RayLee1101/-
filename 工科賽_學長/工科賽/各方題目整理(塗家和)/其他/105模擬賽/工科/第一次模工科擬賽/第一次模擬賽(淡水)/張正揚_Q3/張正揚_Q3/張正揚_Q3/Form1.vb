Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        TextBox1.Text = ""
        Dim a(40)
        For i = 1 To 40
            a(i) = 0
        Next
        Dim x
        For i = 1 To 4
            Randomize()
            Do
                x = Int(Rnd() * 40) + 1
            Loop Until a(x) = 0
            a(x) = 1
        Next
        For i = 1 To 40
            TextBox1.Text = TextBox1.Text & a(i)
        Next

      
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim n, t(4), tg(5)
        n = 1
        TextBox2.Text = ""
        For i = 1 To 40
            If Val(Mid(TextBox1.Text, i, 1)) = 1 Then
                t(n) = i
                n = n + 1
            End If
        Next
        tg(1) = t(1) - 1
        tg(2) = t(2) - t(1) - 1
        tg(3) = t(3) - t(2) - 1
        tg(4) = t(4) - t(3) - 1
        Dim nn
        If t(4) = 40 Then
            nn = 4
        Else
            tg(5) = 40 - t(4)
            nn = 5
        End If

        Dim x, y
        For i = 1 To nn
            x = tg(i)
            y = ""
            Do
                y = y & x Mod 2
                x = x \ 2
            Loop Until x = 0
            y = StrReverse(y)
            TextBox2.Text = TextBox2.Text & y & " "
        Next
        TextBox2.Text = Trim(TextBox2.Text)
        TextBox3.Text = Len(TextBox2.Text) / 40 * 100 & "%"
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        End
    End Sub
End Class
