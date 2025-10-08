Public Class Form1
    Dim k, ip
    Dim obt(7, 0) As TextBox
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Close()
    End Sub
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        ip += 1
        ReDim Preserve obt(7, ip)
        For i = 1 To 7
            obt(i, ip) = New TextBox
            Me.Controls.Add(obt(i, ip))
        Next
        obt(1, ip).Top = 27 + (24 * ip) : obt(1, ip).Left = 316 : obt(1, ip).Width = 55 : obt(1, ip).Height = 22
        obt(2, ip).Top = 27 + (24 * ip) : obt(2, ip).Left = 371 : obt(2, ip).Width = 55 : obt(2, ip).Height = 22
        obt(3, ip).Top = 27 + (24 * ip) : obt(3, ip).Left = 428 : obt(3, ip).Width = 68 : obt(3, ip).Height = 22
        obt(4, ip).Top = 27 + (24 * ip) : obt(4, ip).Left = 499 : obt(4, ip).Width = 42 : obt(4, ip).Height = 22
        obt(5, ip).Top = 27 + (24 * ip) : obt(5, ip).Left = 544 : obt(5, ip).Width = 65 : obt(5, ip).Height = 22
        obt(6, ip).Top = 27 + (24 * ip) : obt(6, ip).Left = 613 : obt(6, ip).Width = 80 : obt(6, ip).Height = 22
        obt(7, ip).Top = 27 + (24 * ip) : obt(7, ip).Left = 695 : obt(7, ip).Width = 68 : obt(7, ip).Height = 22
        obt(1, ip).Text = ip : obt(2, ip).Text = TextBox2.Text
        Dim sum, g, k, s, gm, rmsa, p, hm
        k = 0 : p = 0
        If ip = 1 Then
            g = Val(obt(2, ip).Text)
            obt(3, ip).Text = FormatNumber(g, 2)
            obt(4, ip).Text = "0.000"
            obt(5, ip).Text = FormatNumber(g, 3)
            obt(6, ip).Text = FormatNumber(g, 3)
            obt(7, ip).Text = FormatNumber(g, 3)
        Else
            sum = Val(obt(3, ip - 1).Text) * (ip - 1) + Val(obt(2, ip).Text)
            For i = 1 To ip
                k += (Val(obt(2, i).Text) ^ 2)
                p += (1 / Val(obt(2, i).Text))
            Next
            s = Math.Sqrt(((ip * k) - (sum ^ 2)) / (ip * (ip - 1)))
            gm = Math.Pow((Val(obt(5, ip - 1).Text) ^ (ip - 1)) * Val(obt(2, ip).Text), 1 / ip)
            rmsa = Math.Sqrt(k / ip)
            hm = ip / p
            obt(3, ip).Text = FormatNumber(sum / ip, 2)
            obt(4, ip).Text = FormatNumber(s, 3)
            obt(5, ip).Text = FormatNumber(gm, 3)
            obt(6, ip).Text = FormatNumber(rmsa, 3)
            obt(7, ip).Text = FormatNumber(hm, 3)
        End If
        Label2.Text = "請輸入第" & ip + 1 & "筆資料"
    End Sub
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        If ip > 0 Then
            For i = 1 To ip
                For j = 1 To 5
                    Me.Controls.Remove(obt(j, i))
                Next
            Next
        End If
        k = Val(TextBox1.Text)
        ip = 0
        ReDim obt(7, 0)
    End Sub
End Class
