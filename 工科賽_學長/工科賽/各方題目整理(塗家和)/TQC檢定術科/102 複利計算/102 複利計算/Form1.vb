Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim ans = Val(T1.Text) * ((1 + (Val(T2.Text) / 100)) ^ (Val(T3.Text)))
        L4.Text = Format(ans, "###,###0.#")
        L4.Visible = True
    End Sub
End Class
