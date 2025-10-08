Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim k = TextBox1.Text
        Dim data() = Split(k, " ")
        If UBound(data) <> 5 Then
            MsgBox("輸入資料不正確")
        Else
            Dim o As Boolean = False
            For i = 0 To Len(k) - 1
                If (k(i) < "1" And k(i) > "9") And (k(i) <> " ") Then
                    o = True
                End If
            Next
            If o Then
                MsgBox("輸入資料不正確")
            Else
                Dim min = 101 : Dim max = 0 : Dim sum As Double = 0
                For i = 0 To UBound(data)
                    If Val(data(i)) > max Then
                        max = Val(data(i))
                    End If
                    If Val(data(i)) < min Then
                        min = Val(data(i))
                    End If
                    sum += Val(data(i))
                Next
                sum /= (UBound(data) + 1)
                Dim rk As Double = 0
                For i = 0 To UBound(data)
                    rk += (Val(data(i)) - sum) ^ 2
                Next
                rk /= (UBound(data) + 1)
                rk = Math.Sqrt(rk)
                L1.Text = "平均值：" & sum : L1.Visible = True
                L2.Text = "最大值：" & max : L2.Visible = True
                L3.Text = "最小值：" & min : L3.Visible = True
                L4.Text = "標準差：" & rk : L4.Visible = True
            End If
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        TextBox1.Text = "10 30 50 60 80 100"
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        TextBox1.Text = ""
        L1.Visible = False
        L2.Visible = False
        L3.Visible = False
        L4.Visible = False
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Close()
    End Sub
End Class
