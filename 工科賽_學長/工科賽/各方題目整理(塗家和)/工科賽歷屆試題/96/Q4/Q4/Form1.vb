Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        TextBox2.Text = ""
        Dim data = TextBox1.Text
        Dim stack(), output(), ip1, ip2
        ip1 = 1 : ip2 = 1
        ReDim Preserve stack(ip1) : ReDim Preserve output(ip2)
        For s = 0 To Len(data) - 1
            If data(s) = "+" Then
                If check(stack(ip1 - 1)) <> Nothing And check(stack(ip1 - 1)) >= 1 Then
                    For i = ip1 To 0 Step -1
                        If stack(i) <> "(" Then
                            output(ip2) = stack(i)
                            ip2 += 1
                            ReDim Preserve output(ip2)
                        End If
                    Next
                    ip1 = 2 : ReDim Preserve stack(ip1)
                    stack(1) = "+"
                Else
                    stack(ip1) = "+"
                    ip1 += 1
                End If
            ElseIf data(s) = "-" Then
                If check(stack(ip1 - 1)) <> Nothing And check(stack(ip1 - 1)) >= 1 Then
                    For i = ip1 To 0 Step -1
                        If stack(i) <> "(" Then
                            output(ip2) = stack(i)
                            ip2 += 1
                            ReDim Preserve output(ip2)
                        End If
                    Next
                    ip1 = 2 : ReDim Preserve stack(ip1)
                    stack(1) = "-"
                Else
                    stack(ip1) = "-"
                    ip1 += 1
                End If
            ElseIf data(s) = "*" Then
                If check(stack(ip1 - 1)) <> Nothing And check(stack(ip1 - 1)) >= 2 Then
                    For i = ip1 To 0 Step -1
                        If stack(i) <> "(" Then
                            output(ip2) = stack(i)
                            ip2 += 1
                            ReDim Preserve output(ip2)
                        End If
                    Next
                    ip1 = 2 : ReDim Preserve stack(ip1)
                    stack(1) = "*"
                Else
                    stack(ip1) = "*"
                    ip1 += 1
                End If
            ElseIf data(s) = "/" Then
                If check(stack(ip1 - 1)) <> Nothing And check(stack(ip1 - 1)) >= 2 Then
                    For i = ip1 To 0 Step -1
                        If stack(i) <> "(" Then
                            output(ip2) = stack(i)
                            ip2 += 1
                            ReDim Preserve output(ip2)
                        End If
                    Next
                    ip1 = 2 : ReDim Preserve stack(ip1)
                    stack(1) = "/"
                Else
                    stack(ip1) = "/"
                    ip1 += 1
                End If
            ElseIf data(s) = "(" Then
                stack(ip1) = "("
                ip1 += 1
            ElseIf data(s) = ")" Then
                For i = ip1 To 0 Step -1
                    If stack(i) = "(" Then
                        Exit For
                    Else
                        output(ip2) = stack(i)
                        ip2 += 1
                        ip1 -= 1
                        ReDim Preserve stack(ip1) : ReDim Preserve output(ip2)
                    End If
                Next
            Else
                output(ip2) = data(s)
                ip2 += 1
            End If
            ReDim Preserve stack(ip1) : ReDim Preserve output(ip2)
        Next
        For i = ip1 To 0 Step -1
            If stack(i) <> "(" Then
                output(ip2) = stack(i)
                ip2 += 1
                ReDim Preserve output(ip2)
            End If
        Next
        For i = 1 To ip2
            If output(i) <> Nothing And output(i) <> " " Then
                TextBox2.Text &= output(i)
            End If
        Next
    End Sub
    Function check(ByVal a As String)
        For i = 0 To Len(a) - 1
            If a(i) <> "(" And a(i) <> ")" Then
                a = a(i)
            End If
        Next
        If a = "+" Or a = "-" Then
            Return 1
        ElseIf a = "*" Or a = "/" Then
            Return 2
        Else
            Return Nothing
        End If
    End Function
End Class
