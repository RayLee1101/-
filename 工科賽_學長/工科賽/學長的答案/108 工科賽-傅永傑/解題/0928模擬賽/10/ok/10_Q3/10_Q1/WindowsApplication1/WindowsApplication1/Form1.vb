Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim N As Integer = Val(TextBox7.Text)
        Dim P(N) As Boolean
        If N < 2 Then
            MsgBox("請輸入大於等於二的值")
            Exit Sub
        End If
        For I = 1 To 6
            CType(Me.Controls("TEXTBOX" & I), TextBox).Text = ""
        Next
        For I = 2 To N
            If P(I) = False Then '如果不是偶數不執行
                Dim t As Boolean = False
                For J = 2 To I - 1 '如果可以被其他數整除
                    If I Mod J = 0 Then
                        t = True
                        Exit For
                    End If
                Next
                If t = True Then '則把該數字的所有倍數都設成偶數
                    For j = I To N Step I
                        P(j) = True
                    Next
                End If
            End If

        Next
        Dim Tmp As Integer = 5
        Dim all As Integer = 0
        For i = N To 2 Step -1
            If P(i) = False Then
                all += 1
                If Tmp > 0 Then
                    CType(Me.Controls("TEXTBOX" & Tmp), TextBox).Text = i
                    Tmp -= 1
                End If
            End If
        Next
        TextBox6.Text = all
    End Sub
End Class
