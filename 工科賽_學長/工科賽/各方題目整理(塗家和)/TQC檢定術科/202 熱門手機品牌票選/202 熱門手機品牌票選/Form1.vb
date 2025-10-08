Public Class Form1


    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If R1.Checked = False And R2.Checked = False And R3.Checked = False Then
            MsgBox("沒有選擇手機廠牌", , "錯誤")
        Else
            T1.Text = Val(T1.Text) + 1
            If R1.Checked Then
                T2.Text = Val(T2.Text) + 1
            ElseIf R2.Checked Then
                T3.Text = Val(T3.Text) + 1
            ElseIf R3.Checked Then
                T4.Text = Val(T4.Text) + 1
            End If
        End If
    End Sub

    Private Sub 票選第一品牌OToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 票選第一品牌OToolStripMenuItem.Click
        Dim k(3), t(3)
        t(1) = R1.Text : t(2) = R2.Text : t(3) = R3.Text
        k(1) = Val(T2.Text) : k(2) = Val(T3.Text) : k(3) = Val(T4.Text)
        Dim max = 0
        For i = 1 To 3
            If k(i) > max Then
                max = k(i)
            End If
        Next
        Dim ip = 0 : Dim ans(ip)
        For i = 1 To 3
            If k(i) = max Then
                ip += 1
                ReDim Preserve ans(ip)
                ans(ip) = i
            End If
        Next
        If ip = 1 Then
            MsgBox("第一品牌是" & t(ans(ip)) & "!", , "訊息")
        ElseIf ip = 2 Then
            MsgBox("第一品牌是" & t(1) & "和" & t(2) & "!", , "訊息")
        Else
            MsgBox("票數相同", , "訊息")
        End If
    End Sub

    Private Sub 離開XToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 離開XToolStripMenuItem.Click
        Close()
    End Sub
End Class
