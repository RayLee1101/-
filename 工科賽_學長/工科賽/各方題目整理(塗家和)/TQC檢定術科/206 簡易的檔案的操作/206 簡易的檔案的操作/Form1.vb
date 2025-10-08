Public Class Form1
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        OFD.ShowDialog()
        TextBox1.Text = OFD.FileName
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If TextBox1.Text = "" Then
            MsgBox("未輸入檔案路徑", , "提示")
        Else
            System.Diagnostics.Process.Start(TextBox1.Text)
        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If TextBox1.Text = "" Then
            MsgBox("未輸入檔案路徑", , "提示")
        Else
            SaveFileDialog1.Filter = "文字檔案(*.txt)|*.txt|所有檔案(*.*)|*.*"
            SaveFileDialog1.FileName = TextBox1.Text
            SaveFileDialog1.ShowDialog()
        End If
    End Sub
    Private Sub SaveFileDialog1_FileOk(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles SaveFileDialog1.FileOk
        Try
            FileCopy(TextBox1.Text, SaveFileDialog1.FileName)
            MsgBox("儲存成功...", , "提示")
        Catch ex As Exception
            MsgBox("儲存失敗", , "提示")
        End Try
    End Sub
    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Close()
    End Sub
End Class
