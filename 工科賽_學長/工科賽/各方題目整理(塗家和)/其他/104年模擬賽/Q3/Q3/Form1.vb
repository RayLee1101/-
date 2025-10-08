Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        TextBox2.Text = ""
        Dim dk = TextBox1.Text
        dk = Replace(dk, vbCrLf, ",")
        Dim root = 1
        Dim data() = Split(dk, ",")
        Dim k(UBound(data) * 2, UBound(data) * 2)
        Dim ip(UBound(data) * 2) : Dim ans(UBound(data) * 2)
        For i = 0 To UBound(ans)
            ans(i) = -1
        Next
        For i = 0 To UBound(data) - 1 Step 2
            If Val(data(i + 1)) = 999 Then
                root = data(i)
            Else
                ip(Val(data(i + 1))) += 1
                k(Val(data(i + 1)), ip(Val(data(i + 1)))) = data(i)
            End If
        Next
        ans(root) = 0
        For i = 1 To UBound(ans)
            For j = 0 To UBound(ans)
                If ans(j) = i - 1 And IsNothing(ip(j)) = False Then
                    For s = 1 To ip(j)
                        ans(k(j, s)) = i
                    Next
                End If
            Next
        Next
        For i = 0 To UBound(ans)
            If ans(i) <> -1 Then
                TextBox2.Text &= (i & "-" & ans(i) & vbNewLine)
            End If
        Next
    End Sub
End Class
