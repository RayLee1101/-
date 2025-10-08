Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
    Function bill()
        Dim ans = 0
        If R3.Checked = False Then
            C1.Checked = False
            C1.Enabled = False
        Else
            C1.Enabled = True
        End If
        If R6.Checked = False Then
            C2.Checked = False
            C2.Enabled = False
        Else
            C2.Enabled = True
        End If
        If R1.Checked Then
            ans = 129
        Else
            ans = 99
        End If
        If C1.Checked Then
            ans += 5
        End If
        If C2.Checked Then
            ans += 5
        End If
        Return ans
    End Function

    Private Sub R1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R1.CheckedChanged
        Dim ans = bill()
        T1.Text = ans
        T3.Text = ans * Val(T2.Text)
    End Sub

    Private Sub GroupBox2_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub R3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R3.CheckedChanged
        Dim ans = bill()
        T1.Text = ans
        T3.Text = ans * Val(T2.Text)
    End Sub

    Private Sub R4_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R4.CheckedChanged
        Dim ans = bill()
        T1.Text = ans
        T3.Text = ans * Val(T2.Text)
    End Sub

    Private Sub R5_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R5.CheckedChanged
        Dim ans = bill()
        T1.Text = ans
        T3.Text = ans * Val(T2.Text)
    End Sub

    Private Sub R6_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R6.CheckedChanged
        Dim ans = bill()
        T1.Text = ans
        T3.Text = ans * Val(T2.Text)
    End Sub

    Private Sub R7_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R7.CheckedChanged
        Dim ans = bill()
        T1.Text = ans
        T3.Text = ans * Val(T2.Text)
    End Sub

    Private Sub R8_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R8.CheckedChanged
        Dim ans = bill()
        T1.Text = ans
        T3.Text = ans * Val(T2.Text)
    End Sub

    Private Sub C1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles C1.CheckedChanged
        Dim ans = bill()
        T1.Text = ans
        T3.Text = ans * Val(T2.Text)
    End Sub

    Private Sub C2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles C2.CheckedChanged
        Dim ans = bill()
        T1.Text = ans
        T3.Text = ans * Val(T2.Text)
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        MsgBox("謝謝光臨!")
        R1.Checked = True
        R3.Checked = True
        R6.Checked = True
        C1.Checked = False
        C2.Checked = False
        T2.Text = "1"
    End Sub

    Private Sub T2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T2.TextChanged
        Dim ans = bill()
        T1.Text = ans
        T3.Text = ans * Val(T2.Text)
    End Sub
End Class
