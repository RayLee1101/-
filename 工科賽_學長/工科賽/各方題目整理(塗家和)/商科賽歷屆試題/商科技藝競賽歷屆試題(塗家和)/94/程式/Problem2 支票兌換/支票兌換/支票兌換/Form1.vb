Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test2.txt", OpenMode.Input)
        FileOpen(2, "result2.txt", OpenMode.Output)
        Dim a, b(5), w, c
        Input(1, a)
        b(1) = Fix(a / 2000)
        a -= (b(1) * 2000)
        b(2) = Fix(a / 1000)
        a -= (b(2) * 1000)
        b(3) = Fix(a / 500)
        a -= (b(3) * 500)
        b(4) = Fix(a / 200)
        a -= (b(4) * 200)
        b(5) = a
        For i = 1 To 5
            c += b(i)
        Next
        w = w & c & vbNewLine
        w = w & "2000  " & b(1) & vbNewLine
        w = w & "1000  " & b(2) & vbNewLine
        w = w & "500    " & b(3) & vbNewLine
        w = w & "200    " & b(4) & vbNewLine
        w = w & "100    " & b(5) & vbNewLine
        Print(2, w)
    End Sub
End Class
