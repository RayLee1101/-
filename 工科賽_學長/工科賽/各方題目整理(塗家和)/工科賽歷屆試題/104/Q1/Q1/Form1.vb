Public Class Form1
    Dim Data(16), Data2(16)
    Dim k
    Dim group(4, 4)
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Data(1) = TextBox1 : Data(2) = TextBox2 : Data(3) = TextBox3 : Data(4) = TextBox4 : Data(5) = TextBox5 : Data(6) = TextBox6 : Data(7) = TextBox7 : Data(8) = TextBox8 : Data(9) = TextBox9 : Data(10) = TextBox10 : Data(11) = TextBox11 : Data(12) = TextBox12 : Data(13) = TextBox13 : Data(14) = TextBox14 : Data(15) = TextBox15 : Data(16) = TextBox16
        Data(1).Text = "1" : Data(6).Text = "2" : Data(11).Text = "3" : Data(16).Text = "4"
        group(1, 1) = 1 : group(1, 2) = 2 : group(1, 3) = 5 : group(1, 4) = 6
        group(2, 1) = 3 : group(2, 2) = 4 : group(2, 3) = 7 : group(2, 4) = 8
        group(3, 1) = 9 : group(3, 2) = 10 : group(3, 3) = 13 : group(3, 4) = 14
        group(4, 1) = 11 : group(4, 2) = 12 : group(4, 3) = 15 : group(4, 4) = 16
        Label1.Visible = False
    End Sub

    Private Sub TextBox1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox1.Click
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub TextBox2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox2.Click
        k = 2
    End Sub

    Private Sub TextBox2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox2.TextChanged

    End Sub

    Private Sub TextBox3_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox3.Click
        k = 3
    End Sub

    Private Sub TextBox3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub TextBox4_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox4.Click
        k = 4
    End Sub

    Private Sub TextBox4_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox4.TextChanged

    End Sub

    Private Sub TextBox5_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox5.Click
        k = 5
    End Sub

    Private Sub TextBox5_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox5.TextChanged

    End Sub

    Private Sub TextBox7_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox7.Click
        k = 7
    End Sub

    Private Sub TextBox7_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox7.TextChanged

    End Sub

    Private Sub TextBox8_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox8.Click
        k = 8
    End Sub

    Private Sub TextBox8_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox8.TextChanged

    End Sub

    Private Sub TextBox9_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox9.Click
        k = 9
    End Sub

    Private Sub TextBox9_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox9.TextChanged

    End Sub

    Private Sub TextBox10_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox10.Click
        k = 10
    End Sub

    Private Sub TextBox10_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox10.TextChanged

    End Sub

    Private Sub TextBox12_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox12.Click
        k = 12
    End Sub

    Private Sub TextBox12_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox12.TextChanged

    End Sub

    Private Sub TextBox13_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox13.Click
        k = 13
    End Sub

    Private Sub TextBox13_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox13.TextChanged

    End Sub

    Private Sub TextBox14_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox14.Click
        k = 14
    End Sub

    Private Sub TextBox14_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox14.TextChanged

    End Sub

    Private Sub TextBox15_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox15.Click
        k = 15
    End Sub

    Private Sub TextBox15_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox15.TextChanged

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Data(k).Text = "1"
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Data(k).Text = "2"
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Data(k).Text = "3"
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Data(k).Text = "4"
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Call reset()
        For i = 1 To 16
            If i <> 1 And i <> 6 And i <> 11 And i <> 16 Then
                Dim k1, k2, k3
                If i / 4 <= 1 Then
                    k1 = 1
                ElseIf i / 4 <= 2 Then
                    k1 = 2
                ElseIf i / 4 <= 3 Then
                    k1 = 3
                ElseIf i / 4 <= 4 Then
                    k1 = 4
                End If
                k2 = i Mod 4
                For s = 1 To 4
                    For g = 1 To 4
                        If i = group(s, g) Then
                            k3 = s
                        End If
                    Next
                Next
                Dim s1, s2, s3
                s1 = check1(k1)
                s2 = check2(k2)
                s3 = check3(k3)
                Dim num(4)
                num(Val(s1)) = 1 : num(Val(s2)) = 1
                s3 = Val(s3)
                While s3 > 0
                    num(s3 Mod 10) = 1
                    s3 = Fix(s3 / 10)
                End While
                Dim ans
                For s = 1 To 4
                    If num(s) = 0 Then
                        ans = ans & s & ","
                    End If
                Next
                ans = Mid(ans, 1, Len(ans) - 1)
                Data2(i) = ans
                ans = ""
            End If
        Next
        For i = 1 To 16
            If Data2(i) <> "" Then
                Data(i).Text = Data2(i)
            End If
        Next
    End Sub
    Function check1(ByVal a As Integer)
        Dim ans
        For i = 1 + ((a - 1) * 4) To 1 + ((a - 1) * 4) + 3
            ans = ans & Data(i).Text
        Next
        Return ans
    End Function
    Function check2(ByVal a As Integer)
        Dim ans
        If a = 0 Then
            a = 4
        End If
        For i = a To 16 Step 4
            ans = ans & Data(i).Text
        Next
        Return ans
    End Function
    Function check3(ByVal a As Integer)
        Dim ans
        For i = 1 To 4
            ans = ans & Data(group(a, i)).Text
        Next
        Return ans
    End Function

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Dim ans
        For i = 1 To 4
            Dim sum
            For j = 1 + ((i - 1) * 4) To 4 + ((i - 1) * 4)
                sum += Val(Data(j).Text)
            Next
            If sum <> 10 Then
                ans = 1
                Exit For
            Else
                sum = 0
            End If
        Next
        For i = 1 To 4
            Dim sum
            For j = i To 16 Step 4
                sum += Val(Data(j).Text)
            Next
            If sum <> 10 Then
                ans = 1
            Else
                sum = 0
            End If
        Next
        For i = 1 To 4
            Dim sum
            For j = 1 To 4
                sum += Val(Data(group(i, j)).Text)
            Next
            If sum <> 10 Then
                ans = 1
            Else
                sum = 0
            End If
        Next
        If ans = 1 Then
            Label1.Text = "錯誤"
        Else
            Label1.Text = "正確"
        End If
        Label1.Visible = True
    End Sub
    Private Sub reset()
        For i = 1 To 16
            Data(i).Text = ""
        Next
        Data(1).Text = "1" : Data(6).Text = "2" : Data(11).Text = "3" : Data(16).Text = "4"
    End Sub
End Class
