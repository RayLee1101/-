Public Class Form1
    Dim Data()
    Private Sub RichTextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        OpenFileDialog1.ShowDialog()
        Try
            Dim fn = OpenFileDialog1.FileName
            FileOpen(1, fn, OpenMode.Input)
            Dim ip = 0 : Dim k(300)
            While Not EOF(1)
                ip += 1
                k(ip) = LineInput(1)
            End While
            ReDim Data(ip)
            For i = 1 To ip
                Data(i) = k(i)
                RichTextBox1.Text = RichTextBox1.Text & Data(i) & vbNewLine
            Next
        Catch ex As Exception

        End Try

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim w, k, s, nu(UBound(Data)), r, sum
        r = 1 : sum = 0
        w = TextBox1.Text
        For i = 1 To UBound(Data)
            k = k & Data(i)
        Next
        For i = 1 To UBound(Data)
            nu(i) = nu(i - 1) + Len(Data(i))
        Next
        For i = 1 To Len(k) - Len(w)
            If i > nu(r) Then
                r += 1
            End If
            s = Mid(k, i, Len(w))
            If s = w Then
                sum += 1
                RichTextBox1.SelectionStart = i - 2 + r
                RichTextBox1.SelectionLength = Len(w)
                RichTextBox1.SelectionBackColor = Color.Yellow
            End If
        Next
        TextBox2.Text = sum
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
