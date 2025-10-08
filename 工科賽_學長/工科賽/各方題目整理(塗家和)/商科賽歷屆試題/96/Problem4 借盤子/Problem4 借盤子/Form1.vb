Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test4.txt", OpenMode.Input)
        FileOpen(2, "result4.txt", OpenMode.Output)
        Dim a, w
        Dim k(10)
        For i = 1 To 9
            k(i) = 2 ^ (i - 1)
        Next
        k(10) = 489
        Input(1, a)
        While a <> 0
            For i = 10 To 1 Step -1
                If a >= k(i) Then
                    a -= k(i)
                    w = w & i & " "
                End If
            Next
            w = w & vbNewLine
            Input(1, a)
        End While
        Print(2, w)
    End Sub
End Class
