Public Class Form1
    Dim bmp As Bitmap
    Dim kt As Integer = 0
    Dim p As Point
    Dim pb() As PictureBox
    Dim difficulty As Integer = 3
    Dim irr As Integer = 0
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim ost As Double = 0
        Select Case C1.Text
            Case "極簡單"
                difficulty = 2
            Case "超簡單"
                difficulty = 3
            Case "簡單"
                difficulty = 4
            Case "普通"
                difficulty = 5
            Case "難"
                difficulty = 6
            Case "困難"
                difficulty = 7
            Case "超困難"
                difficulty = 8
            Case "極困難"
                difficulty = 9
        End Select
        If Val(T1.Text) <= 0 Or Val(T1.Text) > 5 Then
            MsgBox("圖形比率設定錯誤")
        Else
            ost = Val(T1.Text)
            Dim OFD As OpenFileDialog = New OpenFileDialog
            If OFD.ShowDialog = DialogResult.OK Then
                Try
                    If Not (pb Is Nothing) Then
                        For i = 0 To UBound(pb)
                            Me.Controls.Remove(pb(i))
                        Next
                    End If

                    bmp = New Bitmap(OFD.FileName)
                    If ost <> 1 Then
                        Dim nbmp As Bitmap = New Bitmap(CInt(bmp.Width * ost), CInt(bmp.Height * ost))
                        Dim gs As Graphics = System.Drawing.Graphics.FromImage(nbmp)
                        gs.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
                        bmp = New Bitmap(nbmp)
                    End If
                    PictureBox1.Width = (bmp.Width / difficulty)
                    PictureBox1.Height = (bmp.Height / difficulty)
                    Dim sbmp As Bitmap = New Bitmap(PictureBox1.Width, PictureBox1.Height)
                    Dim g As Graphics = System.Drawing.Graphics.FromImage(sbmp)
                    g.DrawImage(bmp, 0, 0, sbmp.Width, sbmp.Height)
                    PictureBox1.Image = sbmp
                    ReDim pb(difficulty ^ 2)
                    pb(0) = New PictureBox
                    For i = 1 To difficulty ^ 2
                        pb(i) = New PictureBox
                        pb(i).Width = bmp.Width / difficulty
                        pb(i).Height = bmp.Height / difficulty
                        AddHandler pb(i).MouseDown, AddressOf N_MouseDown
                        AddHandler pb(i).MouseMove, AddressOf N_MouseMove
                        AddHandler pb(i).MouseUp, AddressOf N_MouseUp
                        pb(i).Top = ((589 - bmp.Height) / 2) + (Fix((i - 1) / difficulty) * (bmp.Height / difficulty))
                        pb(i).Left = 175 + ((((i - 1) Mod difficulty)) * (bmp.Width / difficulty))
                        pb(i).BorderStyle = BorderStyle.FixedSingle
                        Dim bmpk = New Bitmap(pb(i).Width, pb(i).Height)
                        Dim y = CInt((Fix((i - 1) / difficulty) * (bmp.Height / difficulty))) : Dim x = CInt((((i - 1) Mod difficulty)) * (bmp.Width / difficulty))
                        For s1 = x To x + bmpk.Width - 1
                            For s2 = y To y + bmpk.Height - 1
                                bmpk.SetPixel(s1 - x, s2 - y, bmp.GetPixel(s1, s2))
                            Next
                        Next
                        pb(i).Image = bmpk
                        Me.Controls.Add(pb(i))
                    Next
                    Call Ref()
                Catch ex As Exception
                    MsgBox("這個好像不是圖檔，或許你可以在試一次")
                End Try
            End If
        End If
    End Sub
    Private Sub N_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        Dim sk As PictureBox
        sk = CType(sender, PictureBox)
        For i = 1 To UBound(pb)
            If pb(i).Equals(sk) Then
                kt = i
                p = New Point(e.X, e.Y)
                Exit For
            End If
        Next
    End Sub
    Private Sub N_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        If pb(kt).Equals(CType(sender, PictureBox)) Then
            pb(kt).Top += (e.Y - p.Y)
            pb(kt).Left += (e.X - p.X)
            pb(kt).BringToFront()
        End If
    End Sub
    Private Sub N_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        If pb(kt).Equals(CType(sender, PictureBox)) Then
            pb(kt).Top += (e.Y - p.Y)
            pb(kt).Left += (e.X - p.X)
            pb(kt).BringToFront()
        End If
        kt = 0
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If check() Then
            MsgBox("恭喜正確")
        Else
            MsgBox("錯誤！ 請修正！")
        End If
    End Sub
    Private Function check()
        Try
            Dim cpb(difficulty, difficulty) As PictureBox
            For i = 1 To difficulty
                For j = 1 To difficulty
                    cpb(i, j) = pb(((i - 1) * difficulty) + j)
                Next
            Next
            For i = 1 To difficulty
                For j = 1 To difficulty
                    If i <> 1 And j <> 1 Then
                        If cpb(i, j).Left < cpb(i, j - 1).Left Then
                            Return False
                        End If
                        If cpb(i, j).Top < cpb(i, j).Top Then
                            Return False
                        End If
                    ElseIf i = 1 And j <> 1 Then
                        If cpb(i, j).Left < cpb(i, j - 1).Left Then
                            Return False
                        End If
                    ElseIf i <> 1 And j = 1 Then
                        If cpb(i, j).Top < cpb(i, j).Top Then
                            Return False
                        End If
                    End If
                Next
            Next
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Private Sub Ref()
        For i = 1 To UBound(pb)
            For j = i + 1 To UBound(pb)
                Dim k = Fix(Rnd() * 10)
                If k > 5 Then
                    Dim r1 = pb(i).Top
                    Dim r2 = pb(i).Left
                    pb(i).Top = pb(j).Top
                    pb(i).Left = pb(j).Left
                    pb(j).Top = r1
                    pb(j).Left = r2
                End If
            Next
        Next
    End Sub

    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        PictureBox1.ContextMenuStrip = ContextMenuStrip1
    End Sub

    Private Sub 放大ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 放大ToolStripMenuItem.Click
        PictureBox1.Width *= 1.1
        PictureBox1.Height *= 1.1
        Dim nbmp As Bitmap = New Bitmap(PictureBox1.Width, PictureBox1.Height)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(nbmp)
        g.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
        PictureBox1.Image = nbmp
    End Sub

    Private Sub 縮小ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 縮小ToolStripMenuItem.Click
        PictureBox1.Width *= 0.9
        PictureBox1.Height *= 0.9
        Dim nbmp As Bitmap = New Bitmap(PictureBox1.Width, PictureBox1.Height)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(nbmp)
        g.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
        PictureBox1.Image = nbmp
    End Sub

    Private Sub 縮小07ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 縮小07ToolStripMenuItem.Click
        PictureBox1.Width *= 0.7
        PictureBox1.Height *= 0.7
        Dim nbmp As Bitmap = New Bitmap(PictureBox1.Width, PictureBox1.Height)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(nbmp)
        g.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
        PictureBox1.Image = nbmp
    End Sub

    Private Sub 放大15ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 放大15ToolStripMenuItem.Click
        PictureBox1.Width *= 1.5
        PictureBox1.Height *= 1.5
        Dim nbmp As Bitmap = New Bitmap(PictureBox1.Width, PictureBox1.Height)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(nbmp)
        g.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
        PictureBox1.Image = nbmp
    End Sub

    Private Sub 放大2ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 放大2ToolStripMenuItem.Click
        PictureBox1.Width *= 2
        PictureBox1.Height *= 2
        Dim nbmp As Bitmap = New Bitmap(PictureBox1.Width, PictureBox1.Height)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(nbmp)
        g.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
        PictureBox1.Image = nbmp
    End Sub

    Private Sub 縮小05ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 縮小05ToolStripMenuItem.Click
        PictureBox1.Width *= 0.5
        PictureBox1.Height *= 0.5
        Dim nbmp As Bitmap = New Bitmap(PictureBox1.Width, PictureBox1.Height)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(nbmp)
        g.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
        PictureBox1.Image = nbmp
    End Sub

    Private Sub C1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles C1.Click

    End Sub

    Private Sub C1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles C1.SelectedIndexChanged

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim ost As Double = 0
        Select Case C1.Text
            Case "極簡單"
                difficulty = 2
            Case "超簡單"
                difficulty = 3
            Case "簡單"
                difficulty = 4
            Case "普通"
                difficulty = 5
            Case "難"
                difficulty = 6
            Case "困難"
                difficulty = 7
            Case "超困難"
                difficulty = 8
            Case "極困難"
                difficulty = 9
        End Select
        ost = Val(T1.Text)
            Try
                If Not (pb Is Nothing) Then
                    For i = 0 To UBound(pb)
                        Me.Controls.Remove(pb(i))
                    Next
                End If
            bmp = New Bitmap(ImageList1.Images((irr Mod 5)))
            irr += 1
            ost = 1
                If ost <> 1 Then
                    Dim nbmp As Bitmap = New Bitmap(CInt(bmp.Width * ost), CInt(bmp.Height * ost))
                    Dim gs As Graphics = System.Drawing.Graphics.FromImage(nbmp)
                    gs.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
                    bmp = New Bitmap(nbmp)
                End If
                PictureBox1.Width = (bmp.Width / difficulty)
                PictureBox1.Height = (bmp.Height / difficulty)
                Dim sbmp As Bitmap = New Bitmap(PictureBox1.Width, PictureBox1.Height)
                Dim g As Graphics = System.Drawing.Graphics.FromImage(sbmp)
                g.DrawImage(bmp, 0, 0, sbmp.Width, sbmp.Height)
                PictureBox1.Image = sbmp
                ReDim pb(difficulty ^ 2)
                pb(0) = New PictureBox
                For i = 1 To difficulty ^ 2
                    pb(i) = New PictureBox
                    pb(i).Width = bmp.Width / difficulty
                    pb(i).Height = bmp.Height / difficulty
                    AddHandler pb(i).MouseDown, AddressOf N_MouseDown
                    AddHandler pb(i).MouseMove, AddressOf N_MouseMove
                    AddHandler pb(i).MouseUp, AddressOf N_MouseUp
                    pb(i).Top = ((589 - bmp.Height) / 2) + (Fix((i - 1) / difficulty) * (bmp.Height / difficulty))
                    pb(i).Left = 175 + ((((i - 1) Mod difficulty)) * (bmp.Width / difficulty))
                    pb(i).BorderStyle = BorderStyle.FixedSingle
                    Dim bmpk = New Bitmap(pb(i).Width, pb(i).Height)
                    Dim y = CInt((Fix((i - 1) / difficulty) * (bmp.Height / difficulty))) : Dim x = CInt((((i - 1) Mod difficulty)) * (bmp.Width / difficulty))
                    For s1 = x To x + bmpk.Width - 1
                        For s2 = y To y + bmpk.Height - 1
                            bmpk.SetPixel(s1 - x, s2 - y, bmp.GetPixel(s1, s2))
                        Next
                    Next
                    pb(i).Image = bmpk
                    Me.Controls.Add(pb(i))
                Next
                Call Ref()
            Catch ex As Exception
                MsgBox("這個好像不是圖檔，或許你可以在試一次")
            End Try
    End Sub
End Class
