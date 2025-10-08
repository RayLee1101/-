Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        T1.Text &= "1"
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        T1.Text &= "2"
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        T1.Text &= "3"
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        T1.Text &= "4"
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        T1.Text &= "5"
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        T1.Text &= "6"
    End Sub

    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        T1.Text &= "7"
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        T1.Text &= "8"
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        T1.Text &= "9"
    End Sub

    Private Sub Button11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button11.Click
        T1.Text &= "."
    End Sub

    Private Sub Button10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button10.Click
        T1.Text &= "0"
    End Sub

    Private Sub Button17_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button17.Click
        T1.Text &= "+"
    End Sub

    Private Sub Button16_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button16.Click
        T1.Text &= "*"
    End Sub

    Private Sub Button15_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button15.Click
        T1.Text &= "-"
    End Sub

    Private Sub Button14_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button14.Click
        T1.Text &= "/"
    End Sub

    Private Sub Button13_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button13.Click
        T1.Text &= "("
    End Sub

    Private Sub Button12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button12.Click
        T1.Text &= ")"
    End Sub

    Private Sub Button18_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button18.Click
        Dim data = T1.Text
        Dim k = 0, o = 0
        For i = 0 To Len(data) - 1
            If data(i) = "(" Then
                k += 1
            ElseIf data(i) = ")" Then
                k -= 1
            End If
            If k < 0 Then
                o = 1
                Exit For
            End If
            If Asc(data(i)) < 48 Or Asc(data(i)) > 57 Then
                If Not (data(i) = "+" Or data(i) = "-" Or data(i) = "/" Or data(i) = "*" Or data(i) = "(" Or data(i) = ")" Or data(i) = ".") Then
                    o = 1
                    Exit For
                End If
            End If
        Next
        If o = 1 Then
            T1.Text = "運算式有誤!"
        Else
            Dim num(), ip, s
            ip = 0 : s = -1
            For i = 0 To Len(data) - 1
                If data(i) = "+" Or data(i) = "-" Or data(i) = "/" Or data(i) = "*" Or data(i) = "(" Or data(i) = ")" Then
                    If i <> 0 Then
                        ip += 1
                        ReDim Preserve num(ip)
                        num(ip) = Val(Mid(data, s + 2, i - s - 1))
                        If i - s - 1 = 0 Then
                            ip -= 1
                        End If
                        s = i
                        ip += 1
                        ReDim Preserve num(ip)
                        num(ip) = data(i)
                    Else
                        s = i
                        ip += 1
                        ReDim Preserve num(ip)
                        num(ip) = data(i)
                    End If
                End If
            Next
            If Len(data) - s - 1 > 0 Then
                ip += 1
                ReDim Preserve num(ip)
                num(ip) = Val(Mid(data, s + 2, Len(data) - s - 1))
            End If
            Dim OP(0), sta(0), ip1, ip2
            ip1 = 0 : ip2 = 0
            For i = 1 To UBound(num)
                If IsNumeric(num(i)) Then
                    ip2 += 1
                    ReDim Preserve sta(ip2)
                    sta(ip2) = num(i)
                Else
                    Dim ks, ks2 : ks = 0 : ks2 = 0
                    If OP(ip1) = "+" Or OP(ip1) = "-" Then
                        ks = 1
                    ElseIf OP(ip1) = "*" Or OP(ip1) = "/" Then
                        ks = 2
                    ElseIf OP(ip1) = "" Or OP(ip1) = "(" Then
                        ks = -1
                    End If
                    If num(i) = "+" Or num(i) = "-" Then
                        ks2 = 1
                    ElseIf num(i) = "*" Or num(i) = "/" Then
                        ks2 = 2
                    ElseIf num(i) = "(" Or num(i) = ")" Then
                        ks2 = 3
                    End If
                    If ks >= ks2 Then
                        ip2 += 1
                        ReDim Preserve sta(ip2)
                        sta(ip2) = OP(ip1)
                        OP(ip1) = num(i)
                    ElseIf ks < ks2 And num(i) <> ")" Then
                        ip1 += 1
                        ReDim Preserve OP(ip1)
                        OP(ip1) = num(i)
                    ElseIf num(i) = ")" Then
                        For j = ip1 To 0 Step -1
                            If OP(j) <> "(" Then
                                ip2 += 1
                                ReDim Preserve sta(ip2)
                                sta(ip2) = OP(j)
                            Else
                                ip1 = j - 1
                                ReDim Preserve OP(ip1)
                                Exit For
                            End If
                        Next
                    End If
                End If
            Next
            For i = UBound(OP) To 1 Step -1
                ip2 += 1
                ReDim Preserve sta(ip2)
                sta(ip2) = OP(i)
                ReDim Preserve OP(i)
            Next
            For i = 1 To UBound(sta)
                If Not IsNumeric(sta(i)) Then
                    If sta(i) = "+" Then
                        sta(i) = sta(i - 1) + sta(i - 2)
                    ElseIf sta(i) = "-" Then
                        sta(i) = sta(i - 2) - sta(i - 1)
                    ElseIf sta(i) = "*" Then
                        sta(i) = sta(i - 1) * sta(i - 2)
                    ElseIf sta(i) = "/" Then
                        sta(i) = sta(i - 2) / sta(i - 1)
                    End If
                    sta(i - 2) = Nothing : sta(i - 1) = Nothing
                    Dim ps = i - 1
                    For j = i - 1 To 1 Step -1
                        If sta(j) <> Nothing Then
                            sta(ps) = sta(j)
                            sta(j) = Nothing
                            ps -= 1
                        End If
                    Next
                End If
            Next
            T1.Text = sta(UBound(sta))
        End If
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
