Public Class Form1
    Dim rs1, rs2, opa
    Private Sub Button13_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button13.Click
        TextBox1.Text = ""
        rs1 = 0 : rs2 = 0 : opa = ""
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If rs2 = 1 Then
            TextBox1.Text = ""
            rs2 = 0
        End If
        TextBox1.Text = TextBox1.Text & "1"
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If rs2 = 1 Then
            TextBox1.Text = ""
            rs2 = 0
        End If
        TextBox1.Text = TextBox1.Text & "2"
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If rs2 = 1 Then
            TextBox1.Text = ""
            rs2 = 0
        End If
        TextBox1.Text = TextBox1.Text & "3"
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        If rs2 = 1 Then
            TextBox1.Text = ""
            rs2 = 0
        End If
        TextBox1.Text = TextBox1.Text & "4"
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        If rs2 = 1 Then
            TextBox1.Text = ""
            rs2 = 0
        End If
        TextBox1.Text = TextBox1.Text & "5"
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        If rs2 = 1 Then
            TextBox1.Text = ""
            rs2 = 0
        End If
        TextBox1.Text = TextBox1.Text & "6"
    End Sub

    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        If rs2 = 1 Then
            TextBox1.Text = ""
            rs2 = 0
        End If
        TextBox1.Text = TextBox1.Text & "7"
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        If rs2 = 1 Then
            TextBox1.Text = ""
            rs2 = 0
        End If
        TextBox1.Text = TextBox1.Text & "8"
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        If rs2 = 1 Then
            TextBox1.Text = ""
            rs2 = 0
        End If
        TextBox1.Text = TextBox1.Text & "9"
    End Sub

    Private Sub Button11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button11.Click
        If rs2 = 1 Then
            TextBox1.Text = ""
            rs2 = 0
        End If
        TextBox1.Text = TextBox1.Text & "0"
    End Sub

    Private Sub Button10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button10.Click
        If rs2 = 1 Then
            TextBox1.Text = ""
            rs2 = 0
        End If
        TextBox1.Text = TextBox1.Text & "."
    End Sub

    Private Sub Button16_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button16.Click
        If rs2 = 1 Then
            opa = "+"
        Else
            If opa <> "" Then
                If opa = "+" Then
                    rs1 = rs1 + Val(TextBox1.Text)
                ElseIf opa = "-" Then
                    rs1 = rs1 - Val(TextBox1.Text)
                ElseIf opa = "*" Then
                    rs1 = rs1 * Val(TextBox1.Text)
                ElseIf opa = "/" Then
                    rs1 = rs1 / Val(TextBox1.Text)
                End If
                TextBox1.Text = rs1
                rs2 = 1 : opa = "+"
            Else
                opa = "+" : rs1 = Val(TextBox1.Text) : rs2 = 1
            End If
        End If
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        rs1 = 0 : rs2 = 0 : opa = ""
    End Sub

    Private Sub Button20_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button20.Click
        If opa = "+" Then
            rs1 = rs1 + Val(TextBox1.Text)
        ElseIf opa = "-" Then
            rs1 = rs1 - Val(TextBox1.Text)
        ElseIf opa = "*" Then
            rs1 = rs1 * Val(TextBox1.Text)
        ElseIf opa = "/" Then
            rs1 = rs1 / Val(TextBox1.Text)
        Else
            rs1 = Val(TextBox1.Text)
        End If
        TextBox1.Text = rs1
        rs2 = 0 : opa = ""
    End Sub

    Private Sub Button15_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button15.Click
        If rs2 = 1 Then
            opa = "*"
        Else
            If opa <> "" Then
                If opa = "+" Then
                    rs1 = rs1 + Val(TextBox1.Text)
                ElseIf opa = "-" Then
                    rs1 = rs1 - Val(TextBox1.Text)
                ElseIf opa = "*" Then
                    rs1 = rs1 * Val(TextBox1.Text)
                ElseIf opa = "/" Then
                    rs1 = rs1 / Val(TextBox1.Text)
                End If
                TextBox1.Text = rs1
                rs2 = 1 : opa = "*"
            Else
                opa = "*" : rs1 = Val(TextBox1.Text) : rs2 = 1
            End If
        End If
    End Sub

    Private Sub Button18_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button18.Click
        If rs2 = 1 Then
            opa = "-"
        Else
            If opa <> "" Then
                If opa = "+" Then
                    rs1 = rs1 + Val(TextBox1.Text)
                ElseIf opa = "-" Then
                    rs1 = rs1 - Val(TextBox1.Text)
                ElseIf opa = "*" Then
                    rs1 = rs1 * Val(TextBox1.Text)
                ElseIf opa = "/" Then
                    rs1 = rs1 / Val(TextBox1.Text)
                End If
                TextBox1.Text = rs1
                rs2 = 1 : opa = "-"
            Else
                opa = "-" : rs1 = Val(TextBox1.Text) : rs2 = 1
            End If
        End If
    End Sub

    Private Sub Button17_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button17.Click
        If rs2 = 1 Then
            opa = "/"
        Else
            If opa <> "" Then
                If opa = "+" Then
                    rs1 = rs1 + Val(TextBox1.Text)
                ElseIf opa = "-" Then
                    rs1 = rs1 - Val(TextBox1.Text)
                ElseIf opa = "*" Then
                    rs1 = rs1 * Val(TextBox1.Text)
                ElseIf opa = "/" Then
                    rs1 = rs1 / Val(TextBox1.Text)
                End If
                TextBox1.Text = rs1
                rs2 = 1 : opa = "/"
            Else
                opa = "/" : rs1 = Val(TextBox1.Text) : rs2 = 1
            End If
        End If
    End Sub

    Private Sub Button14_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button14.Click
        If opa = "+" Then
            rs1 = rs1 + Val(TextBox1.Text)
        ElseIf opa = "-" Then
            rs1 = rs1 - Val(TextBox1.Text)
        ElseIf opa = "*" Then
            rs1 = rs1 * Val(TextBox1.Text)
        ElseIf opa = "/" Then
            rs1 = rs1 / Val(TextBox1.Text)
        Else
            rs1 = Val(TextBox1.Text)
        End If
        TextBox1.Text = Math.Log10(rs1)
        rs2 = 0 : opa = ""
    End Sub

    Private Sub Button12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button12.Click
        Dim k = Val(TextBox1.Text)
        k *= -1
        If k <> 0 Then
            TextBox1.Text = k
        End If
    End Sub
End Class
