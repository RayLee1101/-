Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        T2.Text = protom(T1.Text)
        T3.Text = post(T2.Text)
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        T3.Text = post(T2.Text)
        T1.Text = pro(T2.Text)
    End Sub
    Private Function post(ByVal s As String)
        Dim ans = ""
        Dim stack(), top : top = 0 : ReDim stack(top)
        For i = 0 To Len(s) - 1
            If s(i) = "+" Or s(i) = "-" Or s(i) = "*" Or s(i) = "/" Then
A:
                Dim o1, o2 : o1 = 0 : o2 = 0
                If s(i) = "+" Or s(i) = "-" Then
                    o1 = 1
                ElseIf s(i) = "*" Or s(i) = "/" Then
                    o1 = 2
                End If
                If stack(top) = "+" Or stack(top) = "-" Then
                    o2 = 1
                ElseIf stack(top) = "*" Or stack(top) = "/" Then
                    o2 = 2
                End If
                If o2 >= o1 Then
                    ans = ans & stack(top)
                    top -= 1
                    ReDim Preserve stack(top)
                    GoTo A
                End If
                top += 1
                ReDim Preserve stack(top)
                stack(top) = s(i)
            Else
                ans = ans & s(i)
            End If
        Next
        For i = top To 1 Step -1
            ans = ans & stack(i)
        Next
        Return ans
    End Function
    Private Function pro(ByVal s As String)
        s = StrReverse(s)
        Dim ans = ""
        Dim stack(), top : top = 0 : ReDim stack(top)
        For i = 0 To Len(s) - 1
            If s(i) = "+" Or s(i) = "-" Or s(i) = "*" Or s(i) = "/" Then
B:
                Dim o1, o2 : o1 = 0 : o2 = 0
                If s(i) = "+" Or s(i) = "-" Then
                    o1 = 1
                ElseIf s(i) = "*" Or s(i) = "/" Then
                    o1 = 2
                End If
                If stack(top) = "+" Or stack(top) = "-" Then
                    o2 = 1
                ElseIf stack(top) = "*" Or stack(top) = "/" Then
                    o2 = 2
                End If
                If o2 > o1 Then
                    ans = ans & stack(top)
                    top -= 1
                    ReDim Preserve stack(top)
                    GoTo B
                End If
                top += 1
                ReDim Preserve stack(top)
                stack(top) = s(i)
            Else
                ans = ans & s(i)
            End If
        Next
        For i = top To 1 Step -1
            ans = ans & stack(i)
        Next
        Return StrReverse(ans)
    End Function
    Private Function protom(ByVal s As String)
        s = StrReverse(s)
        Dim stack() : Dim top = 0 : ReDim stack(top)
        For i = 0 To Len(s) - 1
            If s(i) = "+" Or s(i) = "-" Or s(i) = "/" Or s(i) = "*" Then
                stack(top - 1) = stack(top - 1) & s(i) & stack(top)
                top -= 1
                ReDim Preserve stack(top)
            Else
                top += 1
                ReDim Preserve stack(top)
                stack(top) = s(i)
            End If
        Next
        Return StrReverse(stack(top))
    End Function
    Private Function posttom(ByVal s As String)
        Dim stack() : Dim top = 0 : ReDim stack(top)
        For i = 0 To Len(s) - 1
            If s(i) = "+" Or s(i) = "-" Or s(i) = "/" Or s(i) = "*" Then
                stack(top - 1) = stack(top - 1) & s(i) & stack(top)
                top -= 1
                ReDim Preserve stack(top)
            Else
                top += 1
                ReDim Preserve stack(top)
                stack(top) = s(i)
            End If
        Next
        Return stack(top)
    End Function
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        T2.Text = posttom(T3.Text)
        T1.Text = pro(T2.Text)
    End Sub
End Class
