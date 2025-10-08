Public Class Form1
    Dim His() As String
    Dim ip = 0
    Dim kst() As ToolStripMenuItem
    Private Sub 新網頁ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 新網頁ToolStripMenuItem.Click
        Dim w = "<html>" & vbNewLine & "<body>" & vbNewLine & "</body>" & vbNewLine & "</html>"
        R1.Text = w
    End Sub
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Me.Load
        ReDim His(ip)
    End Sub

    Private Sub 開啟網頁ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 開啟網頁ToolStripMenuItem.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        Dim w = ""
        OFD.ShowDialog()
        FileOpen(1, OFD.FileName, OpenMode.Input)
        While Not EOF(1)
            w = w & LineInput(1) & vbNewLine
        End While
        R1.Text = w
        ip += 1
        ReDim Preserve His(ip) : His(ip) = OFD.FileName
        MenuStrip1.Items.Remove(MenuStrip1.Items(1))
        Dim k As New ToolStripMenuItem("開啟記錄R")

        For i = 1 To ip
            Dim kt As New ToolStripMenuItem(His(i))
            AddHandler kt.Click, AddressOf N_Click
            k.DropDownItems.Add(kt)
            ReDim Preserve kst(i) : kst(i) = New ToolStripMenuItem(His(i))
        Next
        MenuStrip1.Items.Add(k)
        FileClose(1)
    End Sub

    Private Sub TabControl1_Selected(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TabControlEventArgs) Handles TabControl1.Selected

    End Sub

    Private Sub TabControl1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControl1.Click

    End Sub
    Private Sub N_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim k = CType(sender, ToolStripMenuItem)
        Dim w = ""
        FileOpen(1, k.Text, OpenMode.Input)
        While Not EOF(1)
            w = w & LineInput(1) & vbNewLine
        End While
        FileClose(1)
        R1.Text = w
    End Sub
    Private Sub R1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R1.TextChanged
        WB1.DocumentText = R1.Text
    End Sub
End Class
