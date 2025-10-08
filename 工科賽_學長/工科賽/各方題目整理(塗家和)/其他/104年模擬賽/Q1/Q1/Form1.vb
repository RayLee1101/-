Public Class Form1
    Dim b(15) As Button
    Dim mode As Integer
    Dim olddata As Long
    Dim oldopa, rst
    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R1.CheckedChanged
        If R1.Checked = True Then
            For i = 0 To 15
                b(i).Enabled = True
            Next
            If Len(cha(mode, 16, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 16, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 16
        ElseIf R2.Checked = True Then
            For i = 0 To 9
                b(i).Enabled = True
            Next
            For i = 10 To 15
                b(i).Enabled = False
            Next
            If Len(cha(mode, 10, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 10, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 10
        ElseIf R3.Checked = True Then
            For i = 0 To 7
                b(i).Enabled = True
            Next
            For i = 8 To 15
                b(i).Enabled = False
            Next
            If Len(cha(mode, 8, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 8, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 8
        ElseIf R4.Checked = True Then
            b(0).Enabled = True : b(1).Enabled = True
            For i = 2 To 15
                b(i).Enabled = False
            Next
            If Len(cha(mode, 2, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 2, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 2
        End If
    End Sub
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        b(1) = B1 : b(2) = B2 : b(3) = B3 : b(4) = B4 : b(5) = B5 : b(6) = B6 : b(7) = B7 : b(15) = B15
        b(8) = B8 : b(9) = B9 : b(10) = B10 : b(11) = B11 : b(12) = B12 : b(13) = B13 : b(14) = B14 : b(0) = B0
        olddata = 0 : oldopa = Nothing : rst = 0
        R2.Checked = True
    End Sub
    Private Sub R2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R2.CheckedChanged
        If R1.Checked = True Then
            For i = 0 To 15
                b(i).Enabled = True
            Next
            If Len(cha(mode, 16, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 16, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 16
        ElseIf R2.Checked = True Then
            For i = 0 To 9
                b(i).Enabled = True
            Next
            For i = 10 To 15
                b(i).Enabled = False
            Next
            If Len(cha(mode, 10, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 10, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 10
        ElseIf R3.Checked = True Then
            For i = 0 To 7
                b(i).Enabled = True
            Next
            For i = 8 To 15
                b(i).Enabled = False
            Next
            If Len(cha(mode, 8, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 8, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 8
        ElseIf R4.Checked = True Then
            b(0).Enabled = True : b(1).Enabled = True
            For i = 2 To 15
                b(i).Enabled = False
            Next
            If Len(cha(mode, 2, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 2, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 2
        End If
    End Sub
    Private Sub R3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R3.CheckedChanged
        If R1.Checked = True Then
            For i = 0 To 15
                b(i).Enabled = True
            Next
            If Len(cha(mode, 16, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 16, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 16
        ElseIf R2.Checked = True Then
            For i = 0 To 9
                b(i).Enabled = True
            Next
            For i = 10 To 15
                b(i).Enabled = False
            Next
            If Len(cha(mode, 10, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 10, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 10
        ElseIf R3.Checked = True Then
            For i = 0 To 7
                b(i).Enabled = True
            Next
            For i = 8 To 15
                b(i).Enabled = False
            Next
            If Len(cha(mode, 8, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 8, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 8
        ElseIf R4.Checked = True Then
            b(0).Enabled = True : b(1).Enabled = True
            For i = 2 To 15
                b(i).Enabled = False
            Next
            If Len(cha(mode, 2, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 2, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 2
        End If
    End Sub
    Private Sub R4_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R4.CheckedChanged
        If R1.Checked = True Then
            For i = 0 To 15
                b(i).Enabled = True
            Next
            If Len(cha(mode, 16, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 16, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 16
        ElseIf R2.Checked = True Then
            For i = 0 To 9
                b(i).Enabled = True
            Next
            For i = 10 To 15
                b(i).Enabled = False
            Next
            If Len(cha(mode, 10, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 10, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 10
        ElseIf R3.Checked = True Then
            For i = 0 To 7
                b(i).Enabled = True
            Next
            For i = 8 To 15
                b(i).Enabled = False
            Next
            If Len(cha(mode, 8, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 8, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 8
        ElseIf R4.Checked = True Then
            b(0).Enabled = True : b(1).Enabled = True
            For i = 2 To 15
                b(i).Enabled = False
            Next
            If Len(cha(mode, 2, TextBox1.Text)) < 16 And TextBox1.Text <> "溢位" Then
                TextBox1.Text = cha(mode, 2, TextBox1.Text)
            Else
                TextBox1.Text = "溢位"
            End If
            mode = 2
        End If
    End Sub
    Function cha(ByVal a As Integer, ByVal b As Integer, ByVal c As String)
        Dim ans As Long = 0
        For i = 1 To Len(c)
            Dim k = Mid(c, Len(c) - i + 1, 1)
            Select Case k
                Case "A"
                    ans += (10 * (a ^ (i - 1)))
                Case "B"
                    ans += (11 * (a ^ (i - 1)))
                Case "C"
                    ans += (12 * (a ^ (i - 1)))
                Case "D"
                    ans += (13 * (a ^ (i - 1)))
                Case "E"
                    ans += (14 * (a ^ (i - 1)))
                Case "F"
                    ans += (15 * (a ^ (i - 1)))
                Case Else
                    ans += (Val(k) * (a ^ (i - 1)))
            End Select
        Next
        Dim data
        While ans > 0
            Dim k = ans Mod b
            Select Case k
                Case 10
                    data = "A" & data
                Case 11
                    data = "B" & data
                Case 12
                    data = "C" & data
                Case 13
                    data = "D" & data
                Case 14
                    data = "E" & data
                Case 15
                    data = "F" & data
                Case Else
                    data = k & data
            End Select
            ans = Fix(ans / b)
        End While
        Return data
    End Function
    Private Sub B0_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B0.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If Val(TextBox1.Text) = 0 Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "0"
    End Sub

    Private Sub B2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B2.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If Val(TextBox1.Text) = 0 Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "2"
    End Sub

    Private Sub B3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B3.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If Val(TextBox1.Text) = 0 Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "3"
    End Sub

    Private Sub B1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B1.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If Val(TextBox1.Text) = 0 Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "1"
    End Sub

    Private Sub B4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B4.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If Val(TextBox1.Text) = 0 Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "4"
    End Sub

    Private Sub B5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B5.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If Val(TextBox1.Text) = 0 Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "5"
    End Sub

    Private Sub B6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B6.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If Val(TextBox1.Text) = 0 Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "6"
    End Sub

    Private Sub B7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B7.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If Val(TextBox1.Text) = 0 Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "7"
    End Sub

    Private Sub B8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B8.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If Val(TextBox1.Text) = 0 Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "8"
    End Sub

    Private Sub B9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B9.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If Val(TextBox1.Text) = 0 Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "9"
    End Sub

    Private Sub B10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B10.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If TextBox1.Text = "0" Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "A"
    End Sub

    Private Sub B11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B11.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If TextBox1.Text = "0" Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "B"
    End Sub

    Private Sub B12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B12.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If TextBox1.Text = "0" Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "C"
    End Sub

    Private Sub B13_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B13.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If TextBox1.Text = "0" Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "D"
    End Sub

    Private Sub B14_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B14.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If TextBox1.Text = "0" Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "E"
    End Sub

    Private Sub B15_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B15.Click
        If rst = 1 Then
            rst = 0
            TextBox1.Text = ""
        End If
        If TextBox1.Text = "0" Then
            TextBox1.Text = ""
        End If
        TextBox1.Text &= "F"
    End Sub

    Private Sub Button20_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button20.Click
        Dim newdata = Val(cha(mode, 10, TextBox1.Text))
        Select Case oldopa
            Case "+"
                olddata += newdata
                oldopa = "+"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case "-"
                olddata -= newdata
                oldopa = "+"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case "*"
                olddata *= newdata
                oldopa = "+"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case "/"
                olddata /= newdata
                oldopa = "+"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case Nothing
                TextBox1.Text = ""
                olddata = newdata
                oldopa = "+"
        End Select
    End Sub

    Private Sub Button22_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button22.Click
        Dim newdata = Val(cha(mode, 10, TextBox1.Text))
        Select Case oldopa
            Case "+"
                olddata += newdata
            Case "-"
                olddata -= newdata
            Case "*"
                olddata *= newdata
            Case "/"
                olddata /= newdata
            Case Nothing
                olddata = newdata
        End Select
        If Len(cha(10, mode, olddata)) < 16 Then
            TextBox1.Text = cha(10, mode, olddata)
        Else
            TextBox1.Text = "溢位"
        End If
        olddata = 0
        oldopa = Nothing
        rst = 0
    End Sub

    Private Sub Button15_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button15.Click
        Dim newdata = Val(cha(mode, 10, TextBox1.Text))
        Select Case oldopa
            Case "+"
                olddata += newdata
                oldopa = "-"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case "-"
                olddata -= newdata
                oldopa = "-"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case "*"
                olddata *= newdata
                oldopa = "-"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case "/"
                olddata /= newdata
                oldopa = "-"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case Nothing
                TextBox1.Text = ""
                olddata = newdata
                oldopa = "-"
        End Select
    End Sub

    Private Sub Button10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button10.Click
        Dim newdata = Val(cha(mode, 10, TextBox1.Text))
        Select Case oldopa
            Case "+"
                olddata += newdata
                oldopa = "*"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case "-"
                olddata -= newdata
                oldopa = "*"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case "*"
                olddata *= newdata
                oldopa = "*"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case "/"
                olddata /= newdata
                oldopa = "*"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case Nothing
                TextBox1.Text = ""
                olddata = newdata
                oldopa = "*"
        End Select
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim newdata = Val(cha(mode, 10, TextBox1.Text))
        Select Case oldopa
            Case "+"
                olddata += newdata
                oldopa = "/"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case "-"
                olddata -= newdata
                oldopa = "/"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case "*"
                olddata *= newdata
                oldopa = "/"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case "/"
                olddata /= newdata
                oldopa = "/"
                If Len(cha(10, mode, olddata)) < 16 Then
                    TextBox1.Text = cha(10, mode, olddata)
                Else
                    TextBox1.Text = "溢位"
                End If
                rst = 1
            Case Nothing
                TextBox1.Text = ""
                olddata = newdata
                oldopa = "/"
        End Select
    End Sub

    Private Sub Button21_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button21.Click
        TextBox1.Text = "0"
        olddata = 0 : oldopa = Nothing
    End Sub
End Class
