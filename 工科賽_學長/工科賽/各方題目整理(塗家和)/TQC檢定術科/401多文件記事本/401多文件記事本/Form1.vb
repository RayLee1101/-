Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub 新增視窗WToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 新增視窗WToolStripMenuItem.Click
        Dim nb As Form2 = New Form2
        nb.MdiParent = Me
        nb.Show()
    End Sub

    Private Sub 儲存SToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 儲存SToolStripMenuItem.Click
        Dim active As Form2 = Me.ActiveMdiChild
        If Not (active Is Nothing) Then
            If SaveFileDialog1.ShowDialog = DialogResult.OK Then
                FileOpen(1, SaveFileDialog1.FileName, OpenMode.Binary)
                FilePut(1, active.RichTextBox1.Text)
                FileClose(1)
            End If
        End If

    End Sub

    Private Sub 開啟OToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 開啟OToolStripMenuItem.Click
        If OpenFileDialog1.ShowDialog = DialogResult.OK Then
            FileOpen(1, OpenFileDialog1.FileName, OpenMode.Binary)
            Dim len = LOF(1)
            Dim data As New String(" ", len)
            FileGet(1, data)
            FileClose(1)
            Dim fb As Form2 = New Form2
            fb.Text = OpenFileDialog1.FileName
            fb.MdiParent = Me
            fb.RichTextBox1.Text = data
            fb.Show()
        End If
    End Sub

    Private Sub 結束XToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 結束XToolStripMenuItem.Click
        Close()
    End Sub

    Private Sub 複製CToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 複製CToolStripMenuItem.Click
        Dim active As Form2 = Me.ActiveMdiChild
        If Not (active Is Nothing) Then
            My.Computer.Clipboard.SetText(active.RichTextBox1.SelectedText)
        End If
    End Sub

    Private Sub 貼上PToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 貼上PToolStripMenuItem.Click
        Dim active As Form2 = Me.ActiveMdiChild
        If Not (active Is Nothing) Then
            Dim k = active.RichTextBox1.Text
            Dim t = active.RichTextBox1.SelectionStart
            active.RichTextBox1.Text = Mid(k, 1, t) & My.Computer.Clipboard.GetText & Mid(k, t + 1)
            active.RichTextBox1.SelectionStart = t
            active.RichTextBox1.SelectionLength = Len(My.Computer.Clipboard.GetText)
        End If
    End Sub

    Private Sub 剪下TToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 剪下TToolStripMenuItem.Click
        Dim active As Form2 = Me.ActiveMdiChild
        If Not (active Is Nothing) Then
            My.Computer.Clipboard.SetText(active.RichTextBox1.SelectedText)
            Dim k = active.RichTextBox1.Text
            Dim t = active.RichTextBox1.SelectionStart
            Dim s = active.RichTextBox1.SelectionLength
            active.RichTextBox1.Text = Mid(k, 1, t) & Mid(k, 1 + s + t)
            active.RichTextBox1.SelectionStart = t
        End If
    End Sub

    Private Sub 搜尋SToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 搜尋SToolStripMenuItem.Click
        Form3.Show()
    End Sub
End Class
