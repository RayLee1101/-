Public Class Form1

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        Call ref()
    End Sub
    Private Sub ref()
        If ComboBox1.Text = "" Then
            ComboBox1.Text = "12"
        End If
        If CheckBox1.Checked = True And CheckBox2.Checked = True And CheckBox3.Checked = True Then
            TextBox1.Font = New Font("新細明體", CInt(Val(ComboBox1.Text)), FontStyle.Bold Or FontStyle.Italic Or FontStyle.Underline)
        ElseIf CheckBox1.Checked = True And CheckBox2.Checked = True And CheckBox3.Checked = False Then
            TextBox1.Font = New Font("新細明體", CInt(Val(ComboBox1.Text)), FontStyle.Bold Or FontStyle.Italic)
        ElseIf CheckBox1.Checked = True And CheckBox2.Checked = False And CheckBox3.Checked = True Then
            TextBox1.Font = New Font("新細明體", CInt(Val(ComboBox1.Text)), FontStyle.Bold Or FontStyle.Underline)
        ElseIf CheckBox1.Checked = False And CheckBox2.Checked = True And CheckBox3.Checked = True Then
            TextBox1.Font = New Font("新細明體", CInt(Val(ComboBox1.Text)), FontStyle.Italic Or FontStyle.Underline)
        ElseIf CheckBox1.Checked = True And CheckBox2.Checked = False And CheckBox3.Checked = False Then
            TextBox1.Font = New Font("新細明體", CInt(Val(ComboBox1.Text)), FontStyle.Bold)
        ElseIf CheckBox1.Checked = False And CheckBox2.Checked = False And CheckBox3.Checked = True Then
            TextBox1.Font = New Font("新細明體", CInt(Val(ComboBox1.Text)), FontStyle.Underline)
        ElseIf CheckBox1.Checked = False And CheckBox2.Checked = True And CheckBox3.Checked = False Then
            TextBox1.Font = New Font("新細明體", CInt(Val(ComboBox1.Text)), FontStyle.Italic)
        Else
            TextBox1.Font = New Font("新細明體", CInt(Val(ComboBox1.Text)))
        End If
        If R1.Checked Then
            TextBox1.TextAlign = HorizontalAlignment.Left
        ElseIf R2.Checked Then
            TextBox1.TextAlign = HorizontalAlignment.Center
        ElseIf R3.Checked Then
            TextBox1.TextAlign = HorizontalAlignment.Right
        End If
    End Sub

    Private Sub CheckBox2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox2.CheckedChanged
        Call ref()
    End Sub

    Private Sub CheckBox3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox3.CheckedChanged
        Call ref()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        Call ref()
    End Sub

    Private Sub R1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R1.CheckedChanged
        Call ref()
    End Sub

    Private Sub R2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R2.CheckedChanged
        Call ref()
    End Sub

    Private Sub R3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R3.CheckedChanged
        Call ref()
    End Sub

    Private Sub ComboBox1_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectionChangeCommitted
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
