Public Class Form1
    Dim Data(5), S(5, 5)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        OFD.ShowDialog()
        FileOpen(1, OFD.FileName, OpenMode.Input)
        For i = 1 To 5
            Data(i) = Split(LineInput(1), " ")
        Next
        For i = 1 To 5
            For j = 0 To 4
                TextBox1.Text = TextBox1.Text & Data(i)(j) & "        "
            Next
            TextBox1.Text &= vbNewLine & vbNewLine
        Next
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        For i = 1 To 5
            For j = 1 To 5
                For k = 1 To i
                    For t = 0 To j - 1
                        S(i, j) += Val(Data(k)(t))
                    Next
                Next
            Next
        Next
        For i = 1 To 6
            TextBox2.Text = TextBox2.Text & "0" & StrDup(15, " ")
        Next
        TextBox2.Text &= vbNewLine & vbNewLine
        For i = 1 To 5
            TextBox2.Text = TextBox2.Text & "0" & StrDup(15, " ")
            For j = 1 To 5
                TextBox2.Text = TextBox2.Text & S(i, j) & StrDup(16 - Len(Str(S(i, j))), " ")
            Next
            TextBox2.Text &= vbNewLine & vbNewLine
        Next
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim x1, x2, y1, y2
        y1 = Val(TextBox3.Text)
        x1 = Val(TextBox4.Text)
        y2 = Val(TextBox6.Text)
        x2 = Val(TextBox5.Text)
        Dim sum = S(x2, y2) - S(x2, y1 - 1) - S(x1 - 1, y2) + S(x1 - 1, y1 - 1)
        TextBox7.Text = sum
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim x1, x2, y1, y2
        y1 = Val(TextBox3.Text)
        x1 = Val(TextBox4.Text)
        y2 = Val(TextBox6.Text)
        x2 = Val(TextBox5.Text)
        Dim sum = S(x2, y2) - S(x2, y1 - 1) - S(x1 - 1, y2) + S(x1 - 1, y1 - 1)
        TextBox8.Text = sum / ((x2 - x1 + 1) * (y2 - y1 + 1))
    End Sub
End Class
