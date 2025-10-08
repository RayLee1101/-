Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test5.txt", OpenMode.Input)
        FileOpen(2, "result5.txt", OpenMode.Output)
        Dim a, b, w, c
        Input(1, a)
        Dim S(a), S1(1000)
        For i = 1 To a
            Input(1, S(i))
            S1(S(i)) = i
        Next
        For i = 1 To a
            For j = i + 1 To a
                If S(i) < S(j) Then
                    c = S(i)
                    S(i) = S(j)
                    S(j) = c
                End If
            Next
        Next
        Input(1, b)
        While b <> 0
            If b > a Then
                w = w & "-1" & vbNewLine
            Else
                w = w & S1(S(b)) & vbNewLine
            End If
            Input(1, b)
        End While
        Print(2, w)
    End Sub
End Class
