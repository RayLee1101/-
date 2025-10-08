Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        R1.Text = ""
        Select Case C1.Text
            Case "單色"
                Call mov(Val(T1.Text), "1", "2", "3")
            Case "雙色"
                If Val(T1.Text) Mod 2 <> 0 Then
                    MsgBox("請輸入2的倍數")
                Else
                    Call mov2(Val(T1.Text), "1", "2", "3")
                End If
            Case "三色"
                If Val(T1.Text) Mod 3 <> 0 Then
                    MsgBox("請輸入3的倍數")
                Else
                    Call mov3(Val(T1.Text), "1", "2", "3")
                End If
        End Select

    End Sub
    Public Sub mov(ByVal n As Integer, ByVal form As String, ByVal aux As String, ByVal tos As String)
        If n > 0 Then
            mov(n - 1, form, tos, aux)
            R1.Text &= "把" & n & "盤，從 " & form & "搬移到" & tos & vbNewLine
            mov(n - 1, aux, form, tos)
        End If
    End Sub
    Private Sub mov2(ByVal n As Integer, ByVal form As String, ByVal aux As String, ByVal tos As String)
        If n > 0 Then
            mov(n - 1, form, tos, aux)
            R1.Text &= "把" & n & "盤，從 " & form & "搬移到" & tos & vbNewLine
            mov(n - 2, aux, form, tos)
        End If
    End Sub
    Private Sub mov3(ByVal n As Integer, ByVal form As String, ByVal aux As String, ByVal tos As String)
        While n > 0
            n -= 1
            Call mov(n - 1, form, aux, tos)
            R1.Text &= "把" & n & "盤，從 " & form & "搬移到" & aux & vbNewLine
            n -= 1
            Call mov(n - 1, tos, aux, form)
            n -= 1
        End While
    End Sub
End Class
