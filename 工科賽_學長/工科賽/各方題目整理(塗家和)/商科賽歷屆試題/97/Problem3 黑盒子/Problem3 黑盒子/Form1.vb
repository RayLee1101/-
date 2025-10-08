Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test3.txt", OpenMode.Input)
        FileOpen(2, "result3.txt", OpenMode.Output)
        Dim a, b, c, ip, r, w, d(1000)
        ip = 1
        While Not EOF(1)
            Input(1, a)
            If a <> "Clean" And a <> "END" Then
                Input(1, b)
            End If
            If a = "Insert" Then
                d(ip) = b
                ip += 1
            ElseIf a = "Inquire" Then
                If b < ip Then
                    For i = 1 To ip - 1
                        For j = i + 1 To ip - 1
                            If d(i) < d(j) Then
                                r = d(i)
                                d(i) = d(j)
                                d(j) = r
                            End If
                        Next
                    Next
                    w = w & d(b) & vbNewLine
                End If
            ElseIf a = "Clean" Then
                ip = 1
            ElseIf a = "END" Then
                Exit While
            End If
        End While
        Print(2, w)
    End Sub
End Class
