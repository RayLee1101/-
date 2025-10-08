Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test6.txt", OpenMode.Input)
        FileOpen(2, "result6.txt", OpenMode.Output)
        Dim a, b, c, w
        While Not EOF(1)
            Dim d(2000), ip, ans
            ip = 1 : ans = 0
            Input(1, a) : Input(1, b)
            For i = 1 To Fix(Math.Sqrt(a))
                If a Mod i = 0 Then
                    d(ip) = i
                    d(ip + 1) = (a / i)
                    ip += 2
                End If
            Next
            ip -= 2
            For i = 1 To ip
                If d(i) Mod b = 0 Then
                    ans += 1
                End If
            Next
            w = w & ans & vbNewLine
        End While
        Print(2, w)
    End Sub
End Class
