Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim NC(10, 2), LC(26), w
        NC(1, 1) = "00" : NC(1, 2) = "0"
        NC(2, 1) = "01" : NC(2, 2) = "1"
        NC(3, 1) = "100" : NC(3, 2) = "2"
        NC(4, 1) = "101" : NC(4, 2) = "3"
        NC(5, 1) = "1100" : NC(5, 2) = "4"
        NC(6, 1) = "1101" : NC(6, 2) = "5"
        NC(7, 1) = "11100" : NC(7, 2) = "6"
        NC(8, 1) = "11101" : NC(8, 2) = "7"
        NC(9, 1) = "111100" : NC(9, 2) = "8"
        NC(10, 1) = "111101" : NC(10, 2) = "9"
        For i = 1 To 23
            LC(i) = Chr(Asc("D") + i - 1)
        Next
        LC(24) = "A" : LC(25) = "B" : LC(26) = "C"
        For ss = 1 To 2
            Dim a : Input(ss, a)
            For k = 1 To a
                Dim s1, s2, c1, c2
                Dim data() = Split(LineInput(ss), " ")
                s1 = data(0) : s2 = data(1)
                For i = 1 To 10
                    If s1 = NC(i, 1) Then
                        c1 = NC(i, 2)
                    End If
                    If s2 = NC(i, 1) Then
                        c2 = NC(i, 2)
                    End If
                Next
                w = w & LC(Val(c1 & c2)) & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
        FileClose(1)
        FileClose(2)
        FileClose(3)
    End Sub
End Class
