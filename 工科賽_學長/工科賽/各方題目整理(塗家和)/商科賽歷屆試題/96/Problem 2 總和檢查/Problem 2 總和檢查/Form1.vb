Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test2.txt", OpenMode.Input)
        FileOpen(2, "result2.txt", OpenMode.Output)
        Dim a, b(100), c, ans, w
        Input(1, a)
        For i = 1 To a
            Input(1, b(i))
        Next
        Input(1, c)
        While c <> 0
            ans = 0
            For i = 1 To a
                For j = i + 1 To a
                    If b(i) + b(j) = c Then
                        ans = 1
                        Exit For
                    End If
                Next
                If ans = 1 Then
                    Exit For
                End If
            Next
            If ans = 0 Then
                w = w & "-1" & vbNewLine
            Else
                w = w & "1" & vbNewLine
            End If
            Input(1, c)
        End While
        Print(2, w)
    End Sub
End Class
