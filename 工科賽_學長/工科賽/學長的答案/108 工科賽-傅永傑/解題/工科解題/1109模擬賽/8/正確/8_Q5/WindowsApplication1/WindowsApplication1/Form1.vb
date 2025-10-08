Imports MSScriptControl
Public Class Form1
    Dim Bt As New Bitmap(500, 500)
    Dim G As Graphics = Graphics.FromImage(Bt)
    Dim All As Integer
    Dim Textb(999) As TextBox
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        '動態生成
        All += 1
        Textb(All) = New TextBox
        Textb(All).Size = New Size(300, 25)
        Textb(All).Location = New Point(550, 40 + (All * 30))
        Controls.Add(Textb(All))

    End Sub
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        '繪製
        Pic()
        For I = 1 To All
            If Textb(I).Text <> "" Then
                Dim Str() As String = Textb(I).Text.Split("=")
                Dim XN, YN As Integer
                XN = 500 / 20 : YN = 500 / 20
                Dim Rand As New Random
                Dim NewPen As New Pen(Brushes.Black)
                NewPen.Color = Color.FromArgb(Rand.Next(0, 256), Rand.Next(0, 256), Rand.Next(0, 256))
                If UCase(Str(0)) = "Y" Then
                    Dim A1 As New PointF(250, 250)
                    For x = -10 To 10 Step 0.01
                        Dim Ans As New ScriptControl
                        Ans.Language = "VBSCRIPT"
                        Dim Y As Double = Ans.Eval(Conver(x, Str(1)))
                        Dim O As New PointF(250 + x * XN, 250 - Y * YN)
                        If Y >= -10 And Y <= 10 Then '畫線
                            If x <> -10 Then
                                G.DrawLine(NewPen, A1, O)
                            End If
                        End If
                        A1 = O
                    Next
                Else
                    Dim A1 As New PointF(250, 250)
                    For y = -10 To 10 Step 0.01
                        Dim Ans As New ScriptControl
                        Ans.Language = "VBSCRIPT"
                        Dim x As Double = Ans.Eval(Conver(y, Str(1)))
                        Dim O As New PointF(250 + x * XN, 250 - y * YN)
                        If x >= -10 And x <= 10 Then '畫線
                            If y <> -10 Then
                                G.DrawLine(NewPen, A1, O)
                            End If
                        End If
                        A1 = O
                    Next
                End If
                PictureBox1.Image = Bt
            End If

        Next

    End Sub
    Function Conver(ByVal n As Double, ByVal Str As String) As String
        Dim Que As New Queue
        Que.Clear()
        For j = 1 To Len(Str)
            If IsNumeric(Mid(Str, j, 1)) Then '如果是數字
                Que.Enqueue(Val(Mid(Str, j, 1)))
            ElseIf UCase(Mid(Str, j, 1)) = "X" Or UCase(Mid(Str, j, 1)) = "Y" Then '如果是X
                If j <> 1 Then
                    If IsNumeric(Mid(Str, j - 1, 1)) = True Or Mid(Str, j - 1, 1) <> "+" And Mid(Str, j - 1, 1) <> "-" And Mid(Str, j - 1, 1) <> "*" And Mid(Str, j - 1, 1) <> "/" And Mid(Str, j - 1, 1) <> "^" Then
                        Que.Enqueue("*")
                    End If
                End If
                Que.Enqueue(n)
            ElseIf Mid(Str, j, 1) = "+" Or Mid(Str, j, 1) = "-" Or Mid(Str, j, 1) = "*" Or Mid(Str, j, 1) = "/" Or Mid(Str, j, 1) = "^" Then '如果是運算元
                Que.Enqueue(Mid(Str, j, 1))
            ElseIf UCase(Mid(Str, j, 1)) = "C" Or UCase(Mid(Str, j, 1)) = "S" Then '如果是SIN COS
                j += 3
                If UCase(Mid(Str, j, 1)) = "C" Then
                    Que.Enqueue(Math.Cos(n))
                Else
                    Que.Enqueue(Math.Sin(n))
                End If
            End If
        Next
        Dim Ans As String = ""
        Do Until Que.Count = 0
            Ans &= Que.Dequeue
        Loop
        Return Ans
    End Function
    Sub Pic()
        G.Clear(Color.White)
        'x
        G.DrawLine(Pens.Black, 0, 250, 500, 250)
        'y
        G.DrawLine(Pens.Black, 250, 0, 250, 500)


    End Sub
End Class
