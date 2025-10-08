Public Class Form1
    Dim obj1(7, 7), obj2(2, 2), x, y
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        For i = 0 To 7
            For j = 7 To 0 Step -1
                obj1(i, 7 - j) = GroupBox1.Controls.Item("TextBox" & (i * 8) + j + 1)
            Next
        Next
        Dim k = 73
        For i = 0 To 2
            For j = 0 To 2
                obj2(i, j) = GroupBox2.Controls.Item("TextBox" & k)
                k -= 1
            Next
        Next
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        x = Val(TextBox75.Text) : y = Val(TextBox77.Text)
        Dim ans = 0
        Dim d = obj1(x + 1, y + 1).Text
        For i = 0 To 2
            For j = 0 To 2
                If Val(obj1(x + i, y + j).Text) - d > 0 Then
                    ans += Val(obj2(i, j).Text)
                End If
            Next
        Next
        TextBox74.Text = ans
    End Sub
End Class
