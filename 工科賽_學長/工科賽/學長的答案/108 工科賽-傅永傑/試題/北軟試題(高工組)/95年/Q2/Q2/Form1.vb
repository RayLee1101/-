Public Class Form1

    Private Sub DriveListBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Driver1.SelectedIndexChanged
        Dir1.Path = Driver1.Drive
    End Sub

    Private Sub Dir1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Dir1.SelectedIndexChanged
        FL1.Path = Dir1.Path
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If R1.Checked Then
            Dim bmp As Bitmap = New Bitmap(FL1.Path & "\" & FL1.SelectedItem.ToString)
            Dim bmp2 As Bitmap = New Bitmap(147, 126)
            Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp2)
            g.DrawImage(bmp, 0, 0, 147, 126)
            P1.Image = bmp2
        Else
            Dim bmp As Bitmap = New Bitmap(FL1.Path & "\" & FL1.SelectedItem.ToString)
            Dim bmp2 As Bitmap = New Bitmap(147, 126)
            Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp2)
            g.DrawImage(bmp, 0, 0, 147, 126)
            P2.Image = bmp2
        End If
    End Sub

    Private Sub HScrollBar1_Scroll(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles HScrollBar1.Scroll
        T5.Text = HScrollBar1.Value
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        T1.Text = ""
        T2.Text = ""
        C1.Text = 1
        T3.Text = ""
        T4.Text = ""
        T5.Text = 0
        T6.Text = ""
        T7.Text = ""
        L1.Visible = False
        HScrollBar1.Value = 0
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim a = Val(T1.Text) : Dim b = Val(T2.Text) : Dim c = Val(C1.Text)
        Dim d = Val(T3.Text) : Dim e2 = Val(T4.Text) : Dim f = Val(T5.Text)
        If (a * e2) - (b * d) = 0 Then
            Try
                Dim bmp As Bitmap = New Bitmap(P1.Image)
                P1.Image = New Bitmap(P2.Image)
                P2.Image = New Bitmap(bmp)
                L1.Visible = True
            Catch ex As Exception
                MsgBox("請先載入圖片")
            End Try
        Else
            L1.Visible = False
            T6.Text = (c * e2 - b * f) / (a * e2 - b * d)
            T7.Text = (a * f - c * d) / (a * e2 - b * d)
        End If
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        End
    End Sub
End Class
