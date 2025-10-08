Public Class Form1
    Dim Data(8, 3), n
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Data(1, 1) = TextBox3 : Data(1, 2) = TextBox2 : Data(1, 3) = x1
        Data(2, 1) = TextBox4 : Data(2, 2) = TextBox5 : Data(2, 3) = x2
        Data(3, 1) = TextBox6 : Data(3, 2) = TextBox7 : Data(3, 3) = x3
        Data(4, 1) = TextBox8 : Data(4, 2) = TextBox9 : Data(4, 3) = x4
        Data(5, 1) = TextBox10 : Data(5, 2) = TextBox11 : Data(5, 3) = x5
        Data(6, 1) = TextBox12 : Data(6, 2) = TextBox13 : Data(6, 3) = x6
        Data(7, 1) = TextBox14 : Data(7, 2) = TextBox15 : Data(7, 3) = x7
        Data(8, 1) = TextBox16 : Data(8, 2) = TextBox17 : Data(8, 3) = x8
        For i = 1 To 8
            Data(i, 1).Visible = False : Data(i, 2).Visible = False : Data(i, 3).Visible = False
        Next
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged
        n = Val(TextBox1.Text)
        For i = 1 To 8
            If i <= n Then
                Data(i, 1).Visible = True : Data(i, 2).Visible = True : Data(i, 3).Visible = True
            Else
                Data(i, 1).Visible = False : Data(i, 2).Visible = False : Data(i, 3).Visible = False
            End If
        Next
        Label2.Visible = True
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim d(n, 2)
        Dim dt As Point
        Dim lo(n), max
        max = 0
        For i = 1 To n
            d(i, 1) = Val(Data(i, 2).Text) : d(i, 2) = Val(Data(i, 1).Text)
        Next
        dt.X = Val(TextBox19.Text) : dt.Y = Val(TextBox18.Text)
        For i = 1 To n
            lo(i) = Math.Sqrt(((dt.X - d(i, 1)) ^ 2) + ((dt.Y - d(i, 2)) ^ 2))
            If lo(i) > max Then
                max = lo(i)
            End If
        Next
        TextBox20.Text = max
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim d(n, 2)
        Dim dt As Point
        Dim lo(n), min
        min = 100000
        For i = 1 To n
            d(i, 1) = Val(Data(i, 2).Text) : d(i, 2) = Val(Data(i, 1).Text)
        Next
        dt.X = Val(TextBox19.Text) : dt.Y = Val(TextBox18.Text)
        For i = 1 To n
            lo(i) = Math.Sqrt(((dt.X - d(i, 1)) ^ 2) + ((dt.Y - d(i, 2)) ^ 2))
            If lo(i) < min Then
                min = lo(i)
            End If
        Next
        TextBox21.Text = min
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim d(n, 2)
        Dim dt As Point
        Dim lo(n), sum
        sum = 0
        For i = 1 To n
            d(i, 1) = Val(Data(i, 2).Text) : d(i, 2) = Val(Data(i, 1).Text)
        Next
        dt.X = Val(TextBox19.Text) : dt.Y = Val(TextBox18.Text)
        For i = 1 To n
            lo(i) = Math.Sqrt(((dt.X - d(i, 1)) ^ 2) + ((dt.Y - d(i, 2)) ^ 2))
            sum += lo(i)
        Next
        TextBox22.Text = sum / n
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim g
    End Sub
End Class
