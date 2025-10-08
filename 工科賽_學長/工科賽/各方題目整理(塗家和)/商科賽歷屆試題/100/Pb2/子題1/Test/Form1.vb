Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim a, b, c, ans, w, f, t, k, o, s, jj
        Dim top, ip
        Dim X(255), Y(255)
        Dim M(16, 16) As Integer
        For ss = 1 To 2
            For g = 1 To 2
                If g = 1 Then
                    Input(ss, a)
                Else
                    jj = LineInput(ss)
                End If
                For i = 1 To 15
                    b = LineInput(ss)
                    For j = 0 To 14
                        M(i, j + 1) = Val(b(j))
                    Next
                Next
                For h = 1 To 255
                    X(h) = 0 : Y(h) = 0
                Next
                X(1) = 1
                Y(1) = 1
                ans = 0
                c = 0 : f = 0
                ip = 1 : top = 2 : t = 1 : k = 0 : o = 0
                While ip <= top
                    If X(ip) < 15 Then
                        If M(X(ip) + 1, Y(ip)) = 0 Then

                            X(top) = X(ip) + 1
                            Y(top) = Y(ip)
                            M(X(top), Y(top)) = 1
                            w = w & "X(" & top & ")=" & X(top) & "  Y(" & top & ")=" & Y(top) & "  ip = " & ip & vbNewLine
                            If X(top) = 15 And Y(top) = 15 Then
                                ans = 1
                                Exit While
                            End If

                            top += 1

                            k += 1
                        End If
                    End If
                    If Y(ip) < 15 Then
                        If M(X(ip), Y(ip) + 1) = 0 Then

                            X(top) = X(ip)
                            Y(top) = Y(ip) + 1
                            M(X(top), Y(top)) = 1
                            w = w & "X(" & top & ")=" & X(top) & "  Y(" & top & ")=" & Y(top) & "  ip = " & ip & vbNewLine
                            If X(top) = 15 And Y(top) = 15 Then
                                ans = 1
                                Exit While
                            End If

                            top += 1

                            k += 1
                        End If
                    End If
                    If X(ip) >= 2 Then
                        If M(X(ip) - 1, Y(ip)) = 0 Then

                            X(top) = X(ip) - 1
                            Y(top) = Y(ip)
                            M(X(top), Y(top)) = 1
                            w = w & "X(" & top & ")=" & X(top) & "  Y(" & top & ")=" & Y(top) & "  ip = " & ip & vbNewLine
                            If X(top) = 15 And Y(top) = 15 Then
                                ans = 1
                                Exit While
                            End If

                            top += 1

                            k += 1
                        End If
                    End If
                    If Y(ip) >= 2 Then
                        If M(X(ip), Y(ip) - 1) = 0 Then

                            X(top) = X(ip)
                            Y(top) = Y(ip) - 1
                            M(X(top), Y(top)) = 1
                            w = w & "X(" & top & ")=" & X(top) & "  Y(" & top & ")=" & Y(top) & "  ip = " & ip & vbNewLine
                            If X(top) = 15 And Y(top) = 15 Then
                                ans = 1
                                Exit While
                            End If

                            top += 1

                            k += 1
                        End If
                    End If
                    ip += 1
                    o += 1
                    If o = t Then
                        f += 1
                        o = 0
                        t = k
                        k = 0
                    End If
                End While
                If ans = 1 And f <= a Then
                    s = s & "TRUE" & vbNewLine
                Else
                    s = s & "FALSE" & vbNewLine
                End If
            Next
            s = s & vbNewLine
        Next
        Print(3, s)
    End Sub

    Private Sub RichTextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
End Class
