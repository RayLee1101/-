Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim a, b, c, d(120), g, x, y, r, xx
        g = 0 : y = 0 : xx = 0
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For ss = 1 To 2
            While Not EOF(ss)
                a = LineInput(ss)
                ss = Replace(ss, " ", "")
                b = Len(a)
                For i = 0 To b - 1
                    If a(i) = "-" Or a(i) = "+" Then
                        d(g) = i
                        g += 1
                    ElseIf a(i) = "="
                        r = g
                        d(g) = i
                        xx += 1
                    End If
                    If xx = 2 Then
                        g += 1
                        xx = 0
                    End If
                Next
                d(g) = Len(a)
                x = Val(Mid(a, 1, d(0)))
                '    c = c & "r=" & r & "g=" & g & vbNewLine
                ' For i = 0 To g
                ' c = c & "i=" & i & "d(i)=" & d(i) & vbNewLine
                'Next
                For i = 0 To g - 1
                    If i < r Then
                        If a(d(i)) = "+" Then
                            x += Val(Mid(a, d(i) + 2, d(i + 1) - d(i) - 1))
                        Else
                            x -= Val(Mid(a, d(i) + 2, d(i + 1) - d(i) - 1))
                        End If
                    Else
                        If a(d(i)) = "+" Or a(d(i)) = "=" Then
                            y += Val(Mid(a, d(i) + 2, d(i + 1) - d(i)))
                        Else
                            y -= Val(Mid(a, d(i) + 2, d(i + 1) - d(i)))
                        End If
                    End If
                Next
                If x = y Then
                    c = c & "True"
                Else
                    c = c & "False"
                End If
                c = c & vbNewLine
                g = 0 : y = 0 : xx = 0
            End While
            c = c & vbNewLine
        Next
        Print(3, c)
        FileClose(3)
    End Sub
End Class
