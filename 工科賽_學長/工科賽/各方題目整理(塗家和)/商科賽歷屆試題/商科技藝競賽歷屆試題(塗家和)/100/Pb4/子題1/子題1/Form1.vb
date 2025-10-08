Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim a, b, c, d, w
        Dim K(5)
        For ss = 1 To 2
            For i = 1 To 5
                K(i) = 0
            Next
            Input(ss, a)
            For i = 1 To a
                Input(ss, b)
                b = 100 - b
                K(1) += Fix(b / 50)
                b = b Mod 50
                K(2) += Fix(b / 20)
                b = b Mod 20
                K(3) += Fix(b / 10)
                b = b Mod 10
                K(4) += Fix(b / 5)
                b = b Mod 5
                K(5) += b
            Next
            w = w & "50," & K(1) & ",20," & K(2) & ",10." & K(3) & ",5," & K(4) & ",1," & K(5) & vbNewLine
        Next
        Print(3, w)
    End Sub
End Class
