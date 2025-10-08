Public Class Form1
    Dim data(100), w2
    Private Sub TextBox1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox1.Click
        Dim fn, k, w
        k = 0
        w2 = ""
        OpenFileDialog1.ShowDialog()
        fn = OpenFileDialog1.FileName
        Try
            FileOpen(1, fn, OpenMode.Input)
            While Not EOF(1)
                k += 1
                data(k) = LineInput(1)
                w = w & data(k) & vbNewLine
                w2 = w2 & data(k)
            End While
            TextBox4.Text = w
            TextBox1.Text = fn
        Catch ex As Exception

        End Try
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim c
        c = TextBox2.Text
        TextBox3.Text = InStr(w2, c)
        If TextBox3.Text = 0 Then
            TextBox3.Text = "位找到" & c & "字串"
        End If
    End Sub
End Class
