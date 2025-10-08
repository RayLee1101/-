Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim w = ""
        If Val(T1.Text) < 1 Or Val(T1.Text) > 1000 Or Val(T1.Text) <> Fix(Val(T1.Text)) Then
            MsgBox("輸入有誤")
        Else
            For i = 2 To Val(T1.Text)
                If check(i) Then
                    w = w & i & vbNewLine
                End If
            Next
            R1.Text = w
        End If
    End Sub
    Function check(ByVal a As Integer)
        Dim ans As Boolean = True
        For i = 2 To Math.Sqrt(a)
            If a Mod i = 0 Then
                ans = False
                Exit For
            End If
        Next
        Return ans
    End Function

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim n1, n2, w : w = ""
        Dim ans1 = 1
        n1 = Val(T2.Text) : n2 = Val(T3.Text)
        Dim code(0), ip
        ip = 0
        For i = 2 To Math.Min(n1, n2)
            If check(i) And Math.Min(n1, n2) Mod i = 0 Then
                ip += 1
                ReDim Preserve code(ip)
                code(ip) = i
            End If
        Next
        w = w & "      " & StrDup(5 - Len(Str(n1)), " ") & n1 & "     " & StrDup(5 - Len(Str(n2)), " ") & n2 & vbNewLine
        w = w & "-------------------------" & vbNewLine
        While n1 <> 1 And n2 <> 1
            For i = 1 To ip
                If n1 Mod code(i) = 0 And n2 Mod code(i) = 0 Then
                    ans1 *= code(i)
                    n1 /= code(i)
                    n2 /= code(i)
                    w = w & code(i) & "     " & StrDup(5 - Len(Str(n1)), " ") & n1 & "     " & StrDup(5 - Len(Str(n2)), " ") & n2 & vbNewLine
                    w = w & "-------------------------" & vbNewLine
                    Exit For
                ElseIf i = ip Then
                    Exit While
                End If
            Next
        End While
        R2.Text = w
        L1.Text = ans1
        L2.Text = ans1 * n1 * n2
        L1.Visible = True
        L2.Visible = True
    End Sub
End Class
