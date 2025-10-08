Public Class Form1
    Dim code(10, 13), ip(10)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim w = ""
        Dim data = TextBox1.Text
        For i = 1 To 10
            ip(i) = 1
        Next
        For i = 0 To Len(data) - 1
            Dim k = Asc(data(i)) - 96
            If code(k, ip(k)) = Nothing Then
                ip(k) = 1
            End If
            w = w & code(k, ip(k)) & " "
            ip(k) += 1
        Next
        TextBox2.Text = w
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        code(1, 1) = "09" : code(1, 2) = "12" : code(1, 3) = "33" : code(1, 4) = "47" : code(1, 5) = "53" : code(1, 6) = "67" : code(1, 7) = "78" : code(1, 8) = "92"
        code(2, 1) = "48" : code(2, 2) = "81"
        code(3, 1) = "13" : code(3, 2) = "41" : code(3, 3) = "62"
        code(4, 1) = "01" : code(4, 2) = "03" : code(4, 3) = "45" : code(4, 4) = "79"
        code(5, 1) = "14" : code(5, 2) = "16" : code(5, 3) = "24" : code(5, 4) = "44" : code(5, 5) = "46" : code(5, 6) = "55" : code(5, 7) = "57" : code(5, 8) = "64" : code(5, 6) = "74" : code(5, 10) = "82" : code(5, 11) = "87" : code(5, 12) = "98"
        code(6, 1) = "10" : code(6, 2) = "31"
        code(7, 1) = "06" : code(7, 2) = "25"
        code(8, 1) = "23" : code(8, 2) = "39" : code(8, 3) = "50" : code(8, 4) = "56" : code(8, 5) = "65" : code(8, 6) = "68"
        code(9, 1) = "32" : code(9, 2) = "70" : code(9, 3) = "73" : code(9, 4) = "83" : code(9, 5) = "88" : code(9, 6) = "93"
        code(10, 1) = "15"
    End Sub
End Class
