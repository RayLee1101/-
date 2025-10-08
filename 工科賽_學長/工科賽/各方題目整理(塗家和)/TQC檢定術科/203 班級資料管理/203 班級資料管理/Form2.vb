Public Class Form2
    Dim data()
    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        data = Split(T1.Text, " ")
        Try
            T2.Text = data(0)
            T3.Text = data(1)
            T4.Text = data(2)
            T5.Text = data(3)
            T6.Text = data(4)
            L1.Text = data(5)
            L1.Visible = True
        Catch ex As Exception
            T2.Text = ""
            T3.Text = ""
            T4.Text = ""
            T5.Text = ""
            T6.Text = ""
            L1.Text = ""
            L1.Visible = False
        End Try
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Close()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If T2.Text = "" Or T3.Text = "" Then
            MsgBox("缺少年班級資料，無法存檔!", , "操作錯誤")
        ElseIf IsNumeric(T2.Text) = False Or IsNumeric(T3.Text) = False Then
            MsgBox("年班級資料輸入錯誤", , "操作錯誤")
        Else
            Dim w = ""
            w = w & "Grade	" & T2.Text & vbNewLine
            w = w & "Class	" & T3.Text & vbNewLine
            w = w & "Teacher	" & T4.Text & vbNewLine
            w = w & "StudentNo	" & T5.Text & vbNewLine
            w = w & "Location	" & T6.Text
            FileOpen(1, data(6) & T2.Text & "年" & T3.Text & "班.dat", OpenMode.Output)
            Print(1, w)
            FileClose(1)
            Call Form1.Refre()
            MsgBox("已存於" & data(6) & T2.Text & "年" & T3.Text & "班.dat", , "存檔完成")
            Close()
        End If
    End Sub
End Class