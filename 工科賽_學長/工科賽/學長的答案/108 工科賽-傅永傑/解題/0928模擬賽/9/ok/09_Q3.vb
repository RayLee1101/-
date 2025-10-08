Public Class Form1
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim num As Integer = TextBox1.Text
        Dim ar As New List(Of Integer)
        Dim chk As Boolean
        For i = 2 To num - 1
            chk = True
            For j = 2 To i - 1
                If i Mod j = 0 Then
                    chk = False
                    Exit For
                End If
            Next
            If chk = True Then ar.Add(i)
        Next
        TextBox2.Text = ar.Count
        ar = ar.OrderByDescending(Function(x) x).ToList

        For i = 0 To 4
            Controls("ans" & i).Text = ar(i)
        Next
    End Sub
End Class
