Public Class Form1
    Dim A, B(), C As Long
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        A = Val(TextBox1.Text)
        C = Val(TextBox3.Text)
        Call cha(Val(TextBox2.Text))
        TextBox4.Text = bigmod()
    End Sub
    Private Sub cha(ByVal g As Integer)
        Dim ip = 0
        ReDim Preserve B(ip)
        While g <> 0
            ReDim Preserve B(ip)
            B(ip) = g Mod 2
            g = Fix(g / 2)
            ip += 1
        End While
    End Sub
    Function bigmod()
        Dim S As Long = 1
        For i = UBound(B) To 0 Step -1
            Try
                S = (S * S) Mod C
                If B(i) = 1 Then
                    S = (A * S) Mod C
                End If
            Catch ex As Exception
                MsgBox("i=" & i & "  S=" & S)
            End Try
        Next
        Return S
    End Function
End Class
