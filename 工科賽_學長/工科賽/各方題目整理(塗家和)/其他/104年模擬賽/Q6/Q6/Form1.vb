Imports System.Numerics
Public Class Form1
    Dim data(79)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim a = TextBox1.Text
        Dim k = Mid(a, 3, 8)
        Dim s = cha(10, 2, k)
        If Len(s) < 27 Then
            s = StrDup(27 - Len(s), "0") & s
        End If
        For i = 26 To 0 Step -1
            If 27 - i <= Len(s) Then
                data(i) = s(26 - i)
            Else
                data(i) = "0"
            End If
        Next
        data(27) = Mid(a, 2, 1)
        k = Mid(a, 1, 1)
        k = Asc(k) - Asc("A")
        s = cha(10, 2, k)
        If Len(s) < 5 Then
            s = StrDup(5 - Len(s), "0") & s
        End If
        For i = 32 To 28 Step -1
            If 32 - i <= Len(s) - 1 Then
                data(i) = s(32 - i)
            Else
                data(i) = "0"
            End If
        Next
        a = TextBox2.Text
        Dim y = Val(Mid(a, 1, 4)) - 1900 : Dim m = Mid(a, 5, 2) : Dim d = Mid(a, 7, 2)
        s = cha(10, 2, d)
        If Len(s) < 5 Then
            s = StrDup(5 - Len(s), "0") & s
        End If
        For i = 37 To 33 Step -1
            If 37 - i <= Len(s) - 1 Then
                data(i) = s(37 - i)
            Else
                data(i) = "0"
            End If
        Next
        s = cha(10, 2, m)
        If Len(s) < 4 Then
            s = StrDup(4 - Len(s), "0") & s
        End If
        For i = 41 To 38 Step -1
            If 41 - i <= Len(s) - 1 Then
                data(i) = s(41 - i)
            Else
                data(i) = "0"
            End If
        Next
        s = cha(10, 2, y)
        If Len(s) < 7 Then
            s = StrDup(7 - Len(s), "0") & s
        End If
        For i = 48 To 42 Step -1
            If 48 - i <= Len(s) - 1 Then
                data(i) = s(48 - i)
            Else
                data(i) = "0"
            End If
        Next
        If ComboBox1.Text = "已婚" Then
            data(49) = "1"
        Else
            data(49) = "0"
        End If
        If ComboBox2.Text = "博士" Then
            data(52) = "0" : data(51) = "0" : data(50) = "0"
        ElseIf ComboBox2.Text = "碩士" Then
            data(52) = "0" : data(51) = "0" : data(50) = "1"
        ElseIf ComboBox2.Text = "大學" Then
            data(52) = "0" : data(51) = "1" : data(50) = "0"
        ElseIf ComboBox2.Text = "專科" Then
            data(52) = "0" : data(51) = "1" : data(50) = "1"
        ElseIf ComboBox2.Text = "高中" Then
            data(52) = "1" : data(51) = "0" : data(50) = "0"
        ElseIf ComboBox2.Text = "國中" Then
            data(52) = "1" : data(51) = "0" : data(50) = "1"
        ElseIf ComboBox2.Text = "小學" Then
            data(52) = "1" : data(51) = "1" : data(50) = "0"
        ElseIf ComboBox2.Text = "未知" Then
            data(52) = "1" : data(51) = "1" : data(50) = "1"
        End If
        a = TextBox3.Text
        s = cha(10, 2, Mid(a, 3, 8))
        If Len(s) < 27 Then
            s = StrDup(27 - Len(s), "0") & s
        End If
        For i = 79 To 53 Step -1
            If 79 - i <= Len(s) - 1 Then
                data(i) = s(79 - i)
            Else
                data(i) = "0"
            End If
        Next
        TextBox4.Text = cha(2, 16, StrReverse(Join(data, "")))
    End Sub
    Function cha(ByVal a As Integer, ByVal b As Integer, ByVal s As String)
        Dim ans As BigInteger = 0
        For i = 0 To Len(s) - 1
            Select Case s(i)
                Case "A"
                    ans += (10 * (a ^ (Len(s) - 1 - i)))
                Case "B"
                    ans += (11 * (a ^ (Len(s) - 1 - i)))
                Case "C"
                    ans += (12 * (a ^ (Len(s) - 1 - i)))
                Case "D"
                    ans += (13 * (a ^ (Len(s) - 1 - i)))
                Case "E"
                    ans += (14 * (a ^ (Len(s) - 1 - i)))
                Case "F"
                    ans += (15 * (a ^ (Len(s) - 1 - i)))
                Case Else
                    ans += (Val(s(i)) * (a ^ (Len(s) - 1 - i)))
            End Select
        Next
        Dim rn
        Dim kst(0), ip : ip = -1
        While ans > 0
            ip += 1
            ReDim Preserve kst(ip)
            kst(ip) = (ans Mod b).ToString
            ans = (ans / b) - ((ans Mod b) / b)
        End While
        For i = 0 To ip
            If kst(i) >= 10 Then
                kst(i) = Chr(Asc("A") - 10 + Val(kst(i)))
            End If
        Next
        rn = StrReverse(Join(kst, ""))
        If rn = "" Then
            Return "0"
        End If
        Return rn
    End Function

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim t1, t2, t3, t4, t5
        Dim k = TextBox4.Text
        k = StrReverse(cha(16, 2, k))
        k = k & StrDup(80 - Len(k), "0")
        Dim a = StrReverse(Mid(k, 1, 27))
        Dim s = cha(2, 10, a)
        t1 = s
        a = StrReverse(Mid(k, 29, 5))
        s = cha(2, 10, a)
        t1 = Chr(s + Asc("A")) & k(27) & t1
        Dim y, m, d
        d = StrReverse(Mid(k, 34, 5))
        m = StrReverse(Mid(k, 39, 4))
        y = StrReverse(Mid(k, 43, 7))
        d = cha(2, 10, d)
        m = cha(2, 10, m)
        y = cha(2, 10, y) + 1900
        t2 = y & StrDup(2 - Len(m), "0") & m & StrDup(2 - Len(d), "0") & d
        If k(49) = "1" Then
            t3 = "已婚"
        Else
            t3 = "未婚"
        End If
        a = cha(2, 10, StrReverse(Mid(k, 51, 3)))
        Select Case a
            Case 0
                t4 = "博士"
            Case 1
                t4 = "碩士"
            Case 2
                t4 = "大學"
            Case 3
                t4 = "專科"
            Case 4
                t4 = "高中"
            Case 5
                t4 = "國中"
            Case 6
                t4 = "小學"
            Case 7
                t4 = "未知"
        End Select
        a = StrReverse(Mid(k, 54, 27))
        a = cha(2, 10, a)
        t5 = "09" & a
        TextBox1.Text = t1
        TextBox2.Text = t2
        ComboBox1.Text = t3
        ComboBox2.Text = t4
        TextBox3.Text = t5
    End Sub
End Class
