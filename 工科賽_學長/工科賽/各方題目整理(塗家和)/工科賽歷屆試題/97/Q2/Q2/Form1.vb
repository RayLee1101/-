Public Class Form1
    Dim check(7)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim a = TextBox1.Text
        Dim k As Boolean = False
        Dim data As Integer = 0
        For i = 0 To Len(a) - 1
            If Asc(a(i)) >= 48 And Asc(a(i)) <= 57 Then
                data = (data * 10) + Val(a(i))
            ElseIf a(i) <> "-" Then
                k = True
            End If
        Next
        If k = True Then
            TextBox2.Text = "輸入號碼不對" : TextBox3.Text = "輸入號碼不對"
        Else
            Dim k1, k2

        End If
    End Sub
    Function ck(ByVal a As Integer)

        For i = 1 To 7
            For j = 1 To Len(a) - Len(check(i))
                Dim rs = Mid(a, j, Len(check(i)))
                If rs = check(i) Then
                    Return i
                End If
            Next
        Next
    End Function

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        check(1) = 157 : check(2) = 421 : check(3) = 442 : check(4) = 7198 : check(5) = 7323 : check(6) = 8573 : check(7) = 204
    End Sub
End Class
