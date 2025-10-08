Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test7.txt", OpenMode.Input)
        FileOpen(2, "result7.txt", OpenMode.Output)
        Dim r, n, ans, pi, w, a
        pi = 3.14
        While Not EOF(1)
            Input(1, r) : Input(1, n)
            ans = r * r * Math.Sin(pi / n) * Math.Cos(pi / n) * n + 0.5
            w = w & Fix(ans) & vbNewLine
        End While
        Print(2, w)
    End Sub
End Class
