Public Class Form1

    Private Sub R1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R1.CheckedChanged
        If R1.Checked Then
            L1.Text = "+"
        ElseIf R2.Checked Then
            L1.Text = "-"
        ElseIf R3.Checked Then
            L1.Text = "*"
        ElseIf R4.Checked Then
            L1.Text = "/"
        ElseIf R5.Checked Then
            L1.Text = "+...+"
        End If
    End Sub

    Private Sub R2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R2.CheckedChanged
        If R1.Checked Then
            L1.Text = "+"
        ElseIf R2.Checked Then
            L1.Text = "-"
        ElseIf R3.Checked Then
            L1.Text = "*"
        ElseIf R4.Checked Then
            L1.Text = "/"
        ElseIf R5.Checked Then
            L1.Text = "+...+"
        End If
    End Sub

    Private Sub R3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R3.CheckedChanged
        If R1.Checked Then
            L1.Text = "+"
        ElseIf R2.Checked Then
            L1.Text = "-"
        ElseIf R3.Checked Then
            L1.Text = "*"
        ElseIf R4.Checked Then
            L1.Text = "/"
        ElseIf R5.Checked Then
            L1.Text = "+...+"
        End If
    End Sub

    Private Sub R4_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R4.CheckedChanged
        If R1.Checked Then
            L1.Text = "+"
        ElseIf R2.Checked Then
            L1.Text = "-"
        ElseIf R3.Checked Then
            L1.Text = "*"
        ElseIf R4.Checked Then
            L1.Text = "/"
        ElseIf R5.Checked Then
            L1.Text = "+...+"
        End If
    End Sub

    Private Sub R5_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R5.CheckedChanged
        If R1.Checked Then
            L1.Text = "+"
        ElseIf R2.Checked Then
            L1.Text = "-"
        ElseIf R3.Checked Then
            L1.Text = "*"
        ElseIf R4.Checked Then
            L1.Text = "/"
        ElseIf R5.Checked Then
            L1.Text = "+...+"
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If IsNumeric(T1.Text) = False Or IsNumeric(T2.Text) = False Then
            MsgBox("請輸入數值!", , "錯誤訊息")
        ElseIf R5.Checked And Val(T1.Text) > Val(T2.Text) Then
            MsgBox("連加數字請由小到大!", , "VBA01")
        Else
            Select Case L1.Text
                Case "+"
                    T3.Text = Val(T1.Text) + Val(T2.Text)
                Case "-"
                    T3.Text = Val(T1.Text) - Val(T2.Text)
                Case "*"
                    T3.Text = Val(T1.Text) * Val(T2.Text)
                Case "/"
                    T3.Text = Val(T1.Text) / Val(T2.Text)
                Case "+...+"
                    Dim ans = 0
                    For i = Val(T1.Text) To Val(T2.Text)
                        ans += i
                    Next
                    T3.Text = ans
            End Select
        End If
    End Sub
End Class
