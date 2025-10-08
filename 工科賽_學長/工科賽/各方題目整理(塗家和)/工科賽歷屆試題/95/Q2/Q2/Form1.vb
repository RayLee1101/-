Public Class Form1
    Dim data
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        data = T1.Text
        If Len(data) > 11 Then
            MsgBox("欲傳遞訊息的數不超過11個", MsgBoxStyle.OkOnly)
        ElseIf check() Then
            MsgBox("欲傳遞的值應該是0或1", MsgBoxStyle.OkOnly)
        Else
            Dim k
            For i = 1 To 4
                If 2 ^ i >= (Len(data) + i + 1) Then
                    k = i
                    Exit For
                End If
            Next
            Dim nd(Len(data) + k) As Integer
            Dim ip, p
            ip = 1 : p = 0
            For i = 1 To UBound(nd)
                If i <> 1 And i <> 2 And i <> 4 And i <> 8 And i <> 16 Then
                    nd(i) = Val(data(Len(data) - ip))
                    If nd(i) = 1 Then
                        p += 1
                    End If
                    ip += 1
                Else
                    nd(i) = -1
                End If
            Next
            ip = 1
            Dim code(p), n(k)
            For i = 1 To UBound(nd)
                If nd(i) = 1 Then
                    code(ip) = cha(i, k)
                    ip += 1
                End If
            Next
            For i = 1 To (ip - 1)
                For j = 0 To Len(code(i)) - 1
                    If code(i)(j) = "1" Then
                        n(j + 1) += 1
                    End If
                Next
            Next
            ip = 1
            Dim ans
            For i = UBound(nd) To 1 Step -1
                If nd(i) = -1 Then
                    nd(i) = (Val(n(ip)) Mod 2)
                    ip += 1
                End If
                ans &= nd(i)
                If ip > UBound(n) Then
                    Exit For
                End If
            Next
            T2.Text = ans
        End If
    End Sub
    Function check()
        For i = 0 To Len(data) - 1
            If data(i) <> "0" And data(i) <> "1" Then
                Return True
            End If
        Next
        Return False
    End Function
    Function cha(ByVal a As Integer, ByVal b As Integer)
        Dim k
        For i = 1 To b
            k = (a Mod 2) & k
            a = Fix(a / 2)
        Next
        Return k
    End Function
End Class
