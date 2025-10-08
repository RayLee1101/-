Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim a
        a = Val(TextBox1.Text)
        If a > 32768 Then
            TextBox2.Text = "overflow"
        Else
            Dim k1, k2, k3
            k3 = 0
            If a < 0 Then
                k3 = 1
                a *= -1
            End If
            k1 = Fix(a)
            k2 = a - k1
            TextBox2.Text = k3 & Int(k1) & "." & Fra(k2)
        End If
    End Sub
    Function Int(ByVal a As Integer)
        Dim ans
        For i = 1 To 15
            ans = (a Mod 2) & ans
            a = Fix(a / 2)
        Next
        Return ans
    End Function
    Function Fra(ByVal a As Double)
        Dim ans
        For i = 1 To 8
            a = a * 2
            ans = ans & Fix(a)
            a = a - Fix(a)
        Next
        Return ans
    End Function

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Close()
    End Sub
End Class
