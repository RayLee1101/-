Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim a, d, c(21), r, ip, ip2, g(5), ans
        Dim x(16) As String
        Dim b As String
        Dim w As String
        For ss = 1 To 2
            Input(ss, a)
            For t = 1 To a
                Input(ss, b)
                ip = 0 : ip2 = 0 : w = ""
                g(1) = 0 : g(2) = 0 : g(3) = 0 : g(4) = 0 : g(5) = 0
                For i = 0 To 3
                    d = b(i)
                    If d <> "A" And d <> "B" And d <> "C" And d <> "D" And d <> "E" And d <> "F" Then
                        d = Val(d)
                    Else
                        d = Asc(d) - 55
                    End If
                    r = change(d)
                    w = w & r
                Next
                For i = 1 To 21
                    If i = 1 Or i = 2 Or i = 4 Or i = 8 Or i = 16 Then

                    Else
                        c(i) = Val(w(ip))
                        ip += 1
                    End If
                Next
                For i = 1 To 21
                    If c(i) = 1 Then
                        ip2 += 1
                        x(ip2) = change2(i)
                    End If
                Next
                For i = 1 To ip2 Step 1
                    For j = 0 To 4
                        If x(i)(j) = "1" Then
                            g(j + 1) += 1
                        End If
                    Next
                Next
                For i = 5 To 1 Step -1
                    If g(i) Mod 2 = 0 Then
                        ans = ans & "0"
                    Else
                        ans = ans & "1"
                    End If
                Next
                ans = ans & vbNewLine
            Next
            ans = ans & vbNewLine
        Next
        Print(3, ans)
    End Sub
    Function change(ByVal a As Integer)
        Dim ans(4), b
        For i = 4 To 1 Step -1
            ans(i) = a Mod 2
            a = Fix(a / 2)
        Next
        For i = 1 To 4
            b = b & ans(i)
        Next
        Return b
    End Function
    Function change2(ByVal a As Integer)
        Dim ans(5), b
        For i = 5 To 1 Step -1
            ans(i) = a Mod 2
            a = Fix(a / 2)
        Next
        For i = 1 To 5
            b = b & ans(i)
        Next
        Return b
    End Function
End Class
