Imports System.Numerics
Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim data = Replace(TextBox1.Text, ",", "")
        Dim k = CreateObject("ScriptControl")
        k.Language = "VBScript"
        Dim a = k.Eval(data)
        TextBox2.Text = Format(a, "#,#0.#####################################################################")
    End Sub
End Class
