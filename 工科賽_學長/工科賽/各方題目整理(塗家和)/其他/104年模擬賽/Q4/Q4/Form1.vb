Public Class Form1
    Dim mode = 0   ' 0 停止 1正在進行
    Dim A, B
    Dim but(9) As Button
    Dim time = 0
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b1.Click
        If mode = 0 Then
            A = TextBox1.Text
            B = TextBox2.Text
            If Len(A) = 0 Or Len(B) = 0 Then
                MsgBox("輸入符號無效")
            End If
            If Len(A) > 0 And Len(B) > 0 Then
                If (Asc(A) >= Asc("A") And Asc(A) <= Asc("Z")) Or (Asc(A) >= Asc("a") And Asc(A) <= Asc("z")) Then
                    If (Asc(B) >= Asc("A") And Asc(B) <= Asc("Z")) Or (Asc(B) >= Asc("a") And Asc(B) <= Asc("z")) Then
                        mode = 1
                    Else
                        MsgBox("輸入符號無效")
                    End If
                Else
                    MsgBox("輸入符號無效")
                End If
            End If
        End If
        If mode = 1 And b1.Text = "" Then
            b1.Text = A
            Call check()
            Call computer()
            Call check()
        End If
    End Sub
    Sub check()
        time += 1
        If b1.Text = b2.Text And b2.Text = b3.Text And b2.Text <> "" Then
            If A = b1.Text Then
                Label3.Text = "甲方獲勝"
            Else
                Label3.Text = "乙方獲勝"
            End If
            Call over()
        ElseIf b4.Text = b5.Text And b5.Text = b6.Text And b6.Text <> "" Then
            If A = b4.Text Then
                Label3.Text = "甲方獲勝"
            Else
                Label3.Text = "乙方獲勝"
            End If
            Call over()
        ElseIf b7.Text = b8.Text And b8.Text = b9.Text And b9.Text <> "" Then
            If A = b7.Text Then
                Label3.Text = "甲方獲勝"
            Else
                Label3.Text = "乙方獲勝"
            End If
            Call over()
        ElseIf b1.Text = b4.Text And b4.Text = b7.Text And b7.Text <> "" Then
            If A = b1.Text Then
                Label3.Text = "甲方獲勝"
            Else
                Label3.Text = "乙方獲勝"
            End If
            Call over()
        ElseIf b2.Text = b5.Text And b5.Text = b8.Text And b8.Text <> "" Then
            If A = b2.Text Then
                Label3.Text = "甲方獲勝"
            Else
                Label3.Text = "乙方獲勝"
            End If
            Call over()
        ElseIf b3.Text = b6.Text And b6.Text = b9.Text And b9.Text <> "" Then
            If A = b3.Text Then
                Label3.Text = "甲方獲勝"
            Else
                Label3.Text = "乙方獲勝"
            End If
            Call over()
        ElseIf b1.Text = b5.Text And b5.Text = b9.Text And b9.Text <> "" Then
            If A = b1.Text Then
                Label3.Text = "甲方獲勝"
            Else
                Label3.Text = "乙方獲勝"
            End If
            Call over()
        ElseIf b3.Text = b5.Text And b5.Text = b7.Text And b7.Text <> "" Then
            If A = b3.Text Then
                Label3.Text = "甲方獲勝"
            Else
                Label3.Text = "乙方獲勝"
            End If
            Call over()
        End If
        If time = 9 Then
            Label3.Text = "和局"
            Call over()
        End If
    End Sub
    Sub over()
        Label3.Visible = True
        For i = 1 To 9
            but(i).Enabled = False
        Next
        mode = 2
    End Sub
    Sub computer()
        If mode = 1 Then
