Public Class Form1
    Dim btn(5, 5) As Button : Dim p As Color = Color.Black
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        btn(1, 1) = B1 : btn(1, 2) = B2 : btn(1, 3) = B3 : btn(1, 4) = B4 : btn(1, 5) = B5
        btn(2, 1) = B6 : btn(2, 2) = B7 : btn(2, 3) = B8 : btn(2, 4) = B9 : btn(2, 5) = B10
        btn(3, 1) = B11 : btn(3, 2) = B12 : btn(3, 3) = B13 : btn(3, 4) = B14 : btn(3, 5) = B15
        btn(4, 1) = B16 : btn(4, 2) = B17 : btn(4, 3) = B18 : btn(4, 4) = B19 : btn(4, 5) = B20
        btn(5, 1) = B21 : btn(5, 2) = B22 : btn(5, 3) = B23 : btn(5, 4) = B24 : btn(5, 5) = B25
        For i = 1 To 5
            For j = 1 To 5
                btn(i, j).BackColor = Color.White
            Next
        Next
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        p = Color.White
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        p = Color.Black
    End Sub

    Private Sub B1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B1.Click
        B1.BackColor = p
    End Sub

    Private Sub B2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B2.Click
        B2.BackColor = p
    End Sub

    Private Sub B3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B3.Click
        B3.BackColor = p
    End Sub

    Private Sub B4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B4.Click
        B4.BackColor = p
    End Sub

    Private Sub B5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B5.Click
        B5.BackColor = p
    End Sub

    Private Sub B6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B6.Click
        B6.BackColor = p
    End Sub

    Private Sub B7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B7.Click
        B7.BackColor = p
    End Sub

    Private Sub B8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B8.Click
        B8.BackColor = p
    End Sub

    Private Sub B9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B9.Click
        B9.BackColor = p
    End Sub

    Private Sub B10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B10.Click
        B10.BackColor = p
    End Sub

    Private Sub B11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B11.Click
        B11.BackColor = p
    End Sub

    Private Sub B12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B12.Click
        B12.BackColor = p
    End Sub

    Private Sub B13_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B13.Click
        B13.BackColor = p
    End Sub

    Private Sub B14_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B14.Click
        B14.BackColor = p
    End Sub

    Private Sub B15_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B15.Click
        B15.BackColor = p
    End Sub

    Private Sub B16_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B16.Click
        B16.BackColor = p
    End Sub

    Private Sub B17_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B17.Click
        B17.BackColor = p
    End Sub

    Private Sub B18_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B18.Click
        B18.BackColor = p
    End Sub

    Private Sub B19_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B19.Click
        B19.BackColor = p
    End Sub

    Private Sub B20_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B20.Click
        B20.BackColor = p
    End Sub

    Private Sub B21_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B21.Click
        B21.BackColor = p
    End Sub

    Private Sub B22_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B22.Click
        B22.BackColor = p
    End Sub

    Private Sub B23_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B23.Click
        B23.BackColor = p
    End Sub

    Private Sub B24_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B24.Click
        B24.BackColor = p
    End Sub

    Private Sub B25_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B25.Click
        B25.BackColor = p
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim data() As Point
        Dim ip As Integer = 0
        For i = 1 To 5
            For j = 1 To 5
                If btn(i, j).backcolor = Color.Black Then
                    ip += 1
                    ReDim Preserve data(ip)
                    data(ip).X = j - 1 : data(ip).Y = i - 1
                    btn(i, j).backcolor = Color.White
                End If
            Next
        Next
        For i = 1 To ip
            Dim x = data(i).X : Dim y = data(i).Y
            data(i).X = (x + y) Mod 5
            data(i).Y = (x + y * 2) Mod 5
        Next
        For i = 1 To ip
            btn(data(i).Y + 1, data(i).X + 1).BackColor = Color.Black
        Next
    End Sub
End Class
