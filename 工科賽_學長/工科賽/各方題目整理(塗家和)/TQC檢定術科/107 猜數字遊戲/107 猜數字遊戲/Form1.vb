Public Class Form1
    Dim ans As Integer
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        While ans < 100 Or ans > 999
            ans = Fix(Rnd() * 1000)
        End While
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If T1.Text = "" Then
            MsgBox("請輸入一個三位數", , "提示")
        ElseIf Val(T1.Text) < Val(L1.Text) Or Val(T1.Text) > Val(L3.Text) Then
            MsgBox("請輸入介於" & L1.Text & "到" & L3.Text & "的數!", , "提示")
        Else
            If Val(T1.Text) > ans Then
                L3.Text = T1.Text
                MsgBox("請輸入小一點的數!", , "提示")
            ElseIf Val(T1.Text) < ans Then
                L1.Text = T1.Text
                MsgBox("請輸入大一點的數!", , "提示")
            ElseIf Val(T1.Text) = ans Then
                L2.Text = ans
                MsgBox("恭喜你答對了!", , "提示")
            End If
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        L1.Text = "100"
        L2.Text = "?"
        L3.Text = "999"
        T1.Text = ""
        ans = 0
        While ans < 100 Or ans > 999
            ans = Fix(Rnd() * 1000)
        End While
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Close()
    End Sub
End Class
