Public Class Form1

    Private Sub 兌換ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 兌換ToolStripMenuItem.Click
        Dim k As Integer = Val(T1.Text)
        If C1.Checked Then
            T2.Text = Fix(k / 50)
            k = (k Mod 50)
        End If
        If C2.Checked Then
            T3.Text = Fix(k / 10)
            k = k Mod 10
        End If
        If C3.Checked Then
            T4.Text = Fix(k / 5)
            k = k Mod 5
        End If
        If C4.Checked = True Then
            T5.Text = k
        End If
    End Sub

    Private Sub 離開ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 離開ToolStripMenuItem.Click
        Close()
    End Sub
End Class
