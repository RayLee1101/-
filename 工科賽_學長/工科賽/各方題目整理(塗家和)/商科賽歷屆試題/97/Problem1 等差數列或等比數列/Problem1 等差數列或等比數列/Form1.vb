Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test1.txt", OpenMode.Input)
        FileOpen(2, "result.txt", OpenMode.Output)
        Dim a, b(4), w, c, d, ans
        Input(1, a)
        For i = 1 To a
            ans = 0
            For j = 1 To 4
                Input(1, b(j))
            Next
            c = b(2) - b(1)
            For j = 1 To 3
                If b(j + 1) - b(j) <> c Then
                    ans = 1
                End If
            Next
            If ans = 0 Then
                w = w & "A" & c & vbNewLine
            Else
                w = w & "G" & b(2) / b(1) & vbNewLine
            End If
        Next
        Print(2, w)
    End Sub
End Class
