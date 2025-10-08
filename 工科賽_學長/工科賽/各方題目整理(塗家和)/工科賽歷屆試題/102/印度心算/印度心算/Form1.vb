Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        TextBox3.Text = ""
        Label5.Visible = False
        Label6.Visible = False
        Dim a, b, c
        While a > 2 Or a = 0
            a = Fix(Rnd() * 10)
        End While
        b = Fix(Rnd() * 10) : c = Fix(Rnd() * 10)
        TextBox1.Text = a * 10 + b
        TextBox2.Text = a * 10 + c
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim a, b, c
        a = TextBox1.Text
        b = TextBox2.Text
        c = TextBox3.Text
        If Val(a) * Val(b) = Val(c) Then
            Label5.Visible = True
            Label5.Text = "Very Good"
        Else
            Label5.Visible = True
            Label6.Visible = True
            Label6.Text = "is wrong"
            Dim w
            w = w & "(1) " & a & " + " & b Mod 10 & " = " & (a + (b Mod 10)) & vbNewLine
            w = w & "(2) " & (a + (b Mod 10)) & " * " & Fix(a / 10) & "0 = " & (a + (b Mod 10)) * 10 * Fix(a / 10) & vbNewLine
            w = w & "(3) " & a Mod 10 & " * " & b Mod 10 & " = " & (a Mod 10) * (b Mod 10) & vbNewLine
            w = w & "(4) " & (a + (b Mod 10)) * 10 * Fix(a / 10) & " + " & (a Mod 10) + (b Mod 10) & "=" & ((a + (b Mod 10)) * 10 * Fix(a / 10)) + (a Mod 10) * (b Mod 10)
            Label5.Text = w
        End If
    End Sub
End Class
