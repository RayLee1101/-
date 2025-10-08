Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim data = ""
        Dim s1 = T1.Text
        data = data & StrReverse(cha1(Val(Mid(s1, 3, 8)), 27))
        If Mid(s1, 2, 1) = "1" Then
            data &= "0"
        Else
            data &= "1"
        End If
        Dim k = Asc(Mid(s1, 1, 1)) - Asc("A")
        data = data & StrReverse(cha1(k, 5))
        s1 = T2.Text
        k = Val(Strings.Right(s1, 2))
        data = data & StrReverse(cha1(k, 5))
        k = Val(Mid(s1, 5, 2))
        data = data & StrReverse(cha1(k, 4))
        k = Val(Mid(s1, 1, 4)) - 1900
        data = data & StrReverse(cha1(k, 7))
        If C1.Text = "未婚" Then
            data = data & "0"
        Else
            data = data & "1"
        End If
        Select Case C2.Text
            Case "博士"
                k = 0
            Case "碩士"
                k = 1
            Case "大學"
                k = 2
            Case "專科"
                k = 3
            Case "高中"
                k = 4
            Case "國中"
                k = 5
            Case "小學"
                k = 6
            Case "未知"
                k = 7
        End Select
        data = data & StrReverse(cha1(k, 3))
        s1 = T3.Text
        k = Val(Mid(s1, 3, 8))
        data = data & StrReverse(cha1(k, 27))
        TextBox4.Text = cha2(StrReverse(data))
    End Sub
    Function cha1(ByVal a As Long, ByVal b As Integer) ' 10 to 2
        Dim ans As String = ""
        While b <> 0
            ans = a Mod 2 & ans
            a = Fix(a / 2)
            b -= 1
        End While
        Return ans
    End Function
    Function cha2(ByVal a As String) ' 2 to 16
        Dim ans As String = ""
        For i = 1 To 77 Step 4
            Dim k = Mid(a, i, 4)
            Dim r = 0
            r += (Val(Mid(k, 1, 1)) * 8)
            r += (Val(Mid(k, 2, 1)) * 4)
            r += (Val(Mid(k, 3, 1)) * 2)
            r += Val(Mid(k, 4, 1))
            If r >= 10 Then
                ans &= Chr(Asc("A") + (r - 10))
            Else
                ans &= r
            End If
        Next
        Return ans
    End Function
    Function cha3(ByVal a As String) ' 16 to 2
        Dim ans = ""
        For i = 1 To 20
            Dim k = Mid(a, i, 1)
            If IsNumeric(k) = False Then
                k = Asc(k) - Asc("A") + 10
            End If
            k = Val(k)
            ans = ans & cha1(k, 4)
        Next
        Return ans
    End Function
    Function cha4(ByVal a As String) ' 2to10
        Dim k = 0 : Dim ans As Long = 0
        For i = Len(a) To 1 Step -1
            ans += (Val(Mid(a, i, 1)) * (2 ^ k))
            k += 1
        Next
        Return Trim(Str(ans))
    End Function
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim s1 = StrReverse(cha3(TextBox4.Text))
        Dim k = StrReverse(Mid(s1, 1, 27))
        Dim r = cha4(k)
        If Mid(s1, 28, 1) = "1" Then
            r = "2" & r
        Else
            r = "1" & r
        End If
        k = StrReverse(Mid(s1, 29, 5))
        Dim p = cha4(k)
        r = Chr(Asc("A") + p) & r
        T1.Text = r : r = ""
        k = StrReverse(Mid(s1, 34, 5))
        r = StrDup((2 - Len(cha4(k))), "0") & cha4(k)
        k = StrReverse(Mid(s1, 39, 4))
        r = StrDup(2 - Len(cha4(k)), "0") & cha4(k) & r
        k = StrReverse(Mid(s1, 43, 7))
        r = (1900 + Val(cha4(k))) & r
        T2.Text = r : r = ""
        r = Mid(s1, 50, 1)
        If r = "0" Then
            C1.Text = "未婚"
        Else
            C2.Text = "已婚"
        End If
        r = StrReverse(Mid(s1, 51, 3))
        k = Val(cha4(r))
        Select Case k
            Case 0
                C2.Text = "博士"
            Case 1
                C2.Text = "碩士"
            Case 2
                C2.Text = "大學"
            Case 3
                C2.Text = "專科"
            Case 4
                C2.Text = "高中"
            Case 5
                C2.Text = "國中"
            Case 6
                C2.Text = "小學"
            Case 7
                C2.Text = "未知"
        End Select
        r = StrReverse(Mid(s1, 54, 27))
        k = cha4(r)
        T3.Text = "09" & k
    End Sub
End Class
