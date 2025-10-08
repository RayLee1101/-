Public Class Form1

    Private Sub bt_01_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bt_01.Click
        If Timer1.Enabled = True Then
            Timer1.Enabled = False
        Else
            Timer1.Enabled = True
        End If
    End Sub
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim a, b
        a = TextBox1.Text
        b = TextBox2.Text
        a = Val(a) : b = Val(b)
        If b = 0 Then
            If a = 0 Then
                MsgBox("計時到")
                Timer1.Enabled = False
            Else
                b = 60
                a -= 1
            End If
        End If
        If Timer1.Enabled = True Then
            b -= 1
            TextBox1.Text = a : TextBox2.Text = b
        End If
    End Sub
End Class
