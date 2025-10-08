Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim x, y
        Dim n1, n2, n3, n4
        n1 = Val(T1.Text) : n2 = Val(T2.Text) : n3 = Val(T3.Text) : n4 = Val(T4.Text)
        Try
            y = n1 * (((n2 + n4 - n1) / (n1 - n2 - n3)) + 1)
            x = n1 * (((n1 - n2 - n3) / (n2 + n4 - n1)) + 1)
            If x <> Fix(x) Or y <> Fix(y) Or n3 = n4 Then
                T5.Text = "無解"
            Else
                T5.Text = "X=" & x & " Y=" & y
            End If
        Catch ex As Exception
            T5.Text = "無解"
        End Try
    End Sub
End Class
