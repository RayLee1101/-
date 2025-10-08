Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test5.txt", OpenMode.Input)
        FileOpen(2, "result5.txt", OpenMode.Output)
        Dim a, b, c, w, k1, k2, k3, k4, k5, k6, k7, ans
        While 1
            Input(1, a) : Input(1, b)
            If a = 0 And b = 0 Then
                Exit While
            ElseIf a > b
                a = c
                a = b
                b = c
            End If
            k1 = Fix((b / 2)) - Fix(((a - 1) / 2))
            k2 = Fix((b / 3)) - Fix(((a - 1) / 3))
            k3 = Fix((b / 5)) - Fix(((a - 1) / 5))
            k4 = Fix((b / 6)) - Fix(((a - 1) / 6))
            k5 = Fix((b / 10)) - Fix(((a - 1) / 10))
            k6 = Fix((b / 15)) - Fix(((a - 1) / 15))
            k7 = Fix((b / 30)) - Fix(((a - 1) / 30))
            ans = k1 + k2 + k3 - k4 - k5 - k6 + k7
            w = w & ans & vbNewLine
        End While
        Print(2, w)
    End Sub
End Class
