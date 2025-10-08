Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test6.txt", OpenMode.Input)
        FileOpen(2, "result6.txt", OpenMode.Output)
        Dim a, b(50), c, ans, w
        While 1
            Input(1, a)
            If a = 0 Then
                Exit While
            Else
                ans = 0
                For i = 1 To a
                    Input(1, b(i))
                    c += b(i)
                Next
                c /= a
                For i = 1 To a
                    If b(i) > c Then
                        ans += b(i) - c
                    End If
                Next
                w = w & ans & vbNewLine
            End If
        End While
        Print(2, w)
    End Sub
End Class
