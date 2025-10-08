Public Class Form1
    Dim k, t, b(9), opt
    Private Sub b1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b1.Click
        If k = 0 Then
            If check() And b1.Text = "" Then
                If t Mod 2 = 1 Then
                    b1.Text = TextBox1.Text
                Else
                    b1.Text = TextBox2.Text
                End If
                t += 1
            ElseIf check() = False Then
                MsgBox("輸入的符號無效", , "Tric")
            End If
            If win() Then
                If t Mod 2 = 0 Then
                    Label3.Text = "甲方獲勝"
                Else
                    Label3.Text = "乙方獲勝"
                End If
                Label3.Visible = True
            End If
        End If
        If t = 10 Then
            Label3.Text = "和局"
            Label3.Visible = True
        End If
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        b(1) = b1 : b(2) = b2 : b(3) = b3 : b(4) = b4 : b(5) = b5 : b(6) = b6 : b(7) = b7 : b(8) = b8 : b(9) = b9
        k = 0 : t = 1
    End Sub
    Function check()
        Dim bs As Boolean = True
        Dim s1 = LCase(TextBox1.Text) : Dim s2 = LCase(TextBox2.Text)
        Try
            If Asc(s1) < Asc("a") Or Asc(s1) > Asc("z") Then
                bs = False
            End If
            If Asc(s2) < Asc("a") Or Asc(s2) > Asc("z") Then
                bs = False
            End If
        Catch ex As Exception
            Return False
        End Try
        Return bs
    End Function

    Private Sub b2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b2.Click
        If k = 0 Then
            If check() And b2.Text = "" Then
                If t Mod 2 = 1 Then
                    b2.Text = TextBox1.Text
                Else
                    b2.Text = TextBox2.Text
                End If
                t += 1
            ElseIf check() = False Then
                MsgBox("輸入的符號無效", , "Tric")
            End If
            If win() Then
                If t Mod 2 = 0 Then
                    Label3.Text = "甲方獲勝"
                Else
                    Label3.Text = "乙方獲勝"
                End If
                Label3.Visible = True
            End If
        End If
        If t = 10 Then
            Label3.Text = "和局"
            Label3.Visible = True
        End If
    End Sub

    Private Sub b3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b3.Click
        If k = 0 Then
            If check() And b3.Text = "" Then
                If t Mod 2 = 1 Then
                    b3.Text = TextBox1.Text
                Else
                    b3.Text = TextBox2.Text
                End If
                t += 1
            ElseIf check() = False Then
                MsgBox("輸入的符號無效", , "Tric")
            End If
            If win() Then
                If t Mod 2 = 0 Then
                    Label3.Text = "甲方獲勝"
                Else
                    Label3.Text = "乙方獲勝"
                End If
                Label3.Visible = True
            End If
        End If
        If t = 10 Then
            Label3.Text = "和局"
            Label3.Visible = True
        End If
    End Sub

    Private Sub b4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b4.Click
        If k = 0 Then
            If check() And b4.Text = "" Then
                If t Mod 2 = 1 Then
                    b4.Text = TextBox1.Text
                Else
                    b4.Text = TextBox2.Text
                End If
                t += 1
            ElseIf check() = False Then
                MsgBox("輸入的符號無效", , "Tric")
            End If
            If win() Then
                If t Mod 2 = 0 Then
                    Label3.Text = "甲方獲勝"
                Else
                    Label3.Text = "乙方獲勝"
                End If
                Label3.Visible = True
            End If
        End If
        If t = 10 Then
            Label3.Text = "和局"
            Label3.Visible = True
        End If
    End Sub
    Function win()
        Dim bs As Boolean = False
        For i = 1 To 3
            If b((i - 1) * 3 + 1).Text = b((i - 1) * 3 + 2).Text And b((i - 1) * 3 + 2).Text = b((i - 1) * 3 + 3).Text And b((i - 1) * 3 + 1).Text <> "" Then
                opt = b((i - 1) * 3 + 1).text
                bs = True
                Exit For
            ElseIf b(i).Text = b(i + 3).text And b(i + 3).text = b(i + 6).text And b(i).text <> "" Then
                opt = b(i).text
                bs = True
                Exit For
            End If
        Next
        If b(1).text = b(5).text And b(5).text = b(9).text And b(1).text <> "" Then
            bs = True
        ElseIf b(3).text = b(5).text And b(5).text = b(7).text And b(5).text <> "" Then
            bs = True
        End If
        If bs Then
            k = 1
        End If
        Return bs
    End Function

    Private Sub b6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b6.Click
        If k = 0 Then
            If check() And b6.Text = "" Then
                If t Mod 2 = 1 Then
                    b6.Text = TextBox1.Text
                Else
                    b6.Text = TextBox2.Text
                End If
                t += 1
            ElseIf check() = False Then
                MsgBox("輸入的符號無效", , "Tric")
            End If
            If win() Then
                If t Mod 2 = 0 Then
                    Label3.Text = "甲方獲勝"
                Else
                    Label3.Text = "乙方獲勝"
                End If
                Label3.Visible = True
            End If
        End If
        If t = 10 Then
            Label3.Text = "和局"
            Label3.Visible = True
        End If
    End Sub

    Private Sub b5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b5.Click
        If k = 0 Then
            If check() And b5.Text = "" Then
                If t Mod 2 = 1 Then
                    b5.Text = TextBox1.Text
                Else
                    b5.Text = TextBox2.Text
                End If
                t += 1
            ElseIf check() = False Then
                MsgBox("輸入的符號無效", , "Tric")
            End If
            If win() Then
                If t Mod 2 = 0 Then
                    Label3.Text = "甲方獲勝"
                Else
                    Label3.Text = "乙方獲勝"
                End If
                Label3.Visible = True
            End If
        End If
        If t = 10 Then
            Label3.Text = "和局"
            Label3.Visible = True
        End If
    End Sub

    Private Sub b7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b7.Click
        If k = 0 Then
            If check() And b7.Text = "" Then
                If t Mod 2 = 1 Then
                    b7.Text = TextBox1.Text
                Else
                    b7.Text = TextBox2.Text
                End If
                t += 1
            ElseIf check() = False Then
                MsgBox("輸入的符號無效", , "Tric")
            End If
            If win() Then
                If t Mod 2 = 0 Then
                    Label3.Text = "甲方獲勝"
                Else
                    Label3.Text = "乙方獲勝"
                End If
                Label3.Visible = True
            End If
        End If
        If t = 10 Then
            Label3.Text = "和局"
            Label3.Visible = True
        End If
    End Sub

    Private Sub b8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b8.Click
        If k = 0 Then
            If check() And b8.Text = "" Then
                If t Mod 2 = 1 Then
                    b8.Text = TextBox1.Text
                Else
                    b8.Text = TextBox2.Text
                End If
                t += 1
            ElseIf check() = False Then
                MsgBox("輸入的符號無效", , "Tric")
            End If
            If win() Then
                If t Mod 2 = 0 Then
                    Label3.Text = "甲方獲勝"
                Else
                    Label3.Text = "乙方獲勝"
                End If
                Label3.Visible = True
            End If
        End If
        If t = 10 Then
            Label3.Text = "和局"
            Label3.Visible = True
        End If
    End Sub

    Private Sub b9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b9.Click
        If k = 0 Then
            If check() And b9.Text = "" Then
                If t Mod 2 = 1 Then
                    b9.Text = TextBox1.Text
                Else
                    b9.Text = TextBox2.Text
                End If
                t += 1
            ElseIf check() = False Then
                MsgBox("輸入的符號無效", , "Tric")
            End If
            If win() Then
                If t Mod 2 = 0 Then
                    Label3.Text = "甲方獲勝"
                Else
                    Label3.Text = "乙方獲勝"
                End If
                Label3.Visible = True
            End If
        End If
        If t = 10 Then
            Label3.Text = "和局"
            Label3.Visible = True
        End If
    End Sub
End Class
