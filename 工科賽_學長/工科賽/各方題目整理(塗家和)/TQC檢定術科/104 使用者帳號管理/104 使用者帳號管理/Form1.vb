Public Class Form1
    Dim data() As Userdata
    Dim ip As Integer = 0
    Dim gs As Integer
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ReDim data(ip)
    End Sub

    Private Sub TabPage3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabPage3.Click

    End Sub
    Private Class Userdata
        Public username As String
        Public password As String
        Public sex As Boolean
        Public Email As String
        Public Level As String
    End Class

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If check1(TextBox1.Text) = False Then
            MsgBox("使用者" & TextBox1.Text & "不存在!" & vbNewLine & "請新增使用者資料", , "登入錯誤!")
            TabControl1.SelectTab(TabPage2)
            TextBox3.Text = TextBox1.Text
            TextBox1.Text = "" : TextBox2.Text = ""
        ElseIf check2(TextBox1.Text, TextBox2.Text) = False Then
            MsgBox("密碼錯誤!", , "登入錯誤!")
        Else
            TabControl1.SelectTab(TabPage3)
            ComboBox2.Text = data(gs).Level
            TextBox7.Text = data(gs).username
            TextBox8.Text = data(gs).password
            TextBox9.Text = data(gs).Email
            If data(gs).sex Then
                RadioButton3.Checked = True
            Else
                RadioButton4.Checked = True
            End If
        End If
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Dim k1 = TextBox3.Text
        Dim o As Boolean = check1(k1)
        If o Then
            MsgBox("使用者" & k1 & "已存在", , "查詢結果")
        Else
            MsgBox("使用者" & k1 & "不存在!" & vbNewLine & "可以繼續輸入資料", , "查詢結果")
        End If
    End Sub
    Function check1(ByVal s As String)
        For i = 1 To ip
            If data(i).username = s Then
                Return True
            End If
        Next
        Return False
    End Function
    Function check2(ByVal s1 As String, ByVal s2 As String)
        For i = 1 To ip
            If data(i).username = s1 And data(i).password = s2 Then
                gs = i
                Return True
            End If
        Next
        Return False
    End Function

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim k1 = TextBox3.Text
        Dim o As Boolean = check1(k1)
        If o Then
            MsgBox("使用者" & k1 & "已存在", , "查詢結果")
        Else
            If TextBox3.Text = "" Or TextBox4.Text = "" Or TextBox5.Text = "" Then
                MsgBox("資料不齊全", , "輸入錯誤")
            ElseIf TextBox4.Text <> TextBox5.Text Then
                MsgBox("密碼不一致", , "輸入錯誤")
            Else
                ip += 1
                ReDim Preserve data(ip)
                data(ip) = New Userdata
                data(ip).username = TextBox3.Text
                data(ip).password = TextBox4.Text
                data(ip).Level = ComboBox1.Text
                If RadioButton1.Checked Then
                    data(ip).sex = 1
                Else
                    data(ip).sex = 0
                End If
                data(ip).Email = TextBox6.Text
                TextBox3.Text = "" : TextBox4.Text = "" : TextBox5.Text = ""
                TextBox6.Text = "" : RadioButton1.Checked = True
                ComboBox1.Text = "系統管理者"
                MsgBox("新增完成，請重新登入!", , "新增完成")
                TabControl1.SelectTab(TabPage1)
            End If
        End If
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        TextBox3.Text = "" : TextBox4.Text = "" : TextBox5.Text = ""
        TextBox6.Text = "" : RadioButton1.Checked = True
        ComboBox1.Text = "系統管理者"
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        TextBox1.Text = "" : TextBox2.Text = ""
    End Sub
End Class
