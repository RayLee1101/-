Public Class Form1
    Dim map(13, 13) As TextBox
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        For i = 1 To 13
            For j = 1 To 13
                map(i, j) = New TextBox
                map(i, j).Width = 25 : map(i, j).Height = 25
                map(i, j).Top = 50 + ((i - 1) * 30)
                map(i, j).Left = 200 + ((j - 1) * 30)
                map(i, j).BorderStyle = BorderStyle.FixedSingle
                map(i, j).TextAlign = HorizontalAlignment.Center
                Me.Controls.Add(map(i, j))
            Next
        Next
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        For i = 1 To 13
            For j = 1 To 13
                map(i, j).Text = ""
            Next
        Next
        Dim p As Point = New Point(Val(T1.Text) + 7, Val(T2.Text) + 7)
        Dim s = Val(T3.Text)
        map(p.X, p.Y).Text = s
        Dim o As Boolean = False
        While 1
            Dim lp As Point
            Dim ip = 1
            Dim dx, dy
            Dim nos = s

            If ((s Mod 7) + (p.X + p.Y) ^ 2) Mod 2 = 0 Then

                p.Y -= 1
                s += 1
                If p.X < 1 Or p.X > 13 Or p.Y < 0 Or p.Y > 13 Then
                    Call Ref()
                    Exit Sub
                End If
                map(p.X, p.Y).Text = s
                While 1
                    If ip = 1 Then
                        dx = -1 : dy = -1
                    ElseIf ip = 2 Then
                        dx = -1 : dy = 1
                    ElseIf ip = 3 Then
                        dx = 1 : dy = 1
                    ElseIf ip = 4 Then
                        dx = 1 : dy = -1
                    ElseIf ip = 5 Then
                        dx = -1 : dy = -1
                    End If

                    If o = False Then
                        o = True
                        dx = -1 : dy = 1
                        ip = 2
                    End If

                    p.X += dx : p.Y += dy
                    If p.X < 1 Or p.X > 13 Or p.Y < 1 Or p.Y > 13 Then
                        Call Ref()
                        Exit Sub
                    End If
                    If map(p.X, p.Y).Text <> "" Then    '沒有位移的特殊判斷
                        p = lp
                        Exit While
                    Else
                        s += 1
                        map(p.X, p.Y).Text = s
                    End If

                    If ip = 1 Then
                        If map(p.X + dx, p.Y + dy + 1).Text = "" Then
                            ip += 1
                        End If
                    ElseIf ip = 2 Then
                        If map(p.X + dx + 1, p.Y + dy).Text = "" Then
                            ip += 1
                        End If
                    ElseIf ip = 3 Then
                        If map(p.X + dx, p.Y + dy - 1).Text = "" Then

                            ip += 1
                        End If
                    ElseIf ip = 4 Then
                        If map(p.X + dx - 1, p.Y + dy).Text = "" Then
                            lp = New Point(p.X, p.Y)
                            ip += 1

                        End If
                    End If

                End While

                'Exit While

            Else
                p.Y += 1
                s += 1
                If p.X < 1 Or p.X > 13 Or p.Y < 0 Or p.Y > 13 Then
                    Call Ref()
                    Exit Sub
                End If
                map(p.X, p.Y).Text = s
                dx = -1 : dy = -1
                While 1
                    If ip = 1 Then
                        dx = -1 : dy = 1
                    ElseIf ip = 2 Then
                        dx = -1 : dy = -1
                    ElseIf ip = 3 Then
                        dx = 1 : dy = -1
                    ElseIf ip = 4 Then
                        dx = 1 : dy = 1
                    ElseIf ip = 5 Then
                        dx = -1 : dy = 1
                    End If

                    If o = False Then
                        o = True
                        dx = -1 : dy = -1
                        ip = 2
                    End If

                    p.X += dx : p.Y += dy
                    If p.X < 1 Or p.X > 13 Or p.Y < 0 Or p.Y > 13 Then
                        Call Ref()
                        Exit Sub
                    End If
                    If map(p.X, p.Y).Text <> "" Then     '沒有位移的特殊判斷
                        If lp.X <> 0 And lp.Y <> 0 Then
                            p = lp
                        Else
                            p.X -= dx : p.Y -= dy
                        End If
                        Exit While
                    Else
                        s += 1
                        map(p.X, p.Y).Text = s
                    End If
                    

                    If ip = 1 Then
                        If map(p.X + dx, p.Y + dy - 1).Text = "" Then
                            ip += 1
                        End If
                    ElseIf ip = 2 Then
                        If map(p.X + dx + 1, p.Y + dy).Text = "" Then
                            ip += 1
                        End If
                    ElseIf ip = 3 Then
                        If map(p.X + dx, p.Y + dy + 1).Text = "" Then

                            ip += 1
                        End If
                    ElseIf ip = 4 Then
                        If map(p.X + dx - 1, p.Y + dy).Text = "" Then
                            lp = New Point(p.X, p.Y)
                            ip += 1
                        End If
                    End If

                End While

                'Exit While
            End If
        End While
    End Sub
    Private Sub Ref()
        For i = 1 To 13
            For j = 1 To 13
                If map(i, j).Text = "" Then
                    map(i, j).Text = 0
                End If
            Next
        Next
    End Sub
End Class
