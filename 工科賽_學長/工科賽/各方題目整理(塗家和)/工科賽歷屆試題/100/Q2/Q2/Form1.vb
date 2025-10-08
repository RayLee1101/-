Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim a, b, c
        a = TextBox1.Text
        b = InStr(a, "/")
        c = Mid(a, b + 1, Len(a) - b + 1)
        c = Val(c)
        a = Mid(a, 1, b - 1)
        Dim data() = Split(a, ".")
        Dim data2() = Split(a, ".")
        Dim r, k As Integer
        r = Fix(c / 8)
        k = c - (8 * r)
        Dim s
        s = Ch_two(Val(data2(r)))
        s = Mid(s, 1, k)
        For i = Len(s) To 7
            s = s & "0"
        Next
        s = Ch_ten(Val(s))
        data2(r) = s
        For i = r + 1 To 3
            data2(i) = 0
        Next
        TextBox2.Text = data2(0) & "." & data2(1) & "." & data2(2) & "." & data2(3)
        Dim ans3
        ans3 = 2 ^ (32 - c) - 2
        TextBox4.Text = ans3
        Dim ma, w
        Dim p As Integer = 0
        ma = 32 - c
        r = Fix(ma / 8)
        k = ma Mod 8
        Dim data3(3)
        data3(0) = 0 : data3(1) = 0 : data3(2) = 0 : data3(3) = 0
        For i = 1 To r
            data3(4 - i) = 255
        Next
        For i = 1 To k
            p = p * 10 + 1
        Next
        p = Ch_ten(p)
        data3(3 - r) = p
        For i = 0 To 3
            w = w & data2(i) + data3(i)
            If i < 3 Then
                w = w & "."
            End If
        Next
        TextBox3.Text = w
    End Sub
    Function Ch_two(ByVal a As Integer)
        Dim ans
        For i = 1 To 8
            ans = (a Mod 2) & ans
            a = Fix(a / 2)
            If a = 0 Then
                Exit For
            End If
        Next
        For i = Len(ans) To 7
            ans = "0" & ans
        Next
        Return ans
    End Function
    Function Ch_ten(ByVal a As Integer)
        Dim ans, k
        For i = 0 To 7
            k = a Mod 10
            a = Fix(a / 10)
            ans += (k * (2 ^ i))
            If a = 0 Then
                Exit For
            End If
        Next
        Return ans
    End Function
End Class
