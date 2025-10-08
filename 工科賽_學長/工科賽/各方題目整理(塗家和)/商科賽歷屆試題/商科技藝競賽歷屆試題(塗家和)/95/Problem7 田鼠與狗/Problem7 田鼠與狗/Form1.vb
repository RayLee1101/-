Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test7.txt", OpenMode.Input)
        FileOpen(2, "result7.txt", OpenMode.Output)
        Dim a, ans, k1, k2, w, j, g
        j = 0
        Dim X1(2), Y1(2), X2(1000), Y2(1000) As Double
        While Not EOF(1)
            If j <> 0 Then
                g = LineInput(1)
            End If
            ans = 0
            Input(1, a) : Input(1, X1(1)) : Input(1, Y1(1)) : Input(1, X1(2)) : Input(1, Y1(2))
            For i = 1 To a
                Input(1, X2(i)) : Input(1, Y2(i))
            Next
            For i = 1 To a
                k1 = Math.Sqrt((X2(i) - X1(1)) ^ 2 + (Y2(i) - Y1(1)) ^ 2)
                k2 = Math.Sqrt((X2(i) - X1(2)) ^ 2 + (Y2(i) - Y1(2)) ^ 2)
                If k2 >= k1 * 2 Then
                    ans = 1
                    w = w & "田鼠可由(" & Format(X2(i), "0.000") & "," & Format(Y2(i), "0.000") & ")的鼠洞逃走" & vbNewLine
                    Exit For
                End If
            Next
            If ans = 0 Then
                w = w & "田鼠無法逃走" & vbNewLine
            End If
            j += 1
        End While
        Print(2, w)
    End Sub
End Class
