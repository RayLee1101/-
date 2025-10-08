Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim a, b, c, ans, w, o, f, kk, r
        Dim S(2) As Point
        Dim En(2) As Point
        Dim X(225), Y(255), ip, top
        Dim M(15, 15), M1(15, 15)
        For ss = 1 To 2
            Input(ss, a)
            For i = 1 To 15
                b = LineInput(ss)
                For j = 0 To 14
                    M(i, j + 1) = Val(b(j))
                    M1(i, j + 1) = M(i, j + 1)
                Next
            Next
            c = LineInput(ss)
            Input(ss, S(1).X) : Input(ss, S(1).Y)
            Input(ss, En(1).X) : Input(ss, En(1).Y)
            c = LineInput(ss)
            Input(ss, S(2).X) : Input(ss, S(2).Y)
            Input(ss, En(2).X) : Input(ss, En(2).Y)
            For k = 1 To 2
                For i = 1 To 15
                    For j = 1 To 15
                        M(i, j) = M1(i, j)
                    Next
                Next
                o = 1
                r = 0
                f = -1
                kk = 0
                ans = 0
                ip = 1
                top = 2
                X(ip) = S(k).X
                Y(ip) = S(k).Y
                While ip <= top
                    If X(ip) < 15 Then
                        If M(X(ip) + 1, Y(ip)) = 0 Then
                            X(top) = X(ip) + 1
                            Y(top) = Y(ip)
                            M(X(top), Y(top)) = 1
                            top += 1
                            kk += 1
                        End If
                    End If
                    If Y(ip) < 15 Then
                        If M(X(ip), Y(ip) + 1) = 0 Then
                            X(top) = X(ip)
                            Y(top) = Y(ip) + 1
                            M(X(top), Y(top)) = 1
                            top += 1
                            kk += 1
                        End If
                    End If
                    If X(ip) >= 2 Then
                        If M(X(ip) - 1, Y(ip)) = 0 Then
                            X(top) = X(ip) - 1
                            Y(top) = Y(ip)
                            M(X(top), Y(top)) = 1
                            top += 1
                            kk += 1
                        End If
                    End If

                    If Y(ip) >= 2 Then
                        If M(X(ip), Y(ip) - 1) = 0 Then
                            X(top) = X(ip)
                            Y(top) = Y(ip) - 1
                            M(X(top), Y(top)) = 1
                            top += 1
                            kk += 1
                        End If
                    End If

                    If X(ip) = En(k).X And Y(ip) = En(k).Y Then
                        ans = 1
                        Exit While
                    End If
                    r += 1
                    If r = o Then
                        f += 1
                        o = kk
                        kk = 0
                        r = 0
                    End If
                    ip += 1
                End While
                If ans = 1 And f <= a Then
                    w = w & "TRUE  " & vbNewLine
                Else
                    w = w & "FALSE  " & vbNewLine
                End If
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
End Class
