Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "test7.txt", OpenMode.Input)
        FileOpen(2, "result.txt", OpenMode.Output)
        Dim a, b, c, w, d
        Input(1, a) : Input(1, b)
        For i = 1 To b
            c = LineInput(1)
            For j = 0 To Len(c) - 1
                d = Asc(c(j)) - a
                w = w & Chr(d)
            Next
            w = w & vbNewLine
        Next
        Print(2, w)
    End Sub
End Class
