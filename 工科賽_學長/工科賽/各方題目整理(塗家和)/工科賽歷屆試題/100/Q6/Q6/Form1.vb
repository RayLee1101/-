Public Class Form1

    Private Sub Label3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label3.Click

    End Sub

    Private Sub TextBox3_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox3.Click
        Randomize()
        Dim a, b
        While a < 16 Or a > 52
            a = Fix(Rnd() * 100)
        End While
        While b < 1 Or b > 8
            b = Fix(Rnd() * 100)
        End While
        T1.Text = a : T2.Text = b & "B"
        T3.Text = "" : T4.Text = "" : T5.Text = "" : T6.Text = ""
    End Sub

    Private Sub TextBox15_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox15.Click
        Randomize()
        Dim str(3)
        str(0) = "KB" : str(1) = "MB" : str(2) = "GB" : str(3) = "TB"
        Dim a, b, c
        c = 4
        While a < 1 Or a > 36728
            a = Fix(Rnd() * 100)
        End While
        While b < 1 Or b > 8
            b = Fix(Rnd() * 100)
        End While
        While c < 0 Or c > 3
            c = Fix(Rnd() * 10)
        End While
        If a < 1024 Then
            T6.Text = a & str(c)
        Else
            T6.Text = a & "TB"
        End If
        T5.Text = b & "B"
        T1.Text = "" : T2.Text = "" : T3.Text = "" : T4.Text = ""
    End Sub

    Private Sub TextBox6_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox6.Click
        Dim a = Val(T1.Text) : Dim b = Val(T2.Text)
        Dim str(3), c, ans
        c = -1
        str(0) = "KB" : str(1) = "MB" : str(2) = "GB" : str(3) = "TB"
        While a > 10
            a -= 10
            c += 1
        End While
        ans = (2 ^ a) * b
        T3.Text = ans & str(c)
    End Sub

    Private Sub TextBox16_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox16.Click
        Dim str(3), d, g, k, p
        str(0) = "KB" : str(1) = "MB" : str(2) = "GB" : str(3) = "TB"
        Dim a = Val(T5.Text) : Dim b = T6.Text : g = Val(T6.Text)
        Dim c = Mid(b, Len(b) - 1, 2)
        For i = 0 To 3
            If c = str(i) Then
                d = i
                Exit For
            End If
        Next
        k = (2 ^ (((d + 1) * 10))) * g / a
        For i = 0 To 32768
            If 2 ^ i > k Then
                p = i
                Exit For
            End If
        Next
        T4.Text = p
    End Sub
End Class
