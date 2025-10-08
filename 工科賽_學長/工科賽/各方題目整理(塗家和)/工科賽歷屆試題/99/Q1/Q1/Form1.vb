Public Class Form1
    Dim a(4) As Integer
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim w, k
        Dim r As Boolean = False
        For i = 1 To 4
A:
            a(i) = Fix(Rnd() * 10)
            If a(i) <= 4 Then
                Dim x As Integer = Fix(Rnd() * 10)
                If x >= 5 Then
                    a(i) *= 10
                End If
            End If
            For j = 1 To i - 1
                If a(i) = a(j) Then
                    r = True
                End If
            Next
            If r = True Or a(i) <= 0 Or a(i) > 40 Then
                r = False
                GoTo A
            End If
        Next
        For i = 1 To 4
            For j = i + 1 To 4
                If a(i) > a(j) Then
                    k = a(i)
                    a(i) = a(j)
                    a(j) = k
                End If
            Next
        Next
        For i = 1 To 40
            If i <> a(1) And i <> a(2) And i <> a(3) And i <> a(4) Then
                w = w & "0"
            Else
                w = w & "1"
            End If
        Next
        TextBox1.Text = w
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim ans, k, p
        k = a(1)
        ans = ans & Ch_two(k - 1) & " "
        For i = 2 To 4
            k = a(i) - a(i - 1)
            ans = ans & Ch_two(k - 1) & " "
        Next
        k = 40 - a(4)
        ans = ans & Ch_two(k - 1)
        TextBox2.Text = ans
        For i = 0 To Len(ans) - 1
            If ans(i) <> " " Then
                p += 1
            End If
        Next
        TextBox3.Text = (p / 40) * 100 & "%"
    End Sub
    Function Ch_two(ByVal a As Integer)
        Dim ans, k
        For i = 1 To 10
            k = a Mod 2
            a = Fix(a / 2)
            ans = k & ans
            If a = 0 Then
                Exit For
            End If
        Next
        Return ans
    End Function
End Class
