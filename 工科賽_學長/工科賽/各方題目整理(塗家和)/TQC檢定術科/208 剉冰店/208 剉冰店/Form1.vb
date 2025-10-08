Public Class Form1
    Private Sub 八寶冰ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 八寶冰ToolStripMenuItem.Click
        If 八寶冰ToolStripMenuItem.Checked = True Then
            八寶冰ToolStripMenuItem.Checked = False
            L1.Items.Clear()
            L2.Items.Clear()
            Lb2.Text = "請選擇冰品"
            TextBox1.Text = "1"
            Lb1.Text = "0"
            TextBox2.Text = ""
        Else
            If 水果冰ToolStripMenuItem.Checked = False Then
                八寶冰ToolStripMenuItem.Checked = True
                Lb2.Text = "八寶冰"
                L1.Items.Clear()
                L2.Items.Clear()
                L1.Items.Add("紅豆")
                L1.Items.Add("綠豆")
                L1.Items.Add("薏仁")
                L1.Items.Add("珍珠")
                L1.Items.Add("芋頭")
                Lb1.Text = "25"
                TextBox2.Text = Val(Lb1.Text) * Val(TextBox1.Text)
            End If
        End If
    End Sub

    Private Sub 水果冰ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 水果冰ToolStripMenuItem.Click
        If 水果冰ToolStripMenuItem.Checked = True Then
            水果冰ToolStripMenuItem.Checked = False
            L1.Items.Clear()
            L2.Items.Clear()
            Lb2.Text = "請選擇冰品"
            TextBox1.Text = "1"
            Lb1.Text = "0"
            TextBox2.Text = ""
        Else
            If 八寶冰ToolStripMenuItem.Checked = False Then
                水果冰ToolStripMenuItem.Checked = True
                Lb2.Text = "水果冰"
                L1.Items.Clear()
                L2.Items.Clear()
                L1.Items.Add("紅豆")
                L1.Items.Add("綠豆")
                L1.Items.Add("薏仁")
                L1.Items.Add("珍珠")
                L1.Items.Add("芋頭")
                Lb1.Text = "35"
                TextBox2.Text = Val(Lb1.Text) * Val(TextBox1.Text)
            End If
        End If
    End Sub

    Private Sub 重選ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 重選ToolStripMenuItem.Click
        L1.Items.Clear()
        L2.Items.Clear()
        L1.Items.Add("紅豆")
        L1.Items.Add("綠豆")
        L1.Items.Add("薏仁")
        L1.Items.Add("珍珠")
        L1.Items.Add("芋頭")
        TextBox1.Text = "1"
        TextBox2.Text = ""
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If L1.SelectedItem <> Nothing Then
            L2.Items.Add(L1.SelectedItem)
            L1.Items.Remove(L1.SelectedItem)
            Lb1.Text = Val(Lb1.Text) + 5
            TextBox2.Text = Val(Lb1.Text) * Val(TextBox1.Text)
        Else
            MsgBox("請選擇加入項目", , "提示")
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If L2.SelectedItem <> Nothing Then
            L1.Items.Add(L2.SelectedItem)
            L2.Items.Remove(L2.SelectedItem)
            Lb1.Text = Val(Lb1.Text) - 5
            TextBox2.Text = Val(Lb1.Text) * Val(TextBox1.Text)
        Else
            MsgBox("請選擇加入項目", , "提示")
        End If
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged
        TextBox2.Text = Val(Lb1.Text) * Val(TextBox1.Text)
    End Sub

    Private Sub 結束ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 結束ToolStripMenuItem.Click
        Close()
    End Sub
End Class
