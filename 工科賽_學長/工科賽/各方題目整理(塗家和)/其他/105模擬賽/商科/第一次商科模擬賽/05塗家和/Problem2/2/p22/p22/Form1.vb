Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim w
        For ss = 1 To 2
            Dim a
            Input(ss, a)
            For k = 1 To a
                Dim data() = Split(LineInput(ss), ",")
                Dim p = GCD(Val(data(0)), Val(data(1)))
                For i = 2 To UBound(data)
                    p = GCD(p, Val(data(i)))
                Next
                w = w & p & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
        FileClose(1)
        FileClose(2)
        FileClose(3)
    End Sub
    Function GCD(ByVal a As Integer, ByVal b As Integer)
        Dim k = Math.Min(a, b)
        Dim ans
        For i = 1 To k
            If a Mod i = 0 And b Mod i = 0 Then
                ans = i
            End If
        Next
        Return ans
    End Function
End Class
