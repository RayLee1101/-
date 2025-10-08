Public Class Form1
    Dim C(6) As CheckBox
    Dim L(6) As Label
    Dim olddata
    Private Sub CheckBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles C1.Click
        Dim ks = 1
        If Timer1.Enabled = False Then
            If Val(L7.Text) - 10 >= 0 And C(ks).Checked = False Then
                L(ks).Visible = True
                C(ks).Checked = Not C(ks).Checked
                L7.Text = Val(L7.Text) - 10
            ElseIf C(ks).Checked = True Then
                C(ks).Checked = Not C(ks).Checked
                L(ks).Visible = False
                L7.Text = Val(L7.Text) + 10
            ElseIf Val(L7.Text) - 10 < 0 Then
                MsgBox("你太窮了，不適合玩這個遊戲!")
            End If
        End If
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        C(1) = C1 : C(2) = C2 : C(3) = C3 : C(4) = C4 : C(5) = C5 : C(6) = C6
        L(1) = L1 : L(2) = L2 : L(3) = L3 : L(4) = L4 : L(5) = L5 : L(6) = L6
        P1.Image = ImageList1.Images(0)
    End Sub

    Private Sub C2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles C2.Click
        Dim ks = 2
        If Timer1.Enabled = False Then
            If Val(L7.Text) - 10 >= 0 And C(ks).Checked = False Then
                L(ks).Visible = True
                C(ks).Checked = Not C(ks).Checked
                L7.Text = Val(L7.Text) - 10
            ElseIf C(ks).Checked = True Then
                C(ks).Checked = Not C(ks).Checked
                L(ks).Visible = False
                L7.Text = Val(L7.Text) + 10
            ElseIf Val(L7.Text) - 10 < 0 Then
                MsgBox("你太窮了，不適合玩這個遊戲!")
            End If
        End If
    End Sub

    Private Sub C3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles C3.Click
        Dim ks = 3
        If Timer1.Enabled = False Then
            If Val(L7.Text) - 10 >= 0 And C(ks).Checked = False Then
                L(ks).Visible = True
                C(ks).Checked = Not C(ks).Checked
                L7.Text = Val(L7.Text) - 10
            ElseIf C(ks).Checked = True Then
                C(ks).Checked = Not C(ks).Checked
                L(ks).Visible = False
                L7.Text = Val(L7.Text) + 10
            ElseIf Val(L7.Text) - 10 < 0 Then
                MsgBox("你太窮了，不適合玩這個遊戲!")
            End If
        End If
    End Sub
    Private Sub C4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles C4.Click
        Dim ks = 4
        If Timer1.Enabled = False Then
            If Val(L7.Text) - 10 >= 0 And C(ks).Checked = False Then
                L(ks).Visible = True
                C(ks).Checked = Not C(ks).Checked
                L7.Text = Val(L7.Text) - 10
            ElseIf C(ks).Checked = True Then
                C(ks).Checked = Not C(ks).Checked
                L(ks).Visible = False
                L7.Text = Val(L7.Text) + 10
            ElseIf Val(L7.Text) - 10 < 0 Then
                MsgBox("你太窮了，不適合玩這個遊戲!")
            End If
        End If
    End Sub

    Private Sub C5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles C5.Click
        Dim ks = 5
        If Timer1.Enabled = False Then
            If Val(L7.Text) - 10 >= 0 And C(ks).Checked = False Then
                L(ks).Visible = True
                C(ks).Checked = Not C(ks).Checked
                L7.Text = Val(L7.Text) - 10
            ElseIf C(ks).Checked = True Then
                C(ks).Checked = Not C(ks).Checked
                L(ks).Visible = False
                L7.Text = Val(L7.Text) + 10
            ElseIf Val(L7.Text) - 10 < 0 Then
                MsgBox("你太窮了，不適合玩這個遊戲!")
            End If
        End If
    End Sub

    Private Sub C6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles C6.Click
        Dim ks = 6
        If Timer1.Enabled = False Then
            If Val(L7.Text) - 10 >= 0 And C(ks).Checked = False Then
                L(ks).Visible = True
                C(ks).Checked = Not C(ks).Checked
                L7.Text = Val(L7.Text) - 10
            ElseIf C(ks).Checked = True Then
                C(ks).Checked = Not C(ks).Checked
                L(ks).Visible = False
                L7.Text = Val(L7.Text) + 10
            ElseIf Val(L7.Text) - 10 < 0 Then
                MsgBox("你太窮了，不適合玩這個遊戲!")
            End If
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        olddata = 0
        Timer1.Interval = 500
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Timer1.Interval = Timer1.Interval - 50
        Dim k As Integer = Fix(Rnd() * 10)
        While k < 0 Or k > 5 Or k = olddata
            k = Fix(Rnd() * 10)
        End While
        olddata = k
        P1.Image = ImageList1.Images(k)
        If Timer1.Interval = 50 Then
            Timer1.Stop()
            If C(k + 1).Checked = True Then
                L7.Text = Val(L7.Text) + 50
                MsgBox("結果是" & k + 1 & "點，恭喜您贏得50元")
            Else
                MsgBox("結果是" & k + 1 & "點，恭喜您什麼都沒拿到!")
            End If
            For i = 1 To 6
                L(i).Visible = False
                C(i).Checked = False
            Next
        End If
    End Sub
End Class
