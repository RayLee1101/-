Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim a, b, c, k
        Dim d As Boolean = False
        a = TextBox1.Text
        b = TextBox2.Text
        c = TextBox3.Text
        k = 1
        While b > 2
            If b Mod 2 <> 0 Then
                b -= 1
                d = True
                k = a
            End If
            a = (a ^ 2) Mod c
            b /= 2
        End While
        TextBox4.Text = (k * (a ^ b)) Mod c
    End Sub
End Class
