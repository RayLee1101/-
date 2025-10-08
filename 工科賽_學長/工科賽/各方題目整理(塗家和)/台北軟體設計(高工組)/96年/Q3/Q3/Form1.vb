Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If check(T1.Text, 1) Then
            T2.Text = T1.Text & "是正確密碼"
        Else
            T2.Text = T1.Text & "不是正確密碼"
        End If
    End Sub
    Function check(ByVal a As String, ByVal b As Integer)
        Dim ans As Boolean = True
        Dim ans2 = 0
        If Len(a) < 3 Then
            ans = False
            ans2 = 1
        ElseIf Mid(a, 1, 1) = "K" Then
            ans = False
            ans2 = 2
        ElseIf Strings.Right(a, 1) = "M" Then
            ans = False
            ans2 = 4
        ElseIf Mid(Strings.Right(a, 2), 1, 1) = "M" Then
            ans = False
            ans2 = 4
        End If
        Dim count = 0
        Dim k As Boolean = False
        Dim n As Boolean = False
        For i = 1 To Len(a)
            If Mid(a, i, 1) = "L" Then
                count += 1
            ElseIf Mid(a, i, 1) = "K" Then
                k = True
            ElseIf Mid(a, i, 1) = "N" Then
                n = True
            End If
        Next
        If count = 1 Then
            ans = False
            ans2 = 3
        End If
        If k = True And n = False Then
            ans = False
            ans2 = 5
        End If
        If count = 0 And Strings.Right(a, 1) = "O" Then
            ans = False
            ans2 = 6
        End If
        If b = 1 Then
            Return ans
        Else
            Return ans2
        End If
    End Function

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If check(T3.Text, 1) = False Then
            T4.Text = "本輸入密碼無法滿足第" & check(T3.Text, 2) & "條件"
        Else
            T4.Text = "本輸入密碼滿足所有條件"
        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim s1, s2, ip
        Dim code(5)
        code(1) = "K" : code(2) = "L" : code(3) = "M" : code(4) = "N" : code(5) = "O" : ip = 1
        s1 = T5.Text
        s2 = T7.Text
        While check(s1, 1) = False And ip <= 5
            s1 = T5.Text
            s1 = Replace(s1, "X", code(ip))
            ip += 1
            If ip = 6 And check(s1, 1) = False Then
                s1 = T5.Text & " " & "無法使用"
            End If
        End While
        ip = 1
        While check(s2, 1) = False And ip <= 5
            s2 = T7.Text
            s2 = Replace(s2, "X", code(ip))
            ip += 1
            If ip = 6 And check(s2, 1) = False Then
                s2 = T7.Text & " " & "無法使用"
            End If
        End While
        T6.Text = s1
        T8.Text = s2
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        T9.Text = "2"
        T10.Text = "LLL、NNN"
    End Sub
End Class
