Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        'Dim a, b, c, k
        'k = Fix(Rnd() * 10)
        'If k > 5 Then
        'a = 1
        'Else
        'a = 0
        'End If
        'For i = 1 To 8
        'k = Fix(Rnd() * 10)
        'If k > 5 Then
        'b = b & 1
        'Else
        'b = b & 0
        'End If
        'Next
        'For i = 1 To 23
        'k = Fix(Rnd() * 10)
        'If k > 5 Then
        'c = c & 1
        'Else
        'c = c & 0
        'End If
        'Next
        'TextBox1.Text = a : TextBox2.Text = b : TextBox3.Text = c
        TextBox1.Text = "1" : TextBox2.Text = "10000110" : TextBox3.Text = "01000011110000000000000" : TextBox4.Text = ""
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim a, b, c
        a = TextBox1.Text : b = TextBox2.Text : c = TextBox3.Text
        Dim k1, k2, k3
        k1 = noma(b) : k1 -= 127
        k2 = flo(c) : k2 += 1
        k3 = k2 * (2 ^ k1)
        If Val(a) = 1 Then
            k3 *= -1
        End If
        TextBox4.Text = k3
    End Sub
    Function noma(ByVal a As Object)
        Dim b = Val(a)
        Dim ans, i
        i = 0
        While b > 0
            ans += (b Mod 10) * (2 ^ i)
            i += 1
            b = Fix(b / 10)
        End While
        Return ans
    End Function
    Function flo(ByVal a As Object)
        Dim data
        Dim k As Boolean = False
        For i = Len(a) - 1 To 0 Step -1
            If a(i) = "1" Then
                k = True
            End If
            If k = True Then
                data = a(i) & data
            End If
        Next
        Dim k1
        k1 = noma(data)
        Return (Val(k1) / (2 ^ Len(data)))
    End Function

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Close()
    End Sub
End Class
