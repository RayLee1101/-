Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim a = Val(T1.Text) : Dim b = Val(T2.Text) : Dim c = Val(T3.Text)
        Dim k = (b ^ 2) - (4 * a * c)
        If k < 0 Then
            T4.Text = "無解"
        ElseIf k = 0 Then
            T4.Text = Math.Round((-b) / (2 * a), 2)
            T5.Text = "只有一根"
        Else
            T4.Text = Math.Round((-b + Math.Sqrt(k)) / (2 * a), 2)
            T5.Text = Math.Round((-b - Math.Sqrt(k)) / (2 * a), 2)
        End If
    End Sub
End Class
