Public Class Form1
    Dim er = 0
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If TextBox1.Text = "***" Then
            er = -1
            TextBox2.Text = ""
            TextBox2.ForeColor = Color.Black
        End If
        Dim k = Val(TextBox1.Text)
        If er = 3 Then
            TextBox2.Text = "???"
            TextBox2.ForeColor = Color.Red
        ElseIf k >= 1 And k <= 10 Then
            Label2.Visible = False
            er = 0
            Dim w = k & vbNewLine
            For i = k - 1 To 1 Step -1
                w = w & i & " "
                For j = 1 To k - i
                    w = w & "1 "
                Next
                w = w & vbNewLine
            Next
            TextBox2.Text = w
        Else
            Label2.Visible = True
            Label2.Text = "輸入錯誤"
            er += 1
        End If
    End Sub
End Class
