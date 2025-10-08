Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim a, b, c, w, ans, jj, g
        Dim K(39)
        For ss = 1 To 2
            Input(ss, a)
            For r = 1 To a

                For i = 1 To 39
                    K(i) = 0
                Next

                w = 0 : g = 0
                If r <> 1 Then
                    jj = LineInput(ss)
                End If
                Input(ss, b)

                For s = 1 To b * 5
                    Input(ss, c)
                    K(c) += 1
                    If K(c) > w Then
                        w = K(c)
                    End If
                Next

                For i = 1 To 39
                    If K(i) = w Then
                        If i < 10 Then
                            If g = 0 Then
                                ans = ans & "0" & i
                                g = 1
                            Else
                                ans = ans & ",0" & i
                            End If
                        Else
                            If g = 0 Then
                                ans = ans & i
                                g = 1
                            Else
                                ans = ans & "," & i
                            End If
                        End If
                    End If
                Next
                If a > 1 Then
                    ans = ans & vbNewLine
                End If
            Next
            ans = ans & vbNewLine
        Next
        Print(3, ans)
    End Sub
End Class
