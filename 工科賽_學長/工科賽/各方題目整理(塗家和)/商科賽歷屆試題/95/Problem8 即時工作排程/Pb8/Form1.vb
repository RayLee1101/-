Public Class Form1
    Private Sub Form1_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test8.txt", OpenMode.Input)
        FileOpen(2, "result8.txt", OpenMode.Output)
        Dim a : Input(1, a)
        Dim w(a, 5), b, c, d, ip, Sta(10), ans, Sta2(10)
        For i = 1 To a
            Input(1, w(i, 1)) : Input(1, w(i, 2)) : Input(1, w(i, 3)) : Input(1, w(i, 4)) : Input(1, w(i, 5))
        Next
        For i = 1 To a
            For j = i To a
                If w(i, 2) > w(j, 2) Then
                    For k = 1 To 5
                        b = w(i, k) : w(i, k) = w(j, k) : w(j, k) = b
                    Next
                End If
            Next
        Next
        Dim t = w(1, 2)
        For i = 1 To a
            ip = 1
            Dim max = 0 : Dim min = 1000 : Dim r
            For j = 1 To a
                If w(j, 2) <= t Then
                    Sta(ip) = j
                    ip += 1
                End If
            Next
            ip -= 1
            For j = 1 To ip
                If w(Sta(j), 5) > max Then
                    max = w(Sta(j), 5)
                End If
            Next
            Dim ip2 = 1
            For j = 1 To ip
                If w(Sta(j), 5) = max Then
                    Sta2(ip2) = Sta(j)
                    ip2 += 1
                End If
            Next
            ip2 -= 1
            For j = 1 To ip2
                If w(Sta2(j), 3) < min Then
                    min = w(Sta2(j), 3)
                    r = j
                End If
            Next
            ans = ans & w(Sta2(r), 1) & " "
            t += w(Sta2(r), 3)
            w(Sta2(r), 2) = 1000
        Next
        Print(2, ans)
    End Sub
End Class
