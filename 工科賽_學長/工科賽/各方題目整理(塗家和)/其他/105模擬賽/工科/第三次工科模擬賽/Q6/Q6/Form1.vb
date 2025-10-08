Public Class Form1
    Dim pb() As PictureBox
    Dim difficulty = 2
    Dim bmp As Bitmap
    Dim ans() As Integer
    Dim dex As Integer
    Dim walk = 0
    Dim ansbmp As Bitmap
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        PictureBox1.Image = ImageList1.Images(0)
        bmp = New Bitmap(361, 241)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp)
        g.DrawImage(ImageList1.Images(0), 0, 0, bmp.Width, bmp.Height)
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If Not (pb Is Nothing) Then
            For i = 1 To UBound(pb)
                Me.Controls.Remove(pb(i))
            Next
        End If
        walk = 0
        L3.Visible = False
        Select Case C1.Text
            Case "2*2"
                difficulty = 2
            Case "3*3"
                difficulty = 3
        End Select
        ReDim pb(difficulty * difficulty), ans(difficulty * difficulty)
        For i = 1 To UBound(ans)
            ans(i) = i
        Next
        Dim k1 = 1 : Dim k2 = 1
        For i = 1 To UBound(pb)
            pb(i) = New PictureBox
            pb(i).Width = 360 / difficulty
            pb(i).Height = 240 / difficulty
            pb(i).Top = 150 + ((k2 - 1) * (240 / difficulty))
            pb(i).Left = 100 + ((k1 - 1) * (360 / difficulty))
            AddHandler pb(i).Click, AddressOf N_Click
            Dim nbmp As Bitmap = New Bitmap(pb(i).Width, pb(i).Height)
            For s1 = 0 To nbmp.Width - 1
                For s2 = 0 To nbmp.Height - 1
                    nbmp.SetPixel(s1, s2, bmp.GetPixel(s1 + ((k1 - 1) * (360 / difficulty)), s2 + ((k2 - 1) * (240 / difficulty))))
                Next
            Next
            pb(i).Image = nbmp
            Me.Controls.Add(pb(i))
            If i Mod difficulty = 0 Then
                k1 = 1
                k2 += 1
            Else
                k1 += 1
            End If
        Next
        For i = 1 To UBound(pb)
            Dim k = Fix(Rnd() * UBound(pb)) + 1
            Dim nbmp As Bitmap = New Bitmap(pb(i).Image)
            Dim nbmp2 As Bitmap = New Bitmap(pb(k).Image)
            pb(i).Image = nbmp2
            pb(k).Image = nbmp
            Dim ps = ans(i)
            ans(i) = ans(k)
            ans(k) = ps
        Next
        Dim pr = Fix(Rnd() * UBound(pb)) + 1
        ansbmp = New Bitmap(pb(pr).Image)
        dex = pr
        pb(pr).Image = Nothing
        Button2.Enabled = False
        Button1.Enabled = True
    End Sub
    Private Sub N_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not (CType(sender, PictureBox).Image Is Nothing) Then
            Dim sm = 0
            For i = 1 To UBound(pb)
                If pb(i).Equals(CType(sender, PictureBox)) Then
                    sm = i
                    Exit For
                End If
            Next
            Dim sbmp As Bitmap = New Bitmap(CType(sender, PictureBox).Image)
            pb(dex).Image = sbmp
            CType(sender, PictureBox).Image = Nothing
            Dim kp = ans(sm)
            ans(sm) = ans(dex)
            ans(dex) = kp
            dex = sm
            walk += 1
            If Win() Then
                MsgBox("恭喜完成")
                pb(dex).Image = ansbmp
                L3.Text = "共走了" & walk & "步"
                L3.Visible = True
            End If
        End If
    End Sub
    Private Function Win()
        For i = 1 To UBound(ans)
            If ans(i) <> i Then
                Return False
            End If
        Next
        Return True
    End Function

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        End
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If Not (pb Is Nothing) Then
            For i = 1 To UBound(pb)
                Me.Controls.Remove(pb(i))
            Next
        End If
        walk = 0
        L3.Visible = False
        Select Case C1.Text
            Case "2*2"
                difficulty = 2
            Case "3*3"
                difficulty = 3
        End Select
        ReDim pb(difficulty * difficulty), ans(difficulty * difficulty)
        For i = 1 To UBound(ans)
            ans(i) = i
        Next
        Dim k1 = 1 : Dim k2 = 1
        For i = 1 To UBound(pb)
            pb(i) = New PictureBox
            pb(i).Width = 360 / difficulty
            pb(i).Height = 240 / difficulty
            pb(i).Top = 150 + ((k2 - 1) * (240 / difficulty))
            pb(i).Left = 100 + ((k1 - 1) * (360 / difficulty))
            AddHandler pb(i).Click, AddressOf N_Click
            Dim nbmp As Bitmap = New Bitmap(pb(i).Width, pb(i).Height)
            For s1 = 0 To nbmp.Width - 1
                For s2 = 0 To nbmp.Height - 1
                    nbmp.SetPixel(s1, s2, bmp.GetPixel(s1 + ((k1 - 1) * (360 / difficulty)), s2 + ((k2 - 1) * (240 / difficulty))))
                Next
            Next
            pb(i).Image = nbmp
            Me.Controls.Add(pb(i))
            If i Mod difficulty = 0 Then
                k1 = 1
                k2 += 1
            Else
                k1 += 1
            End If
        Next
        For i = 1 To UBound(pb)
            Dim k = Fix(Rnd() * UBound(pb)) + 1
            Dim nbmp As Bitmap = New Bitmap(pb(i).Image)
            Dim nbmp2 As Bitmap = New Bitmap(pb(k).Image)
            pb(i).Image = nbmp2
            pb(k).Image = nbmp
            Dim ps = ans(i)
            ans(i) = ans(k)
            ans(k) = ps
        Next
        Dim pr = Fix(Rnd() * UBound(pb)) + 1
        ansbmp = New Bitmap(pb(pr).Image)
        dex = pr
        pb(pr).Image = Nothing
    End Sub
End Class
