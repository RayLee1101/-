Public Class Form1
    Dim che() = {0, 7, 4, 1, 8, 5, 2, 9, 6, 3}
    Dim ss As String = "@antu.edu.tw"
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim a, b, c, r, g, w, ip
        ip = 0 : w = ""
        a = TextBox1.Text
        b = TextBox2.Text
        If a <> "" And b <> "" Then
            a = Val(a)
            b = Val(b)
            For i = a To b
                ip += 1
                c = 0
                r = i
                For j = 8 To 1 Step -1
                    g = r Mod 10
                    r = Fix(r / 10)
                    c += g * j
                Next
                r = c Mod 10
                w = w & i & che(r) & ss
                If ip Mod 3 <> 0 Then
                    w = w & "; "
                Else
                    w = w & vbNewLine
                End If
            Next
        End If
        Dim p
        p = TextBox3.Text
        If p <> "" Then
            p = Replace(p, " ", ",")
            Dim da() = Split(p, ",")
            For i = 0 To UBound(da)
                c = da(i)
                r = 0
                For j = 8 To 1 Step -1
                    g = c Mod 10
                    c = Fix(c / 10)
                    r += g * j
                Next
                ip += 1
                c = r Mod 10
                w = w & da(i) & che(c) & ss
                If ip Mod 3 <> 0 Then
                    w = w & "; "
                Else
                    w = w & vbNewLine
                End If
            Next
        End If
        RichTextBox1.Text = w
    End Sub
End Class
