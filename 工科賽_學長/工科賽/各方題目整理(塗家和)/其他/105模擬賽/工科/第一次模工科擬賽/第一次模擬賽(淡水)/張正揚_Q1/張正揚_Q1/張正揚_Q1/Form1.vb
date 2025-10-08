Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim tg = Replace(TextBox1.Text, ",", "")
        Dim n = 1
        For i = 1 To Len(tg)
            If Mid(tg, i, 1) = "*" Or Mid(tg, i, 1) = "+" Or Mid(tg, i, 1) = "-" Or Mid(tg, i, 1) = "/" Then
                n = n + 1
            End If
        Next
        Dim x(n), y(n - 1), z(n - 1)
        n = 1
        For i = 1 To Len(tg)
            If Mid(tg, i, 1) = "*" Or Mid(tg, i, 1) = "+" Or Mid(tg, i, 1) = "-" Or Mid(tg, i, 1) = "/" Then
                y(n) = Mid(tg, i, 1)
                z(n) = i
                n = n + 1
            End If
        Next
        x(1) = Mid(tg, 1, z(1) - 1)
        For i = 2 To n - 1
            x(i) = Mid(tg, z(i - 1) + 1, z(i) - z(i - 1) - 1)
        Next
        x(n) = Mid(tg, z(n - 1) + 1, Len(tg) - z(n - 1))
        Dim c

        n = n - 1
        Do
            c = 0
            'For i = 1 To n
            '    If y(n) = "/" Then
            '        c = 1
            '        one(x(i), x(i + 1))
            '    End If
            'Next

            If c = 0 Then
                For i = 1 To n
                    If y(i) = "*" Then
                        c = 1
                        x(i) = one2(x(i), x(i + 1))
                        y(i) = ""
                        x(i + 1) = ""

                    End If
                Next
            End If

            'If c = 0 Then
            '    For i = 1 To n
            '        If y(i) = "+" Then
            '            c = 1
            '            x(i) = one3(x(i), x(i + 1))
            '            y(i) = ""
            '            x(i + 1) = ""

            '        End If
            '    Next
            'End If

            If c = 0 Then
                For i = 1 To n
                    If y(i) = "-" Then
                        c = 1
                        x(i) = one4(x(i), x(i + 1))
                        y(i) = ""
                        x(i + 1) = ""

                    End If
                Next
            End If

            If c = 1 Then
                For i = 1 To n
                    For j = 1 To n

                        If y(j) = "" And j <> n Then
                            y(j) = y(j + 1)
                            y(j + 1) = ""
                        End If
                    Next
                Next

                For i = 1 To n + 1
                    For j = 1 To n + 1
                        If x(j) = "" And j <> n + 1 Then
                            x(j) = x(j + 1)
                            x(j + 1) = ""
                        End If

                    Next
                Next

                n = n - 1
            End If

            'For i = 1 To n + 1
            '    MsgBox(x(i))
            'Next
            'For i = 1 To n
            '    MsgBox(y(i))
            'Next


            c = 0
            For i = 1 To n
                If y(n) <> "" Then
                    c = 1
                End If
            Next
        Loop Until c = 0
    End Sub

    Sub one(ByVal x, ByVal y)

    End Sub

    Function one2(ByVal x, ByVal y)
        Dim ans
        Dim n
        If Len(x) > Len(y) Then n = Len(x) Else n = Len(y)
        Dim a(n), b(n), ans
        For i = 1 To n
            If i > Len(x) Then
                a(i) = 0
            Else
                a(i) = Val(Mid(StrReverse(x), i, 1))
            End If

            If i > Len(y) Then
                b(i) = 0
            Else
                b(i) = Val(Mid(StrReverse(y), i, 1))
            End If
        Next

        For i = 1 To n
            For j = 1 To n

            Next
        Next
        Return ans
    End Function

    Function one3(ByVal x, ByVal y)
        Dim n
        If Len(x) > Len(y) Then n = Len(x) Else n = Len(y)
        Dim a(n), b(n), ans
        For i = 1 To n
            If i > Len(x) Then
                a(i) = 0
            Else
                a(i) = Val(Mid(StrReverse(x), i, 1))
            End If

            If i > Len(y) Then
                b(i) = 0
            Else
                b(i) = Val(Mid(StrReverse(y), i, 1))
            End If
        Next
        ans = ""
        For i = 1 To n
            ans = ans & Val(a(i)) + Val(b(i))
        Next
        ans = StrReverse(ans)
        Return ans
    End Function

    Function one4(ByVal x, ByVal y)
        Dim n
        If Len(x) > Len(y) Then n = Len(x) Else n = Len(y)
        Dim a(n), b(n), ans
        For i = 1 To n
            If i > Len(x) Then
                a(i) = 0
            Else
                a(i) = Val(Mid(StrReverse(x), i, 1))
            End If

            If i > Len(y) Then
                b(i) = 0
            Else
                b(i) = Val(Mid(StrReverse(y), i, 1))
            End If
        Next

        ans = ""
        For i = 1 To n
            If Val(a(i)) < Val(b(i)) Then
                Dim t = 1
                Do
                    If i + t > UBound(a) Then Exit Do
                    a(i + t) = Val(a(i + t)) - 1
                    a(i + t - 1) = Val(a(i + t - 1)) + 10
                    t = t + 1
                    If i + t > UBound(a) Then Exit Do
                Loop Until Val(a(i + t)) >= 0
            End If


            ans = ans & Val(a(i)) - Val(b(i))
        Next
        ans = StrReverse(ans)
        Return ans
    End Function
End Class
