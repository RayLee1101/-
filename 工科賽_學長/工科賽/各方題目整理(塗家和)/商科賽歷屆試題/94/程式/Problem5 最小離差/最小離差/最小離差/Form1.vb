Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test5.txt", OpenMode.Input)
        FileOpen(2, "result5.txt", OpenMode.Output)
        Dim a, S(50), G(49), b, c, d, w, ans, x1, x2
        c = 0
        Input(1, a)
        For i = 1 To a
            Input(1, S(i))
        Next
        For i = 1 To a
            For j = i To a
                If S(i) > S(j) Then
                    b = S(i)
                    S(i) = S(j)
                    S(j) = b
                End If
            Next
        Next
        For i = 1 To a - 1
            G(i) = S(i + 1) - S(i)
            If G(i) > c Then
                d = i
                c = G(i)
            End If
        Next
        For i = 1 To d
            w = w & S(i) & " "
            x1 += S(i)
        Next
        w = w & vbNewLine
        For i = (d + 1) To a
            w = w & S(i) & " "
            x2 += S(i)
        Next
        w = w & vbNewLine
        x1 = x1 / d
        x2 = x2 / (a - d)
        For i = 1 To a
            If i <= d Then
                ans += Math.Abs(x1 - S(i))
            Else
                ans += Math.Abs(x2 - S(i))
            End If
        Next
        w = w & ans
        Print(2, w)
    End Sub
End Class
