Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim x1, x2, x3, k, r, ans, x4
        x1 = Val(TextBox1.Text) : x2 = Val(Tb2.Text) : x3 = Val(TextBox3.Text) : x4 = TextBox4.Text
        k = (x2 - x1) * (10 ^ x3)
        For i = 1 To 100
            If (2 ^ i) > k Then
                r = i
                Exit For
            End If
        Next
        ans = x1 + (Ch_ten(x4) * ((x2 - x1) / ((2 ^ r) - 1)))
    End Sub
    Function Ch_two(ByVal a As Integer)
        Dim ans


    End Function
    Function Ch_ten(ByVal a As Object)
        Dim b
        For i = 0 To Len(a) - 1
            b += (Val(a(Len(a) - 1 - i)) * (2 ^ i))
        Next
        Return b
    End Function
End Class
