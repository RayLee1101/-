Public Class Form1
    Dim nu(37) As NumericUpDown
    Dim price(37)
    Dim total = 0
    Private Sub NumericUpDown1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NumericUpDown1.ValueChanged

    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        nu(1) = NumericUpDown1 : nu(2) = NumericUpDown2 : nu(3) = NumericUpDown3 : nu(4) = NumericUpDown4 : nu(5) = NumericUpDown5
        nu(6) = NumericUpDown6 : nu(7) = NumericUpDown7 : nu(8) = NumericUpDown8 : nu(9) = NumericUpDown9 : nu(10) = NumericUpDown10
        nu(11) = NumericUpDown11 : nu(12) = NumericUpDown12 : nu(13) = NumericUpDown13 : nu(14) = NumericUpDown14 : nu(15) = NumericUpDown15
        nu(16) = NumericUpDown16 : nu(17) = NumericUpDown17 : nu(18) = NumericUpDown18 : nu(19) = NumericUpDown19 : nu(20) = NumericUpDown20
        nu(21) = NumericUpDown21 : nu(22) = NumericUpDown22 : nu(23) = NumericUpDown23 : nu(24) = NumericUpDown24 : nu(25) = NumericUpDown25
        nu(26) = NumericUpDown26 : nu(27) = NumericUpDown27 : nu(28) = NumericUpDown28 : nu(29) = NumericUpDown29 : nu(30) = NumericUpDown30
        nu(31) = NumericUpDown31 : nu(32) = NumericUpDown32 : nu(33) = NumericUpDown33 : nu(34) = NumericUpDown34 : nu(35) = NumericUpDown35
        nu(36) = NumericUpDown36 : nu(37) = NumericUpDown37
        price(1) = 250 : price(2) = 380 : price(3) = 430 : price(4) = 450 : price(5) = 300 : price(6) = 570
        price(7) = 60 : price(8) = 60 : price(9) = 60 : price(10) = 60 : price(11) = 60 : price(12) = 60
        price(13) = 80 : price(14) = 80 : price(15) = 80 : price(16) = 80 : price(17) = 80
        price(18) = 100 : price(19) = 100 : price(20) = 100 : price(21) = 100 : price(22) = 100
        price(23) = 50 : price(24) = 50 : price(25) = 40 : price(26) = 50 : price(27) = 30
        price(28) = 100 : price(29) = 70 : price(30) = 90 : price(31) = 70 : price(32) = 70
        price(33) = 70 : price(34) = 90 : price(35) = 1000 : price(36) = 70 : price(37) = 50
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        For i = 1 To 37
            nu(i).Value = 0
        Next
        total = 0
        Label46.Text = "等待客人點餐中"
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        total = 0
        For i = 1 To 37
            total += Val(nu(i).Value) * price(i)
        Next
        Label46.Text = total
    End Sub
End Class
