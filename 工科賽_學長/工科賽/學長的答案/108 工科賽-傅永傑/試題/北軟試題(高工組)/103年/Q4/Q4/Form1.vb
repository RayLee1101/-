Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim a = Val(TextBox1.Text) : Dim b = Val(TextBox2.Text)
        Dim c = Val(TextBox3.Text) : Dim d = Val(TextBox4.Text)
        If a > 1 Or a < 0 Or a + b <> 1 Or c < 0 Or c > 1 Or d < 0 Or d > 1 Then
            TextBox5.Text = "無解"
        Else
            TextBox5.Text = "通道輸出1的機率為" & (a * c) + (b * (1 - d))
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim a = Val(TextBox1.Text) : Dim b = Val(TextBox2.Text)
        Dim c = Val(TextBox3.Text) : Dim d = Val(TextBox4.Text)
        If a > 1 Or a < 0 Or a + b <> 1 Or c < 0 Or c > 1 Or d < 0 Or d > 1 Then
            TextBox5.Text = "無解"
        Else
            TextBox5.Text = "設我們已經觀察到通道輸出為1，這時候通道輸入為1的機率為:" & (b * (1 - d)) / ((a * c) + (b * (1 - d)))
        End If
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Close()
    End Sub
End Class
