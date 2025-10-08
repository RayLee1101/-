Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim a, b, c, s, d, ip, k, top, r, no, w
        Dim M(26, 26), st(100), ans(100), ans2(100)
        For ss = 1 To 2
            For i = 1 To 26
                For j = 1 To 26
                    M(i, j) = 0
                Next
            Next
            Input(ss, a)
            For i = 1 To a
                Input(ss, b) : Input(ss, c)
                If c = "---" Then
                    s = Asc(b) - 64
                Else
                    M((Asc(c) - 64), (Asc(b) - 64)) = 1
                End If
            Next
            ip = 1 : st(1) = s : k = 1 : top = 2
            While ip < top
                d = 0
                For i = 1 To 26
                    If M(st(ip), i) = 1 Then
                        d = 1
                        st(top) = i
                        top += 1
                    End If
                Next
                If d = 0 Then
                    ans(k) = st(ip)
                    k += 1
                End If
                ip += 1
            End While
            For i = 1 To (k - 1)
                r = ans(i)
                no = 0
                While 1
                    For j = 1 To 26
                        If M(j, r) = 1 Then
                            r = j
                            no += 1
                        End If
                    Next
                    If r = s Then
                        Exit While
                    End If
                End While
                ans2(i) = no
            Next
            For i = 1 To k
                w = w & Chr(ans(i) + 64) & " " & ans2(i) & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
End Class
