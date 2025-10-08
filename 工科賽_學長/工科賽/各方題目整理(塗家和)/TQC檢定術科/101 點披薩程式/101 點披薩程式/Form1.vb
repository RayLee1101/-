Public Class Form1
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        
    End Sub

    Private Sub C1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles C1.Click
        If C1.Checked = True Then
            C1.Checked = False
        ElseIf C2.Checked = False And C3.Checked = False Then
            C1.Checked = True
        End If
    End Sub
    Private Sub C2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles C2.Click
        If C2.Checked = True Then
            C2.Checked = False
        ElseIf C1.Checked = False And C3.Checked = False Then
            C2.Checked = True
        End If
    End Sub

    Private Sub C3_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles C3.Click
        If C3.Checked = True Then
            C3.Checked = False
        ElseIf C2.Checked = False And C1.Checked = False Then
            C3.Checked = True
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim money = 0
        If C1.Checked Then
            money = 250
        ElseIf C2.Checked Then
            money = 275
        ElseIf C3.Checked Then
            money = 350
        End If
        TextBox2.Text = "NT$" & money * Val(TextBox1.Text)
    End Sub
End Class
