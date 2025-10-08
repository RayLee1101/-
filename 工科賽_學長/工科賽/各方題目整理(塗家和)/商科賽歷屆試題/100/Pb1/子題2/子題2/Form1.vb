Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim a, b, c, ip, ip2
        Dim M(50), N(50)
        For ss = 1 To 1
            For r = 1 To 4
                a = LineInput(ss)
                ip = 0
                For i = 0 To Len(a) - 1
                    If Asc(a(i)) < 47 Then
                        ip += 1
                        M(ip) = i
                    ElseIf Asc(a(i)) > 58 Then
                        b = i
                    End If
                Next
                For i = 1 To ip

                Next
            Next
        Next
    End Sub
End Class
