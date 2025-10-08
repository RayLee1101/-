Public Class Form1
    Dim fn1, fn2
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        fn1 = TextBox1.Text
        FileOpen(1, fn1, OpenMode.Input)
        Dim day() = Split(LineInput(1), " ")
        Dim max() = Split(LineInput(1), " ")
        Dim min() = Split(LineInput(1), " ")
        Dim las() = Split(LineInput(1), " ")
        Dim K(UBound(day)) : Dim D(UBound(day))
        K(7) = Val(T1.Text) : D(7) = Val(T2.Text)
        For i = 8 To 11
            Dim RSV, a, b
            a = 0 : b = 1000
            For j = i - 8 To i
                If Val(max(j)) > a Then
                    a = Val(max(j))
                End If
                If Val(min(j)) < b Then
                    b = Val(min(j))
                End If
            Next
            RSV = (Val(las(i)) - b) / (a - b) * 100
            K(i) = Math.Round((K(i - 1) * 2 / 3) + (RSV / 3), 2)
            D(i) = Math.Round((D(i - 1) * 2 / 3) + (K(i) / 3), 2)
        Next
        FileClose(1)
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        fn2 = TextBox2.Text
        FileOpen(1, fn2, OpenMode.Input)
        Dim s
        While Not EOF(1)
            s = s & LineInput(1) & vbNewLine
        End While
        MsgBox(s, MsgBoxStyle.OkOnly)
        FileClose(1)
    End Sub
End Class
