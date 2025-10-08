Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "data.in", OpenMode.Input)
        FileOpen(2, "data.out", OpenMode.Output)
        Dim bus(4, 4), obt(4, 4)
        bus(1, 1) = 0.05 : bus(1, 2) = 0.25 : bus(1, 3) = 0.4 : bus(1, 4) = 0
        bus(2, 1) = 0.2 : bus(2, 2) = 0.35 : bus(2, 3) = 0 : bus(2, 4) = 0.25
        bus(3, 1) = 0.6 : bus(3, 2) = 0 : bus(3, 3) = 0.3 : bus(3, 4) = 0.3
        bus(4, 1) = 0.15 : bus(4, 2) = 0.4 : bus(4, 3) = 0.3 : bus(4, 4) = 0.45
        obt(1, 1) = 0.3 : obt(1, 2) = 0.1 : obt(1, 3) = 0.2 : obt(1, 4) = 0.4
        obt(2, 1) = 0.1 : obt(2, 2) = 0.1 : obt(2, 3) = 0.2 : obt(2, 4) = 0.6
        obt(3, 1) = 0.2 : obt(3, 2) = 0.1 : obt(3, 3) = 0.2 : obt(3, 4) = 0.5
        obt(4, 1) = 0.4 : obt(4, 2) = 0.1 : obt(4, 3) = 0.1 : obt(4, 4) = 0.4
        For i = 1 To 4
            For j = 1 To 4
                bus(i, j) *= 100
                obt(i, j) *= 100
            Next
        Next
        Dim k : Input(1, k)
        Dim data(k)
        For i = 1 To k
            Input(1, data(i))
            If data(i) = 0 Then
                data(i) = 4
            End If
        Next
        Dim pro As Double = (obt(1, data(1)) / 100)
        For i = 2 To k
            Dim os As Double = 0
            For j = 1 To 4
                os += (pro * (bus(j, data(i - 1)) * obt(j, data(i))))
            Next
            pro = (os / 10000)
        Next
        Print(2, "probability(機率) =" & pro)
        FileClose(1)
        FileClose(2)
        Close()
    End Sub
End Class
