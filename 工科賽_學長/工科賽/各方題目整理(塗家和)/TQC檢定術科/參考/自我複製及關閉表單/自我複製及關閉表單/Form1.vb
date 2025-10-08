Public Class Form1
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        End
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim F As Form = New Form1
        F.Text = "No." & Val(Mid(Me.Text, 4, Len(Me.Text) - 3)) + 1
        Select Case (Val(Mid(Me.Text, 4, Len(Me.Text) - 3)) + 1) Mod 5
            Case 1
                F.BackColor = Color.Red
            Case 2
                F.BackColor = Color.Blue
            Case 3
                F.BackColor = Color.Green
            Case 4
                F.BackColor = Color.Yellow
            Case 0
                F.BackColor = Color.Pink
        End Select
        F.Show()
    End Sub
End Class
