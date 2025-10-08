Public Class Form1
    Dim c As Color
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        c = Color.Red
    End Sub

    Private Sub R2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R2.CheckedChanged
        If R1.Checked Then
            c = Color.Red
        ElseIf R2.Checked Then
            c = Color.Yellow
        ElseIf R3.Checked Then
            c = Color.Blue
        ElseIf R4.Checked Then
            c = Color.Green
        End If
    End Sub

    Private Sub R1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R1.CheckedChanged
        If R1.Checked Then
            c = Color.Red
        ElseIf R2.Checked Then
            c = Color.Yellow
        ElseIf R3.Checked Then
            c = Color.Blue
        ElseIf R4.Checked Then
            c = Color.Green
        End If
    End Sub

    Private Sub R3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R3.CheckedChanged
        If R1.Checked Then
            c = Color.Red
        ElseIf R2.Checked Then
            c = Color.Yellow
        ElseIf R3.Checked Then
            c = Color.Blue
        ElseIf R4.Checked Then
            c = Color.Green
        End If
    End Sub

    Private Sub R4_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R4.CheckedChanged
        If R1.Checked Then
            c = Color.Red
        ElseIf R2.Checked Then
            c = Color.Yellow
        ElseIf R3.Checked Then
            c = Color.Blue
        ElseIf R4.Checked Then
            c = Color.Green
        End If
    End Sub

    Private Sub P1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles P1.Click
        If P2.BackColor <> c And P4.BackColor <> c And P9.BackColor <> c Then
            P1.BackColor = c
        End If
    End Sub

    Private Sub P2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles P2.Click
        If P1.BackColor <> c And P3.BackColor <> c And P9.BackColor <> c Then
            P2.BackColor = c
        End If
    End Sub

    Private Sub P3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles P3.Click
        If P2.BackColor <> c And P5.BackColor <> c And P9.BackColor <> c Then
            P3.BackColor = c
        End If
    End Sub

    Private Sub P4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles P4.Click
        If P1.BackColor <> c And P9.BackColor <> c And P10.BackColor <> c And P6.BackColor <> c Then
            P4.BackColor = c
        End If
    End Sub

    Private Sub P5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles P5.Click
        If P3.BackColor <> c And P8.BackColor <> c And P9.BackColor <> c Then
            P5.BackColor = c
        End If
    End Sub

    Private Sub P6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles P6.Click
        If P4.BackColor <> c And P7.BackColor <> c And P10.BackColor <> c Then
            P6.BackColor = c
        End If
    End Sub

    Private Sub P7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles P7.Click
        If P6.BackColor <> c And P8.BackColor <> c And P9.BackColor <> c And P10.BackColor <> c Then
            P7.BackColor = c
        End If
    End Sub

    Private Sub P8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles P8.Click
        If P5.BackColor <> c And P7.BackColor <> c And P9.BackColor <> c Then
            P8.BackColor = c
        End If
    End Sub

    Private Sub P9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles P9.Click
        If P1.BackColor <> c And P2.BackColor <> c And P3.BackColor <> c And P4.BackColor <> c And P5.BackColor <> c And P7.BackColor <> c And P8.BackColor <> c And P9.BackColor <> c And P10.BackColor <> c Then
            P9.BackColor = c
        End If
    End Sub

    Private Sub P10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles P10.Click
        If P4.BackColor <> c And P6.BackColor <> c And P7.BackColor <> c And P9.BackColor <> c Then
            P10.BackColor = c
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Close()
    End Sub
End Class
