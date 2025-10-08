Public Class Form1
    Dim a, b, w1, w2
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        a = Int(Rnd() * 127)
        b = Int(Rnd() * 127)
        w1 = ""
        w2 = ""
        Call Change_01()
    End Sub
    Private Sub Change_01()
        Dim r, k, c
        r = a
        k = b
        If r > 0 Then
            For i = 1 To 8
                If r <> 0 Then
                    w1 = (r Mod 2) & w1
                    r = Fix(r / 2)
                Else
                    w1 = "0" & w1
                End If
            Next
        Else
            r = r * -1
            For i = 1 To 8
                If r <> 0 Then
                    w1 = r Mod 2 & w1
                    r = Fix(r / 2)
                Else
                    w1 = "0" & w1
                End If
            Next
            w1 = Change_02(w1)
        End If
        If k > 0 Then
            For i = 1 To 8
                If k <> 0 Then
                    w2 = (k Mod 2) & w2
                    k = Fix(k / 2)
                Else
                    w2 = "0" & w2
                End If
            Next
        Else
            k *= -1
            For i = 1 To 8
                If k <> 0 Then
                    w2 = k Mod 2 & w2
                    k = Fix(k / 2)
                Else
                    w2 = "0" & w2
                End If
            Next
            w2 = Change_02(w2)
        End If
        TextBox1.Text = w1
        TextBox2.Text = w2
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call Add()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        End
    End Sub

    Function Change_02(ByVal w As Object)
        Dim ans, k, ans2
        k = 1
        For i = 0 To 7
            If w(i) = "0" Then
                ans = ans & "1"
            Else
                ans = ans & "0"
            End If
        Next
        For i = 7 To 0 Step -1
            If ans(i) = "0" And k = 1 Then
                ans2 = "1" & ans2
                k = 0
            ElseIf ans(i) = "1" And k = 1 Then
                ans2 = "0" & ans2
                k = 1
            ElseIf k = 0 Then
                ans2 = ans(i) & ans2
            End If
        Next
        Return ans2
    End Function

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        TextBox8.Text = a
        TextBox7.Text = b
        Dim d, r, s, w, w3
        d = TextBox3.Text
        If d(0) = "0" Then
            For i = 7 To 1 Step -1
                r += ((Val(d(i))) * (2 ^ (7 - i)))
            Next
        Else
            For i = 7 To 0 Step -1
                If Val(d(i)) = 1 Then
                    s = i
                    Exit For
                End If
            Next
            For i = 0 To 7
                If i < s Then
                    w = w & d(i)
                ElseIf i = s Then
                    w = w & "0"
                Else
                    w = w & "1"
                End If
            Next
            For i = 0 To 7
                If w(i) = "0" Then
                    w3 = w3 & "1"
                Else
                    w3 = w3 & "0"
                End If
            Next
            For i = 7 To 1 Step -1
                r += ((Val(w3(i))) * (2 ^ (7 - i)))
            Next
            r *= -1
        End If
        TextBox6.Text = r
        If a + b <> r Then
            TextBox4.Text = "overflow"
            TextBox5.Text = "不足位"
        End If
    End Sub

    Private Sub Add()
        Dim k As Integer = 0
        Dim g, r, s, ans
        For i = 7 To 0 Step -1
            g = w1(i)
            r = w2(i)
            g = Val(g)
            r = Val(r)
            s = g + r + k
            ans = (s Mod 2) & ans
            k = Fix(s / 2)
        Next
        TextBox3.Text = ans
    End Sub
End Class