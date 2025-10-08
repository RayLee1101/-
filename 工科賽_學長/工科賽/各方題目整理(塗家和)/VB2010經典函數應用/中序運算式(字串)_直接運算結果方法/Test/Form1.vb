Public Class Form1
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim test = CreateObject("ScriptControl")
        test.Language = "VBScript"
        Dim k = test.Eval(TextBox1.Text)
        TextBox2.Text = k
    End Sub
End Class
