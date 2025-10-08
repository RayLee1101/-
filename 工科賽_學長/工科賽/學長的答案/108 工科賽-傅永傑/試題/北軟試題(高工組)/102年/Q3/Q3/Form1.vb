Public Class Form1
    Dim t(,)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim n = Val(T1.Text)
        If n < 3 Or n > 11 Or n Mod 2 = 0 Then
            T2.Text = "錯誤"
            For i = 1 To UBound(t, 1)
                For j = 1 To UBound(t, 2)
                    Me.Controls.Remove(t(i, j))
                Next
            Next
        Else
            T2.Text = "正確"
            Dim k(n, n) As TextBox
            For i = 1 To n
                For j = 1 To n
                    k(i, j) = New TextBox
                    k(i, j).Height = 22 : k(i, j).Width = 40
                    k(i, j).Top = 80 + ((j - 1) * 24)
                    k(i, j).Left = 100 + ((i - 1) * 42)
                    Me.Controls.Add(k(i, j))
                Next
            Next
            Dim y = 1, x = Fix(n / 2) + 1
            For i = 1 To n * n
A:
                If x < 1 Then
                    x += n
                End If
                If x > n Then
                    x -= n
                End If
                If y > n Then
                    y -= n
                End If
                If y < 1 Then
                    y += n
                End If
                If k(x, y).Text <> "" Then
                    x += 1 : y += 2
                    GoTo A
                End If
                k(x, y).Text = i
                x -= 1 : y -= 1
            Next
            t = k
        End If
    End Sub
End Class
