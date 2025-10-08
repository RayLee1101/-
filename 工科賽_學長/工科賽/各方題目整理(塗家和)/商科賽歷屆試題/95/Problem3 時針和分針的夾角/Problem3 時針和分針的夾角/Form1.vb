Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test3.txt", OpenMode.Input)
        FileOpen(2, "result3.txt", OpenMode.Output)
        Dim a, b, c, d, h, m, ans
        While 1
            a = LineInput(1)
            For i = 0 To Len(a) - 1
                If a(i) = ":" Then
                    b = i
                    Exit For
                End If
            Next
            h = Val(Mid(a, 1, b + 1))
            m = Val(Mid(a, b + 2, Len(a)))
            ans = Math.Abs((h * 30 + (m / 2)) - (m * 6))
            If ans > 180 Then
                ans = 360 - ans
            End If
            If h = 0 And m = 0 Then
                Exit While
            End If
            ans = Format(ans, "0.000")
            c = c & ans & vbNewLine
        End While
        Print(2, c)
    End Sub
End Class
