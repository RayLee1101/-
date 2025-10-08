Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test2.txt", OpenMode.Input)
        FileOpen(2, "result2.txt", OpenMode.Output)
        Dim a, b, c, d(1000000), r(1000000), max, g, w
        While Not EOF(1)
            Input(1, a) : Input(1, b)
            c = LineInput(1)
            For i = 1 To a
                d(i) = c(i - 1)
            Next
            For i = 1 To a - b
                max = 0
                For j = 1 To a
                    If max < Val(d(j)) Then
                        max = Val(d(j))
                        g = j
                    End If
                Next
                d(g) = -1
                r(i) = g
            Next
            For i = 1 To a - b
                For j = i + 1 To a - b
                    If r(i) > r(j) Then
                        g = r(i)
                        r(i) = r(j)
                        r(j) = g
                    End If
                Next
            Next
            For i = 1 To a - b
                w = w & c(r(i) - 1)
            Next
            w = w & vbNewLine
        End While
        Print(2, w)
    End Sub
End Class
