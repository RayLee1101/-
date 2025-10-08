Module Module1
    Dim m, c
    Sub Main()
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "out.txt", OpenMode.Output)
        Dim n1, n2
        Input(1, n1)
        Dim Re(n1, 3)
        For i = 1 To Val(n1)
            Input(1, Re(i, 1)) : Input(1, Re(i, 2)) : Input(1, Re(i, 3))
        Next
        Input(1, n2)
        Dim Ge(n2, 4)
        For i = 1 To Val(n2)
            Input(1, Ge(i, 1)) : Input(1, Ge(i, 2)) : Input(1, Ge(i, 3)) : Input(1, Ge(i, 4))
        Next
        m = 0 : c = 0
        Dim theata = Math.Atan(m) * 180 / Math.PI
        ' 邏輯已確定 待完成
    End Sub
End Module
