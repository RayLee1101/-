Public Class Form3

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim k As Form2 = Form1.ActiveMdiChild
        If Not (k Is Nothing) Then
            For i = 0 To k.RichTextBox1.TextLength - Len(TextBox1.Text)
                k.RichTextBox1.SelectionStart = i
                k.RichTextBox1.SelectionLength = Len(TextBox1.Text)
                If k.RichTextBox1.SelectedText = TextBox1.Text Then
                    k.RichTextBox1.SelectionStart = i
                    k.RichTextBox1.SelectionLength = Len(TextBox1.Text)
                    k.RichTextBox1.Focus()
                    Me.Close()
                    Exit For
                End If
            Next
            If Me.Visible = True Then
                Me.Focus()
            End If
        End If
    End Sub
End Class