Public Class Form1

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        End
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim s$ = StrDup(36, "0")
        Dim r As New Random
        For i = 0 To 3
            s = s.Insert(r.Next(0, s.Length + 1), "1")
        Next
        TextBox1.Text = s
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim ar = TextBox1.Text.Split("1")
        Dim arr As New ArrayList
        For Each i In ar
            arr.Add(Convert.ToString(i.Length, 2))
        Next
        TextBox2.Text = Join(arr.ToArray(), " ")
        Dim n = TextBox2.TextLength
        TextBox3.Text = (100 * n / 40) & "%"
    End Sub
End Class
