Public Class Form1
    Dim ee, n, d, A, B(), C
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        RadioButton1.Checked = True
    End Sub

    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked Then
            Label1.Text = " 公開金鑰"
            TextBox1.Text = "8315"
            TextBox2.Text = "68269"
            Button1.Text = "加密"
            Label2.Text = "原文"
            Label3.Text = "密文"
            TextBox3.Text = ""
            TextBox4.Text = ""
        Else
            Label1.Text = " 私密金鑰"
            TextBox1.Text = "9907"
            TextBox2.Text = "68269"
            Button1.Text = "解密"
            Label2.Text = "密文"
            Label3.Text = "原文"
            TextBox3.Text = ""
            TextBox4.Text = ""
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        TextBox4.Text = ""
        If RadioButton1.Checked Then
            Dim data
            ee = Val(TextBox1.Text) : n = Val(TextBox2.Text) : data = TextBox3.Text
            Call cha(ee)
            C = n
            For i = 0 To Len(data) - 1
                Dim k = Asc(data(i))
                If k < 0 Then k += 65536
                A = k
                If Len(Str(bigmod())) < 6 Then '使用Str 前面多一個空白 所以長度多1
                    For j = 1 To (6 - Len(Str(bigmod())))
                        TextBox4.Text &= "0"
                    Next
                End If
                TextBox4.Text &= bigmod()
            Next
        Else
            Dim data
            d = Val(TextBox1.Text) : n = Val(TextBox2.Text) : data = TextBox3.Text
            Call cha(d)
            C = n
            For i = 1 To Len(data) Step 5
                Dim k = Mid(data, i, 5)
                A = k
                TextBox4.Text &= Chr(bigmod())
            Next
        End If
    End Sub
    Private Sub cha(ByVal g As Integer)
        Dim ip = 0
        ReDim Preserve B(ip)
        While g <> 0
            ReDim Preserve B(ip)
            B(ip) = g Mod 2
            g = Fix(g / 2)
            ip += 1
        End While
    End Sub
    Function bigmod()
        Dim S As Long = 1
        For i = UBound(B) To 0 Step -1
            Try
                S = (S * S) Mod C
                If B(i) = 1 Then
                    S = (A * S) Mod C
                End If
            Catch ex As Exception
                MsgBox("i=" & i & "  S=" & S)
            End Try
        Next
        Return S
    End Function
End Class
