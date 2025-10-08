Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        DateTimePicker1.MinDate = Now
        R1.Checked = True
        R3.Checked = True
        C1.Checked = True
        C2.Checked = False
        C3.Checked = False
        C4.Checked = False
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        R1.Checked = True
        R3.Checked = True
        C1.Checked = True
        C2.Checked = False
        C3.Checked = False
        C4.Checked = False
    End Sub

    Private Sub T1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T1.TextChanged

    End Sub

    Private Sub C2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles C2.CheckedChanged
        If C2.Checked = False Then
            T1.Enabled = False
        Else
            T1.Enabled = True
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim k = Weekday(DateTimePicker1.Value)
        Dim ans = 0
        If k = 2 Then
            MsgBox("周一不開館", , "日期錯誤")
        ElseIf k = 1 And R2.Checked = True Then
            MsgBox("周日不售二日券", , "日期錯誤")
        ElseIf C2.Checked = True Then
            If T1.Text = "" Then
                MsgBox("請輸入數字", , "人數錯誤")
            ElseIf Val(T1.Text) < 20 Then
                MsgBox("須至少20人，才能購買團體票")
            Else
                Dim t, p, all, ne : ne = 0
                If R1.Checked Then
                    t = 100
                Else
                    t = 180
                End If
                If C1.Checked Then
                    If R3.Checked Then
                        p = 1
                    ElseIf R4.Checked Then
                        p = 2
                    ElseIf R5.Checked Then
                        p = 3
                    ElseIf R6.Checked Then
                        p = 4
                    End If
                Else
                    p = 0
                End If
                If C2.Checked = True Then
                    all = Val(T1.Text)
                Else
                    all = 0
                End If
                If C3.Checked Then
                    ne += 1
                End If
                If C4.Checked Then
                    ne += 1
                End If
                ans = (t * p) + (all * t * 0.8) + (ne * 50 * p) + (ne * 50 * 0.8 * all)
                TextBox2.Text = vbNewLine & "應付金額：   NT$" & ans
                TextBox2.Visible = True
            End If
        Else
            Dim t, p, all, ne : ne = 0
            If R1.Checked Then
                t = 100
            Else
                t = 180
            End If
            If C1.Checked Then
                If R3.Checked Then
                    p = 1
                ElseIf R4.Checked Then
                    p = 2
                ElseIf R5.Checked Then
                    p = 3
                ElseIf R6.Checked Then
                    p = 4
                End If
            Else
                p = 0
            End If
            If C2.Checked = True Then
                all = Val(T1.Text)
            Else
                all = 0
            End If
            If C3.Checked Then
                ne += 1
            End If
            If C4.Checked Then
                ne += 1
            End If
            ans = (t * p) + (all * t * 0.8) + (ne * 50 * p) + (ne * 50 * 0.8 * all)
            TextBox2.Text = vbNewLine & "應付金額：   NT$" & ans
            TextBox2.Visible = True
        End If
    End Sub

    Private Sub Label6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
End Class