A:
            Dim r = Fix(Rnd() * 10)
            If r = 0 Then
                GoTo A
            End If
            If but(r).Text <> "" Then
                GoTo A
            Else
                but(r).Text = B
            End If
        End If
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        but(1) = b1 : but(2) = b2 : but(3) = b3 : but(4) = b4 : but(5) = b5 : but(6) = b6
        but(7) = b7 : but(8) = b8 : but(9) = b9
    End Sub

    Private Sub b2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b2.Click
        If mode = 0 Then
            A = TextBox1.Text
            B = TextBox2.Text
            If Len(A) = 0 Or Len(B) = 0 Then
                MsgBox("輸入符號無效")
            End If
            If Len(A) > 0 And Len(B) > 0 Then
                If (Asc(A) >= Asc("A") And Asc(A) <= Asc("Z")) Or (Asc(A) >= Asc("a") And Asc(A) <= Asc("z")) Then
                    If (Asc(B) >= Asc("A") And Asc(B) <= Asc("Z")) Or (Asc(B) >= Asc("a") And Asc(B) <= Asc("z")) Then
                        mode = 1
                    Else
                        MsgBox("輸入符號無效")
                    End If
                Else
                    MsgBox("輸入符號無效")
                End If
            End If
        End If
        If mode = 1 And b2.Text = "" Then
            b2.Text = A
            Call check()
            Call computer()
            Call check()
        End If
    End Sub

    Private Sub b3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b3.Click
        
        If mode = 0 Then
            A = TextBox1.Text
            B = TextBox2.Text
            If Len(A) = 0 Or Len(B) = 0 Then
                MsgBox("輸入符號無效")
            End If
            If Len(A) > 0 And Len(B) > 0 Then
                If (Asc(A) >= Asc("A") And Asc(A) <= Asc("Z")) Or (Asc(A) >= Asc("a") And Asc(A) <= Asc("z")) Then
                    If (Asc(B) >= Asc("A") And Asc(B) <= Asc("Z")) Or (Asc(B) >= Asc("a") And Asc(B) <= Asc("z")) Then
                        mode = 1
                    Else
                        MsgBox("輸入符號無效")
                    End If
                Else
                    MsgBox("輸入符號無效")
                End If
            End If
        End If
        If mode = 1 And b3.Text = "" Then
            b3.Text = A
            Call check()
            Call computer()
            Call check()
        End If
    End Sub

    Private Sub b4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b4.Click
        
        If mode = 0 Then
            A = TextBox1.Text
            B = TextBox2.Text
            If Len(A) = 0 Or Len(B) = 0 Then
                MsgBox("輸入符號無效")
            End If
            If Len(A) > 0 And Len(B) > 0 Then
                If (Asc(A) >= Asc("A") And Asc(A) <= Asc("Z")) Or (Asc(A) >= Asc("a") And Asc(A) <= Asc("z")) Then
                    If (Asc(B) >= Asc("A") And Asc(B) <= Asc("Z")) Or (Asc(B) >= Asc("a") And Asc(B) <= Asc("z")) Then
                        mode = 1
                    Else
                        MsgBox("輸入符號無效")
                    End If
                Else
                    MsgBox("輸入符號無效")
                End If
            End If
        End If
        If mode = 1 And b4.Text = "" Then
            b4.Text = A
            Call check()
            Call computer()
            Call check()
        End If
    End Sub

    Private Sub b5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b5.Click
        
        If mode = 0 Then

            A = TextBox1.Text
            B = TextBox2.Text
            If Len(A) = 0 Or Len(B) = 0 Then
                MsgBox("輸入符號無效")
            End If
            If Len(A) > 0 And Len(B) > 0 Then
                If (Asc(A) >= Asc("A") And Asc(A) <= Asc("Z")) Or (Asc(A) >= Asc("a") And Asc(A) <= Asc("z")) Then
                    If (Asc(B) >= Asc("A") And Asc(B) <= Asc("Z")) Or (Asc(B) >= Asc("a") And Asc(B) <= Asc("z")) Then
                        mode = 1
                    Else
                        MsgBox("輸入符號無效")
                    End If
                Else
                    MsgBox("輸入符號無效")
                End If
            End If
        End If
        If mode = 1 And b5.Text = "" Then
            b5.Text = A
            Call check()
            Call computer()
            Call check()
        End If
    End Sub

    Private Sub b6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b6.Click
       
        If mode = 0 Then
            A = TextBox1.Text
            B = TextBox2.Text
            If Len(A) = 0 Or Len(B) = 0 Then
                MsgBox("輸入符號無效")
            End If
            If Len(A) > 0 And Len(B) > 0 Then
                If (Asc(A) >= Asc("A") And Asc(A) <= Asc("Z")) Or (Asc(A) >= Asc("a") And Asc(A) <= Asc("z")) Then
                    If (Asc(B) >= Asc("A") And Asc(B) <= Asc("Z")) Or (Asc(B) >= Asc("a") And Asc(B) <= Asc("z")) Then
                        mode = 1
                    Else
                        MsgBox("輸入符號無效")
                    End If
                Else
                    MsgBox("輸入符號無效")
                End If
            End If
        End If
        If mode = 1 And b6.Text = "" Then
            b6.Text = A
            Call check()
            Call computer()
            Call check()
        End If
    End Sub

    Private Sub b7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b7.Click
        
        If mode = 0 Then
            A = TextBox1.Text
            B = TextBox2.Text
            If Len(A) = 0 Or Len(B) = 0 Then
                MsgBox("輸入符號無效")
            End If
            If Len(A) > 0 And Len(B) > 0 Then
                If (Asc(A) >= Asc("A") And Asc(A) <= Asc("Z")) Or (Asc(A) >= Asc("a") And Asc(A) <= Asc("z")) Then
                    If (Asc(B) >= Asc("A") And Asc(B) <= Asc("Z")) Or (Asc(B) >= Asc("a") And Asc(B) <= Asc("z")) Then
                        mode = 1
                    Else
                        MsgBox("輸入符號無效")
                    End If
                Else
                    MsgBox("輸入符號無效")
                End If
            End If
        End If
        If mode = 1 And b7.Text = "" Then
            b7.Text = A
            Call check()
            Call computer()
            Call check()
        End If
    End Sub

    Private Sub b8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b8.Click
        
        If mode = 0 Then
            A = TextBox1.Text
            B = TextBox2.Text
            If Len(A) = 0 Or Len(B) = 0 Then
                MsgBox("輸入符號無效")
            End If
            If Len(A) > 0 And Len(B) > 0 Then
                If (Asc(A) >= Asc("A") And Asc(A) <= Asc("Z")) Or (Asc(A) >= Asc("a") And Asc(A) <= Asc("z")) Then
                    If (Asc(B) >= Asc("A") And Asc(B) <= Asc("Z")) Or (Asc(B) >= Asc("a") And Asc(B) <= Asc("z")) Then
                        mode = 1
                    Else
                        MsgBox("輸入符號無效")
                    End If
                Else
                    MsgBox("輸入符號無效")
                End If
            End If
        End If
        If mode = 1 And b8.Text = "" Then
            b8.Text = A
            Call check()
            Call computer()
            Call check()
        End If
    End Sub

    Private Sub b9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b9.Click
       
        If mode = 0 Then
            A = TextBox1.Text
            B = TextBox2.Text
            If Len(A) = 0 Or Len(B) = 0 Then
                MsgBox("輸入符號無效")
            End If
            If Len(A) > 0 And Len(B) > 0 Then
                If (Asc(A) >= Asc("A") And Asc(A) <= Asc("Z")) Or (Asc(A) >= Asc("a") And Asc(A) <= Asc("z")) Then
                    If (Asc(B) >= Asc("A") And Asc(B) <= Asc("Z")) Or (Asc(B) >= Asc("a") And Asc(B) <= Asc("z")) Then
                        mode = 1
                    Else
                        MsgBox("輸入符號無效")
                    End If
                Else
                    MsgBox("輸入符號無效")
                End If
            End If
        End If
        If mode = 1 And b9.Text = "" Then
            b9.Text = A
            Call check()
            Call computer()
            Call check()
        End If
    End Sub
End Class
