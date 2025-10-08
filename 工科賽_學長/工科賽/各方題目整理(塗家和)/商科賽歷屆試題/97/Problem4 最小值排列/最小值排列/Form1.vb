Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test4.txt", OpenMode.Input)
        FileOpen(2, "result4.txt", OpenMode.Output)
        Dim a, b, s()
        While Not EOF(1)
            s = LineInput(1).Split(" ")
            For i = 0 To UBound(s)

            Next
        End While
    End Sub
    Private Function ilen(ByVal a As Integer)
        For i = 1 To 1000
            a = a / 10
            If a <= 0 Then
                Return i
            End If
        Next
    End Function

End Class
