Public Class Form1
    Dim Data(6, 6), K(3, 3), O(6, 6)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim ans(6, 6)
        Call Updata()
        For i = 0 To 6
            For j = 0 To 6
                Dim r
                For g = -1 To 1
                    For s = -1 To 1
                        Try
                            r += (Val(Data(i + g, j + s)) * K(g + 2, s + 2))
                        Catch ex As Exception

                        End Try
                    Next
                Next
                ans(i, j) = r
                r = 0
            Next
        Next
        Dim k1, k2, k3
        For i = 0 To 6
            For j = 0 To 6
                k1 += Math.Abs(Val(Data(i, j)) - Val(ans(i, j)))
                k2 += (Val(Data(i, j)) - Val(ans(i, j))) ^ 2
                O(i, j).Text = ans(i, j)
            Next
        Next
        k1 /= 49 : k2 /= 49 : k3 = 10 * Math.Log10(255 * 255 / k2)
        TextBox59.Text = k2 : TextBox60.Text = k1 : TextBox61.Text = k3
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        
    End Sub
    Private Sub Updata()
        Data(0, 0) = TextBox7.Text : Data(0, 1) = TextBox6.Text : Data(0, 2) = TextBox5.Text : Data(0, 3) = TextBox4.Text : Data(0, 4) = TextBox3.Text : Data(0, 5) = TextBox2.Text : Data(0, 6) = TextBox1.Text
        Data(1, 0) = TextBox14.Text : Data(1, 1) = TextBox13.Text : Data(1, 2) = TextBox12.Text : Data(1, 3) = TextBox11.Text : Data(1, 4) = TextBox10.Text : Data(1, 5) = TextBox9.Text : Data(1, 6) = TextBox8.Text
        Data(2, 0) = TextBox21.Text : Data(2, 1) = TextBox20.Text : Data(2, 2) = TextBox19.Text : Data(2, 3) = TextBox18.Text : Data(2, 4) = TextBox17.Text : Data(2, 5) = TextBox16.Text : Data(2, 6) = TextBox15.Text
        Data(3, 0) = TextBox28.Text : Data(3, 1) = TextBox27.Text : Data(3, 2) = TextBox26.Text : Data(3, 3) = TextBox25.Text : Data(3, 4) = TextBox24.Text : Data(3, 5) = TextBox23.Text : Data(3, 6) = TextBox22.Text
        Data(4, 0) = TextBox35.Text : Data(4, 1) = TextBox34.Text : Data(4, 2) = TextBox33.Text : Data(4, 3) = TextBox32.Text : Data(4, 4) = TextBox31.Text : Data(4, 5) = TextBox30.Text : Data(4, 6) = TextBox29.Text
        Data(5, 0) = TextBox42.Text : Data(5, 1) = TextBox41.Text : Data(5, 2) = TextBox40.Text : Data(5, 3) = TextBox39.Text : Data(5, 4) = TextBox38.Text : Data(5, 5) = TextBox37.Text : Data(5, 6) = TextBox36.Text
        Data(6, 0) = TextBox49.Text : Data(6, 1) = TextBox48.Text : Data(6, 2) = TextBox47.Text : Data(6, 3) = TextBox46.Text : Data(6, 4) = TextBox45.Text : Data(6, 5) = TextBox44.Text : Data(6, 6) = TextBox43.Text
        K(1, 1) = TextBox50.Text : K(1, 2) = TextBox51.Text : K(1, 3) = TextBox52.Text
        K(2, 1) = TextBox53.Text : K(2, 2) = TextBox54.Text : K(2, 3) = TextBox55.Text
        K(3, 1) = TextBox56.Text : K(3, 2) = TextBox57.Text : K(3, 3) = TextBox58.Text
        O(0, 0) = TextBox110 : O(0, 1) = TextBox109 : O(0, 2) = TextBox108 : O(0, 3) = TextBox107 : O(0, 4) = TextBox106 : O(0, 5) = TextBox105 : O(0, 6) = TextBox104
        O(1, 0) = TextBox103 : O(1, 1) = TextBox102 : O(1, 2) = TextBox101 : O(1, 3) = TextBox100 : O(1, 4) = TextBox99 : O(1, 5) = TextBox98 : O(1, 6) = TextBox97
        O(2, 0) = TextBox96 : O(2, 1) = TextBox95 : O(2, 2) = TextBox94 : O(2, 3) = TextBox93 : O(2, 4) = TextBox92 : O(2, 5) = TextBox91 : O(2, 6) = TextBox90
        O(3, 0) = TextBox89 : O(3, 1) = TextBox88 : O(3, 2) = TextBox87 : O(3, 3) = TextBox86 : O(3, 4) = TextBox85 : O(3, 5) = TextBox84 : O(3, 6) = TextBox83
        O(4, 0) = TextBox82 : O(4, 1) = TextBox81 : O(4, 2) = TextBox80 : O(4, 3) = TextBox79 : O(4, 4) = TextBox78 : O(4, 5) = TextBox77 : O(4, 6) = TextBox76
        O(5, 0) = TextBox75 : O(5, 1) = TextBox74 : O(5, 2) = TextBox73 : O(5, 3) = TextBox72 : O(5, 4) = TextBox71 : O(5, 5) = TextBox70 : O(5, 6) = TextBox69
        O(6, 0) = TextBox68 : O(6, 1) = TextBox67 : O(6, 2) = TextBox66 : O(6, 3) = TextBox65 : O(6, 4) = TextBox64 : O(6, 5) = TextBox63 : O(6, 6) = TextBox62
    End Sub
End Class
