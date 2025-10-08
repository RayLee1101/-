Public Class Form1

    Private Sub N熱門新片ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles N熱門新片ToolStripMenuItem.Click
        Ls1.Items.Clear()
        Ls1.Items.Add("N 鬼使神差")
        Ls1.Items.Add("N 地海戰記")
        Ls1.Items.Add("N 亞瑟的奇幻王國")
        Ls1.Items.Add("N 夏綠蒂的網")
        Ls1.Items.Add("N 花田少年史")
        Ls1.Items.Add("N 惡靈戰警")
        Ls1.Items.Add("N 血鑽石")
        Label2.Visible = True : Label3.Visible = True
        Label3.Text = "100"
    End Sub

    Private Sub S經典動畫ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles S經典動畫ToolStripMenuItem.Click
        Ls1.Items.Clear()
        Ls1.Items.Add("S 白雪公主")
        Ls1.Items.Add("S 小鹿斑比")
        Ls1.Items.Add("S 愛麗絲夢遊仙境")
        Ls1.Items.Add("S 101忠狗")
        Ls1.Items.Add("S 小美人魚")
        Label2.Visible = True : Label3.Visible = True
        Label3.Text = "50"
    End Sub
    Sub count()
        Dim ans = 0
        For i = 0 To Ls2.Items.Count - 1
            If Mid(Ls2.Items(i), 1, 1) = "N" Then
                ans += 100
            ElseIf Mid(Ls2.Items(i), 1, 1) = "S" Then
                ans += 50
            End If
        Next
        Label6.Text = Ls2.Items.Count
        Label8.Text = ans
        Label10.Text = DateDiff(DateInterval.Day, DateTime.Today, DateTimePicker1.Value)
        TextBox1.Text = ans + (10 * Val(Label6.Text) * Val(Label10.Text))
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        DateTimePicker1.MinDate = DateTime.Today
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If Ls1.SelectedItem <> Nothing Then
            Ls2.Items.Add(Ls1.SelectedItem)
            Ls1.Items.Remove(Ls1.SelectedItem)
            Call count()
        Else
            MsgBox("請選擇要租的影片", , "提示")
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If Ls2.SelectedItem <> Nothing Then
            Ls1.Items.Add(Ls2.SelectedItem)
            Ls2.Items.Remove(Ls2.SelectedItem)
            Call count()
        Else
            MsgBox("請選擇不租的影片", , "提示")
        End If
    End Sub

    Private Sub 結束ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 結束ToolStripMenuItem.Click
        Close()
    End Sub

    Private Sub DateTimePicker1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateTimePicker1.ValueChanged
        Call count()
    End Sub

    Private Sub 重新選擇ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 重新選擇ToolStripMenuItem.Click
        Ls2.Items.Clear()
        Select Case Label3.Text
            Case "50"
                Ls1.Items.Clear()
                Ls1.Items.Add("S 白雪公主")
                Ls1.Items.Add("S 小鹿斑比")
                Ls1.Items.Add("S 愛麗絲夢遊仙境")
                Ls1.Items.Add("S 101忠狗")
                Ls1.Items.Add("S 小美人魚")
            Case "100"
                Ls1.Items.Clear()
                Ls1.Items.Add("N 鬼使神差")
                Ls1.Items.Add("N 地海戰記")
                Ls1.Items.Add("N 亞瑟的奇幻王國")
                Ls1.Items.Add("N 夏綠蒂的網")
                Ls1.Items.Add("N 花田少年史")
                Ls1.Items.Add("N 惡靈戰警")
                Ls1.Items.Add("N 血鑽石")
        End Select
        DateTimePicker1.Value = DateTime.Today
        Call count()
    End Sub
End Class
