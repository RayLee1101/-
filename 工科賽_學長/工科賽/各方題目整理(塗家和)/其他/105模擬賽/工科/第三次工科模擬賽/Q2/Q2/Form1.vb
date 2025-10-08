Public Class Form1
    Dim ans() : Dim ip
    Dim visit() As Boolean
    Dim arr As ArrayList
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If IsNumeric(T1.Text) Then
            Dim n = Val(T1.Text)
            Dim w As String = n
            ReDim visit(n)
            arr = New ArrayList
            ip = 0
            ReDim ans(ip)
            Call creat(0)
            Dim count(ip, n)
            For i = 1 To ip
                Dim s = Split(ans(i), " ")
                For j = 0 To UBound(s)
                    count(i, Val(s(j))) += 1
                Next
            Next
            For i = 1 To ip
                For j = i + 1 To ip

                    Dim o = True
                    For s = 1 To n
                        If count(i, s) <> count(j, s) Then
                            o = False
                            Exit For
                        End If
                    Next
                    If o = True Then
                        ans(j) = Nothing
                        For s = 0 To n
                            count(j, s) = Nothing
                        Next
                    End If

                Next
            Next
            For i = 1 To ip
                If Not (ans(i) Is Nothing) Then
                    Dim s() = Split(ans(i), " ")
                    For j = 0 To UBound(s)
                        For r = j + 1 To UBound(s)
                            If s(j) < s(r) Then
                                Dim rp = s(j)
                                s(j) = s(r)
                                s(r) = rp
                            End If
                        Next
                    Next
                    ans(i) = Join(s, " ")
                End If
            Next
            For i = 1 To ip
                For j = i + 1 To ip
                    If Not (ans(i) Is Nothing) And Not (ans(j) Is Nothing) Then
                        Dim k = Split(ans(i), " ")
                        Dim k2 = Split(ans(j), " ")
                        If Val(k(0)) < (k2(0)) Then
                            Dim p = ans(i)
                            ans(i) = ans(j)
                            ans(j) = p
                        ElseIf Val(k(0)) = Val(k2(0)) Then
                            If Val(k(1)) < (k2(1)) Then
                                Dim p = ans(i)
                                ans(i) = ans(j)
                                ans(j) = p
                            End If
                        End If
                    End If
                Next
            Next
            Dim os As Boolean = False
            For i = 1 To ip
                If Not (ans(i) Is Nothing) And InStr(ans(i), " ") > 0 Then
                    If os = True Then
                        w = w & " =" & Replace(ans(i), " ", "+") & vbNewLine
                    Else
                        w = w & "=" & Replace(ans(i), " ", "+") & vbNewLine
                        os = True
                    End If
                End If
            Next
            RichTextBox1.Text = w
        Else
            MsgBox("請輸入數字")
        End If
    End Sub
    Private Sub creat(ByVal a As Integer)
        If a = UBound(visit) Then
            ip += 1
            ReDim Preserve ans(ip)
            ans(ip) = (Join(arr.ToArray, " "))
        Else
            For i = 1 To UBound(visit)
                If a + i <= UBound(visit) Then
                    arr.Add(i)
                    Call creat(a + i)
                    arr.Remove(i)
                Else
                    Exit For
                End If
            Next
        End If
    End Sub
End Class
