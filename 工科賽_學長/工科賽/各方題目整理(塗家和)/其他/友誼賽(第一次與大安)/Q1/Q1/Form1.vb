Public Class Form1
    Dim data(3, 0), bomb(9, 4)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        OFD.ShowDialog()
        FileOpen(1, OFD.FileName, OpenMode.Input)
        FileOpen(2, "out.txt", OpenMode.Output)
        Dim k
        Input(1, k)
        ReDim data(3, k)
        For i = 1 To k
            Dim r = LineInput(1)
            Dim g() = Split(r, " ")
            data(1, i) = Val(g(0))
            data(2, i) = Val(g(1))
            data(3, i) = Val(g(2))
        Next
        Dim w
        For i = 1 To k
            Dim g(9) As Boolean
            For j = 1 To 4
                If bomb(data(1, i), j) <> Nothing Then
                    g(bomb(data(1, i), j)) = True
                End If
            Next
            For j = 1 To 4
                If bomb(data(2, i), j) <> Nothing Then
                    g(bomb(data(2, i), j)) = False
                End If
                If bomb(data(3, i), j) <> Nothing Then
                    g(bomb(data(3, i), j)) = False
                End If
            Next
            Dim ok = 1
            For j = 1 To 9
                If g(j) = True Then
                    w = w & j & " "
                    ok = 0
                End If
            Next
            If ok = 1 Then
                w = w & "Empty"
            End If
            w = w & vbNewLine
        Next
        Print(2, w)
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        bomb(1, 1) = 2 : bomb(1, 2) = 4
        bomb(2, 1) = 1 : bomb(2, 2) = 5 : bomb(2, 3) = 3
        bomb(3, 1) = 2 : bomb(3, 2) = 6
        bomb(4, 1) = 1 : bomb(4, 2) = 5 : bomb(4, 3) = 7
        bomb(5, 1) = 2 : bomb(5, 2) = 4 : bomb(5, 3) = 6 : bomb(5, 4) = 8
        bomb(6, 1) = 3 : bomb(6, 2) = 5 : bomb(6, 3) = 9
        bomb(7, 1) = 4 : bomb(7, 2) = 8
        bomb(8, 1) = 7 : bomb(8, 2) = 5 : bomb(8, 3) = 9
        bomb(9, 1) = 6 : bomb(9, 2) = 8
    End Sub
End Class
