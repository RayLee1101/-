Public Class Form1
    Dim bmp As Bitmap
    Dim pb() As PictureBox
    Dim difficulty As Integer = 3
    Dim rk As Double = 0.2
    Dim orp() As Integer
    Dim walk As Integer = 0
    Dim ansbmp As Bitmap
    Dim goal As Point
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Select Case C1.Text
            Case "極簡單"
                difficulty = 2
            Case "超簡單"
                difficulty = 3
            Case "簡單"
                difficulty = 4
            Case "普通"
                difficulty = 5
            Case "困難"
                difficulty = 6
            Case "超困難"
                difficulty = 7
            Case "極困難"
                difficulty = 8
        End Select
        rk = Val(T1.Text)
        If rk > 5 Or rk < 0 Then
            MsgBox("請輸入正確的影像縮放比例")
            Exit Sub
        End If
        Dim OFD As OpenFileDialog = New OpenFileDialog
        If Not (pb Is Nothing) Then
            For i = 1 To UBound(pb)
                Me.Controls.Remove(pb(i))
            Next
        End If
        If OFD.ShowDialog = DialogResult.OK Then
            Try
                bmp = New Bitmap(OFD.FileName)
                PB1.Left = 12
                PB1.Top = 188
                Dim nbmp As Bitmap = New Bitmap(CInt(bmp.Width * rk), CInt(bmp.Height * rk))
                Dim g As Graphics = System.Drawing.Graphics.FromImage(nbmp)
                g.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
                bmp = New Bitmap(nbmp)
                Dim kbmp As Bitmap = New Bitmap(CInt(bmp.Width / difficulty), CInt(bmp.Height / difficulty))
                Dim gp As Graphics = System.Drawing.Graphics.FromImage(kbmp)
                gp.DrawImage(bmp, 0, 0, kbmp.Width, kbmp.Height)
                PB1.Width = kbmp.Width : PB1.Height = kbmp.Height
                PB1.Image = kbmp
                ReDim pb(difficulty ^ 2)
                ReDim orp(difficulty ^ 2)
                Dim k1, k2 : k1 = 1 : k2 = 1
                walk = 0
                For i = 1 To UBound(pb)
                    Dim sbmp As Bitmap = New Bitmap(CInt(bmp.Width / difficulty), CInt(bmp.Height / difficulty))
                    For s1 = 0 To sbmp.Width - 1
                        For s2 = 0 To sbmp.Height - 1
                            Try
                                sbmp.SetPixel(s1, s2, bmp.GetPixel(s1 + ((k2 - 1) * sbmp.Width), s2 + ((k1 - 1) * sbmp.Height)))
                            Catch ex As Exception
                                'sbmp.SetPixel(s1, s2, sbmp.GetPixel(s1, s2 - 1)) 除3的誤差(本行待調整 不影響整體遊戲性)
                            End Try
                        Next
                    Next
                    orp(i) = i
                    pb(i) = New PictureBox
                    pb(i).Width = bmp.Width / difficulty
                    pb(i).Height = bmp.Height / difficulty
                    pb(i).Top = 150 + ((k1 - 1) * (pb(i).Height - 1))
                    pb(i).Left = 200 + ((k2 - 1) * (pb(i).Width - 1))
                    pb(i).BorderStyle = BorderStyle.FixedSingle
                    pb(i).Image = sbmp
                    AddHandler pb(i).Click, AddressOf N_Click
                    If i Mod difficulty = 0 Then
                        k1 += 1
                        k2 = 1
                    Else
                        k2 += 1
                    End If
                    Me.Controls.Add(pb(i))
                Next
                ansbmp = New Bitmap(pb(Fix(difficulty ^ 2 / 2) + 1).Image)
                pb(Fix(difficulty ^ 2 / 2) + 1).Image = Nothing
                MsgBox("試著移動方塊，並拼湊出消失的方塊，當你完成時，拼圖會吸引它出現！")
            Catch ex As Exception
                MsgBox("這個好像不是圖檔！ 或許你可以在試一次！")
            End Try
        End If
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        PB1.ContextMenuStrip = ContextMenuStrip1
    End Sub
    Private Sub N_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim dex As Integer
        For i = 1 To UBound(pb)
            If CType(sender, PictureBox).Equals(pb(i)) Then
                dex = i
                Exit For
            End If
        Next
        If dex + difficulty <= UBound(pb) Then
            If (pb(dex + difficulty).Image Is Nothing) Then
                Dim nbmp As Bitmap = New Bitmap(pb(dex).Image)
                pb(dex).Image = Nothing
                pb(dex + difficulty).Image = nbmp
                Dim p = orp(dex + difficulty)
                orp(dex + difficulty) = orp(dex)
                orp(dex) = p
                walk += 1
                If win() Then
                    Timer1.Start()
                End If
                Exit Sub
            End If
        End If
        If dex - difficulty > 0 Then
            If (pb(dex - difficulty).Image Is Nothing) Then
                Dim nbmp As Bitmap = New Bitmap(pb(dex).Image)
                pb(dex).Image = Nothing
                pb(dex - difficulty).Image = nbmp
                Dim p = orp(dex - difficulty)
                orp(dex - difficulty) = orp(dex)
                orp(dex) = p
                walk += 1
                If win() Then
                    Timer1.Start()
                End If
                Exit Sub
            End If
        End If
        If (dex - 1) Mod difficulty <> 0 Then
            If (pb(dex - 1).Image Is Nothing) Then
                Dim nbmp As Bitmap = New Bitmap(pb(dex).Image)
                pb(dex).Image = Nothing
                pb(dex - 1).Image = nbmp
                Dim p = orp(dex - 1)
                orp(dex - 1) = orp(dex)
                orp(dex) = p
                walk += 1
                If win() Then
                    Timer1.Start()
                End If
                Exit Sub
            End If
        End If
        If (dex + 1) Mod difficulty <> 1 Then
            If (pb(dex + 1).Image Is Nothing) Then
                Dim nbmp As Bitmap = New Bitmap(pb(dex).Image)
                pb(dex).Image = Nothing
                pb(dex + 1).Image = nbmp
                Dim p = orp(dex + 1)
                orp(dex + 1) = orp(dex)
                orp(dex) = p
                walk += 1
                If win() Then
                    Timer1.Start()
                End If
                Exit Sub
            End If
        End If
    End Sub
    Private Function win()
        For i = 1 To UBound(orp)
            If orp(i) <> i Then
                Return False
            End If
        Next
        MsgBox("真令人驚訝，你在短短的" & walk & "步就找到答案了！")
        goal.X = pb(Fix(difficulty ^ 2 / 2) + 1).Left
        goal.Y = pb(Fix(difficulty ^ 2 / 2) + 1).Top
        pb(Fix(difficulty ^ 2 / 2) + 1).Left = 10
        pb(Fix(difficulty ^ 2 / 2) + 1).Top = 400
        pb(Fix(difficulty ^ 2 / 2) + 1).Image = ansbmp
        Return True
    End Function

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        For i = 1 To 3
            pb(Fix(difficulty ^ 2 / 2) + 1).BringToFront()
            If pb(Fix(difficulty ^ 2 / 2) + 1).Left < goal.X Then
                pb(Fix(difficulty ^ 2 / 2) + 1).Left += 1
            End If
            If pb(Fix(difficulty ^ 2 / 2) + 1).Top > goal.Y Then
                pb(Fix(difficulty ^ 2 / 2) + 1).Top -= 1
            End If
            If pb(Fix(difficulty ^ 2 / 2) + 1).Top = goal.Y And pb(Fix(difficulty ^ 2 / 2) + 1).Left = goal.X Then
                PB1.Width = bmp.Width
                PB1.Height = bmp.Height
                PB1.Image = bmp
                PB1.Top = pb(1).Top
                PB1.Left = pb(1).Left
                PB1.BringToFront()
                Timer1.Stop()
            End If
        Next
    End Sub

    Private Sub 放大x2ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 放大x2ToolStripMenuItem.Click
        PB1.Width *= 2
        PB1.Height *= 2
        Dim nbmp As Bitmap = New Bitmap(PB1.Width, PB1.Height)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(nbmp)
        g.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
        PB1.Image = nbmp
    End Sub

    Private Sub 放大x15ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 放大x15ToolStripMenuItem.Click
        PB1.Width *= 1.5
        PB1.Height *= 1.5
        Dim nbmp As Bitmap = New Bitmap(PB1.Width, PB1.Height)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(nbmp)
        g.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
        PB1.Image = nbmp
    End Sub

    Private Sub 放大x12ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 放大x12ToolStripMenuItem.Click
        PB1.Width *= 1.2
        PB1.Height *= 1.2
        Dim nbmp As Bitmap = New Bitmap(PB1.Width, PB1.Height)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(nbmp)
        g.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
        PB1.Image = nbmp
    End Sub

    Private Sub 縮小x09ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 縮小x09ToolStripMenuItem.Click
        PB1.Width *= 0.9
        PB1.Height *= 0.9
        Dim nbmp As Bitmap = New Bitmap(PB1.Width, PB1.Height)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(nbmp)
        g.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
        PB1.Image = nbmp
    End Sub

    Private Sub 縮小x07ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 縮小x07ToolStripMenuItem.Click
        PB1.Width *= 0.7
        PB1.Height *= 0.7
        Dim nbmp As Bitmap = New Bitmap(PB1.Width, PB1.Height)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(nbmp)
        g.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
        PB1.Image = nbmp
    End Sub

    Private Sub 縮小x05ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 縮小x05ToolStripMenuItem.Click
        PB1.Width *= 0.5
        PB1.Height *= 0.5
        Dim nbmp As Bitmap = New Bitmap(PB1.Width, PB1.Height)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(nbmp)
        g.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
        PB1.Image = nbmp
    End Sub
    Private Sub Ref()
        Dim t = Fix(difficulty ^ 2 / 2) + 1
        For i = 1 To 10
            Dim ps = Fix(Rnd() * 10)

        Next
    End Sub
End Class
