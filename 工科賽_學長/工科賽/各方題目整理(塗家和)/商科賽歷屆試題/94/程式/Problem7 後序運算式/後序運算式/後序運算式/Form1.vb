Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test7.txt", OpenMode.Input)
        FileOpen(2, "result7.txt", OpenMode.Output)
        Dim a, ip
        Dim Sta(20)
        ip = 1
        a = LineInput(1)
        For i = 1 To Len(a)
            If a(i - 1) = "+" Then
                Sta(ip - 2) = Sta(ip - 2) + Sta(ip - 1)
                ip -= 1
            ElseIf a(i - 1) = "-" Then
                Sta(ip - 2) = Sta(ip - 2) - Sta(ip - 1)
                ip -= 1
            ElseIf a(i - 1) = "*" Then
                Sta(ip - 2) = Sta(ip - 2) * Sta(ip - 1)
                ip -= 1
            ElseIf a(i - 1) = "/" Then
                Sta(ip - 2) = Sta(ip - 2) / Sta(ip - 1)
                ip -= 1
            Else
                Sta(ip) = Asc(a(i - 1)) - 48
                ip += 1
            End If
        Next
        Print(2, Sta(1))
    End Sub
End Class
