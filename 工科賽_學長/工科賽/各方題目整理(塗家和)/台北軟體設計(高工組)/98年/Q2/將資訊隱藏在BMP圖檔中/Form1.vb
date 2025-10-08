Public Class Form1
    Dim bmp1, bmp2 As Bitmap
    Private Sub TextBox2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox2.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        OFD.ShowDialog()
        bmp1 = New Bitmap(OFD.FileName)
        TextBox2.Text = OFD.FileName
    End Sub

    Private Sub TextBox2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox2.TextChanged

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim ip = 0 : Dim ed As Boolean = False
        Dim data = TextBox1.Text
        Dim k As String = Len(data)
        Dim pc = StrReverse(cha(10, 2, k, 0))
        Dim rst = ""
        For i = 0 To Len(data) - 1
            rst = rst & cha(10, 2, Asc(data(i)), 8)
        Next
        For i = 0 To bmp1.Width - 1
            For j = 0 To bmp1.Height - 1
                Dim NB, NG, NR As String
                Dim B As String = bmp1.GetPixel(i, j).B : NB = B
                ip += 1
                If ip >= 64 And ip <= 95 Then
                    B = cha(10, 2, B, 8)
                    NB = Val(cha(2, 10, (ip Mod 2) & Mid(B, 2, 7), 0))
                ElseIf ip >= 96 And ip <= 111 Then
                    B = cha(10, 2, B, 8)
                    If ip <= 95 + Len(pc) Then
                        NB = pc(ip - 96) & Mid(B, 2, 7)
                    Else
                        NB = "0" & Mid(B, 2, 7)
                    End If
                    NB = cha(2, 10, NB, 0)
                ElseIf ip >= 112 And ip <= 111 + (k * 8) Then
                    B = cha(10, 2, B, 8)
                    NB = Val(cha(2, 10, rst(ip - 112) & Mid(B, 2, 7), 0))
                ElseIf ip > 111 + (k * 8) Then
                    ed = True
                    Exit For
                End If

                Dim G As String = bmp1.GetPixel(i, j).G : NG = G
                ip += 1
                If ip >= 64 And ip <= 95 Then
                    G = cha(10, 2, G, 8)
                    NG = Val(cha(2, 10, (ip Mod 2) & Mid(G, 2, 7), 0))
                ElseIf ip >= 96 And ip <= 111 Then
                    G = cha(10, 2, G, 8)
                    If ip <= 95 + Len(pc) Then
                        NG = pc(ip - 96) & Mid(G, 2, 7)
                    Else
                        NG = "0" & Mid(G, 2, 7)
                    End If
                    NG = cha(2, 10, NG, 0)
                ElseIf ip >= 112 And ip <= 111 + (k * 8) Then
                    G = cha(10, 2, G, 8)
                    NG = Val(cha(2, 10, rst(ip - 112) & Mid(G, 2, 7), 0))
                End If

                Dim R As String = bmp1.GetPixel(i, j).R : NR = R
                ip += 1
                If ip >= 64 And ip <= 95 Then
                    R = cha(10, 2, R, 8)
                    NR = Val(cha(2, 10, (ip Mod 2) & Mid(R, 2, 7), 0))
                ElseIf ip >= 96 And ip <= 111 Then
                    R = cha(10, 2, R, 8)
                    If ip <= 95 + Len(pc) Then
                        NR = pc(ip - 96) & Mid(R, 2, 7)
                    Else
                        NR = "0" & Mid(R, 2, 7)
                    End If
                    NR = cha(2, 10, NR, 0)
                ElseIf ip >= 112 And ip <= 111 + (k * 8) Then
                    R = cha(10, 2, R, 8)
                    NR = Val(cha(2, 10, rst(ip - 112) & Mid(R, 2, 7), 0))
                End If

                bmp1.SetPixel(i, j, Color.FromArgb(NR, NG, NB))
            Next
            If ed Then
                Exit For
            End If
        Next
        TextBox3.Text = TextBox2.Text
        bmp2 = bmp1
    End Sub
    Function cha(ByVal a As Integer, ByVal b As Integer, ByVal c As String, ByVal d As Integer)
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
        Dim data = ""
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
        If Len(data) < d Then
            data = StrDup(d - Len(data), "0") & data
        End If
        Return data
    End Function

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim ip = 0 : Dim ed As Boolean = False
        Dim o As Boolean = False
        Dim t = "" : Dim data = ""
        Dim rst
        For i = 0 To bmp2.Width - 1
            For j = 0 To bmp2.Height - 1
                Dim B As String = bmp2.GetPixel(i, j).B
                ip += 1
                If ip >= 64 And ip <= 95 Then
                    Dim k = cha(10, 2, B, 8)
                    If Mid(k, 1, 1) <> ip Mod 2 Then
                        o = True : Exit For
                    End If
                ElseIf ip >= 96 And ip <= 111 Then
                    Dim k2 = cha(10, 2, B, 8)
                    t &= Mid(k2, 1, 1)
                    If ip = 111 Then
                        rst = Val(cha(2, 10, StrReverse(t), 0))
                    End If
                ElseIf ip >= 112 And ip <= 111 + (rst * 8) Then
                    Dim k3 = cha(10, 2, B, 8)
                    data &= Mid(k3, 1, 1)
                ElseIf ip > 111 + (rst * 8) Then
                    ed = True
                    Exit For
                End If

                Dim G As String = bmp2.GetPixel(i, j).G
                ip += 1
                If ip >= 64 And ip <= 95 Then
                    Dim k = cha(10, 2, G, 8)
                    If Mid(k, 1, 1) <> ip Mod 2 Then
                        o = True : Exit For
                    End If
                ElseIf ip >= 96 And ip <= 111 Then
                    Dim k2 = cha(10, 2, G, 8)
                    t &= Mid(k2, 1, 1)
                    If ip = 111 Then
                        rst = Val(cha(2, 10, StrReverse(t), 0))
                    End If
                ElseIf ip >= 112 And ip <= 111 + (rst * 8) Then
                    Dim k3 = cha(10, 2, G, 8)
                    data &= Mid(k3, 1, 1)
                End If

                Dim R As String = bmp2.GetPixel(i, j).R
                ip += 1
                If ip >= 64 And ip <= 95 Then
                    Dim k = cha(10, 2, R, 8)
                    If Mid(k, 1, 1) <> ip Mod 2 Then
                        o = True : Exit For
                    End If
                ElseIf ip >= 96 And ip <= 111 Then
                    Dim k2 = cha(10, 2, R, 8)
                    t &= Mid(k2, 1, 1)
                    If ip = 111 Then
                        rst = Val(cha(2, 10, StrReverse(t), 0))
                    End If
                ElseIf ip >= 112 And ip <= 111 + (rst * 8) Then
                    Dim k3 = cha(10, 2, R, 8)
                    data &= Mid(k3, 1, 1)
                End If
            Next
            If o Then
                Exit For
            End If
            If ed Then
                Exit For
            End If
        Next
        Dim Re = ""
        For i = 1 To rst * 8 Step 8
            Re &= Chr(cha(2, 10, Mid(data, i, 8), 0))
        Next
        If o Then
            TextBox4.Text = TextBox3.Text & "之圖檔，未被隱藏資訊"
        Else
            TextBox4.Text = Re
        End If
    End Sub

    Private Sub TextBox3_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox3.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        OFD.ShowDialog()
        bmp2 = New Bitmap(OFD.FileName)
        TextBox3.Text = OFD.FileName
    End Sub

    Private Sub TextBox3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim k = TextBox2.Text
        Dim ot
        For i = 0 To Len(k) - 1
            If k(i) = "\" Then
                ot = i + 2
            End If
        Next
        bmp2.Save("~" & Mid(k, ot, Len(k) - ot) & ".bmp")
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
