Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out,txt", OpenMode.Output)
        Dim A(8), r, ans(7), b, c, ip, w, k(8)
        For ss = 1 To 2
            r = LineInput(ss)
            For i = 0 To 7
                ans(i) = ""
            Next
            ip = 0
            For i = 0 To 7
                A(i + 1) = Val(r(i))
            Next
            For i = 1 To 8
                ans(0) = ans(0) & A(i)
            Next
            For i = 7 To 1 Step -1
                For j = 1 To 8
                    If A(j) = i Then
                        b = j
                        Exit For
                    End If
                Next
                If b <> 1 Then
                    ip += 1
                    k(1) = A(b)
                    For j = 2 To 8
                        If j <= b Then
                            k(j) = A(j - 1)
                        Else
                            k(j) = A(j)
                        End If
                    Next
                    For j = 1 To 8
                        A(j) = k(j)
                    Next
                    For j = 1 To 8
                        ans(ip) = ans(ip) & A(j)
                    Next
                End If
            Next
            For i = ip To 0 Step -1
                w = w & ans(i) & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
End Class
