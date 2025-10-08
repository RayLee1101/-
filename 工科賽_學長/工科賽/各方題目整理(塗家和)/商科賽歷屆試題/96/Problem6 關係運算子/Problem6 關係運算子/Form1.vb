Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "test6.txt", OpenMode.Input)
        FileOpen(2, "result6.txt", OpenMode.Output)
        Dim a, b, w
        Input(1, a) : Input(1, b)
        While a <> 0 And b <> 0
            If a > b Then
                w = w & ">" & vbNewLine
            ElseIf a < b Then
                w = w & "<" & vbNewLine
            Else
                w = w & "=" & vbNewLine
            End If
            Input(1, a) : Input(1, b)
        End While
        Print(2, w)
    End Sub
End Class
