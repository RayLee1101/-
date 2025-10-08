Imports System.Numerics

Public Class Form1
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim a, b As BigInteger
        BigInteger.TryParse(TextBox1.Text, a)
        BigInteger.TryParse(TextBox2.Text, b)
        Dim c = a * b + a / b
        TextBox3.Text = c.ToString
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim a, b As BigInteger
        BigInteger.TryParse(TextBox1.Text, a)
        BigInteger.TryParse(TextBox2.Text, b)
        Dim c = BigInteger.Subtract(a, b)
        TextBox3.Text = c.ToString
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim a, b As BigInteger
        BigInteger.TryParse(TextBox1.Text, a)
        BigInteger.TryParse(TextBox2.Text, b)
        Dim c = BigInteger.Multiply(a, b)
        TextBox3.Text = c.ToString
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim a, b As BigInteger
        BigInteger.TryParse(TextBox1.Text, a)
        BigInteger.TryParse(TextBox2.Text, b)
        Dim c = BigInteger.Divide(a, b)
        TextBox3.Text = c.ToString
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Dim a, b As BigInteger
        BigInteger.TryParse(TextBox1.Text, a)
        BigInteger.TryParse(TextBox2.Text, b)
        Dim c = BigInteger.GreatestCommonDivisor(a, b)
        TextBox3.Text = c.ToString
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Dim a, b As BigInteger
        BigInteger.TryParse(TextBox1.Text, a)
        BigInteger.TryParse(TextBox2.Text, b)
        Dim c = BigInteger.Log(a, b)
        TextBox3.Text = c.ToString
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        Dim a, b As BigInteger
        BigInteger.TryParse(TextBox1.Text, a)
        BigInteger.TryParse(TextBox2.Text, b)
        Dim c = BigInteger.Remainder(a, b)
        TextBox3.Text = c.ToString
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        Dim a, b As BigInteger
        BigInteger.TryParse(TextBox1.Text, a)
        BigInteger.TryParse(TextBox2.Text, b)
        Dim c = BigInteger.Pow(a, b)
        TextBox3.Text = c.ToString
    End Sub

    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        Dim a, b As BigInteger
        BigInteger.TryParse(TextBox1.Text, a)
        BigInteger.TryParse(TextBox2.Text, b)
        If BigInteger.Compare(a, b) = 1 Then
            TextBox3.Text = "A > B"
        ElseIf BigInteger.Compare(a, b) = 0 Then
            TextBox3.Text = "A = B"
        ElseIf BigInteger.Compare(a, b) = -1 Then
            TextBox3.Text = "A < B"
        End If
    End Sub

    Private Sub Button10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim a, b As BigInteger
        BigInteger.TryParse(TextBox1.Text, a)
        BigInteger.TryParse(TextBox2.Text, b)
        TextBox3.Text = b.CompareTo(a)
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
