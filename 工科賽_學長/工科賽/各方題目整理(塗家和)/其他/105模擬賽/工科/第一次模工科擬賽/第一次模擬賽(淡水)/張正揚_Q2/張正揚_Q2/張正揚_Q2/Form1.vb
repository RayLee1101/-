Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim tg = Replace(TextBox1.Text, "-", "")
        Dim c = 0

        For i = 1 To 9
            If Asc(Mid(tg, i, 1)) >= 48 And Asc(Mid(tg, i, 1)) <= 57 Then

            Else
                c = 1
            End If

        Next
        If Mid(tg, 1, 3) <> "957" And Mid(tg, 1, 3) <> "986" Then c = 1
        If c = 0 Then
            Dim sum = 0
            For i = 1 To 9
                sum += Val(Mid(tg, i, 1)) * (11 - i)
            Next

            Dim M, N
            M = sum Mod 11
            N = 11 - M
            If N = 11 Then N = 0
            If N = 10 Then N = "X"

            If Mid(tg, 4, 4) = "7198" Or Mid(tg, 4, 4) = "7323" Or Mid(tg, 4, 4) = "8573" Then
                c = 1
            End If
            If c = 1 Then
                TextBox2.Text = Mid(tg, 1, 3) & "-" & Mid(tg, 4, 4) & "-" & Mid(tg, 8, 2) & "-" & N
            Else
                TextBox2.Text = Mid(tg, 1, 3) & "-" & Mid(tg, 4, 3) & "-" & Mid(tg, 7, 3) & "-" & N
            End If
            tg = "978" & Trim(Replace(TextBox2.Text, "-", ""))
            sum = 0
            For i = 1 To 12
                If i Mod 2 = 1 Then
                    sum += Val(Mid(tg, i, 1)) * 1
                Else
                    sum += Val(Mid(tg, i, 1)) * 3
                End If
            Next
            M = sum Mod 10
            If M = 0 Then
                N = 0
            Else
                N = 10 - M
            End If
            tg = Replace(TextBox1.Text, "-", "")
            If c = 1 Then
                TextBox3.Text = "978-" & Mid(tg, 1, 3) & "-" & Mid(tg, 4, 4) & "-" & Mid(tg, 8, 2) & "-" & N
            Else
                TextBox3.Text = "978-" & Mid(tg, 1, 3) & "-" & Mid(tg, 4, 3) & "-" & Mid(tg, 7, 3) & "-" & N
            End If
        Else
            TextBox2.Text = "輸入號碼不對"
            TextBox3.Text = "輸入號碼不對"
        End If
    End Sub
End Class
