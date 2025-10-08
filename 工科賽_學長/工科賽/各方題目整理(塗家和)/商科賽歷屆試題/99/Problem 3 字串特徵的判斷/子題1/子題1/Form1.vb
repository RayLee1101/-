Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim a, b(50), c, r(50, 100), d, ans, w
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For ss = 1 To 2
            Input(ss, a)
            c = 0
            While Not EOF(ss)
                c += 1
                b(c) = LineInput(ss)
            End While
            For i = 1 To c
                For j = 0 To Len(b(i)) - 1
                    If Asc(b(i)(j)) >= 65 And Asc(b(i)(j)) <= 90 Then
                        r(i, j) = "*"
                    ElseIf Asc(b(i)(j)) >= 97 And Asc(b(i)(j)) <= 122 Then
                        r(i, j) = "$"
                    ElseIf Asc(b(i)(j)) >= 48 And Asc(b(i)(j)) <= 57 Then
                        r(i, j) = "#"
                    Else
                        r(i, j) = "1"
                    End If
                Next
            Next
            For i = 1 To c
                ans = 0
                For j = 1 To Len(b(i)) - Len(a)
                    For k = j To j + Len(a) - 1
                        d = d & r(i, k)
                    Next
                    If d = a Then
                        ans = 1
                        Exit For
                    End If
                    d = ""
                Next
                If ans = 1 Then
                    w = w & "符合" & vbNewLine
                Else
                    w = w & "不符合" & vbNewLine
                End If
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
End Class
