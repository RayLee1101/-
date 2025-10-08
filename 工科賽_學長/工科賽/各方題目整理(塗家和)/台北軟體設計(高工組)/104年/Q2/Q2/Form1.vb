Public Class Form1
    Dim A(), B(), C()
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim s1 = TextBox1.Text
        Dim s2 = TextBox2.Text
        ReDim A(Math.Max(Len(s1), Len(s2)))
        ReDim B(Math.Max(Len(s1), Len(s2)))
        ReDim C(Math.Max(Len(s1), Len(s2)) + 1)
        For i = Len(s1) - 1 To 0 Step -1
            A(Len(s1) - i) = Val(s1(i))
        Next
        For i = Len(s2) - 1 To 0 Step -1
            B(Len(s2) - i) = Val(s2(i))
        Next
        For i = 1 To Math.Max(Len(s1), Len(s2))
            C(i) = A(i) + B(i)
        Next
        For i = 1 To Math.Max(Len(s1), Len(s2))
            If C(i) >= 10 Then
                C(i) -= 10
                C(i + 1) += 1
            End If
        Next
        Dim w
        For i = 1 To UBound(C)
            w = C(i) & w
        Next
        TextBox3.Text = w
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim s1 = TextBox1.Text
        Dim s2 = TextBox2.Text
        ReDim A(Math.Max(Len(s1), Len(s2)))
        ReDim B(Math.Max(Len(s1), Len(s2)))
        ReDim C(Math.Max(Len(s1), Len(s2)) + 1)
        For i = Len(s1) - 1 To 0 Step -1
            A(Len(s1) - i) = Val(s1(i))
        Next
        For i = Len(s2) - 1 To 0 Step -1
            B(Len(s2) - i) = Val(s2(i))
        Next
        For i = 1 To Math.Max(Len(s1), Len(s2))
            C(i) = A(i) - B(i)
        Next
        For i = 1 To Math.Max(Len(s1), Len(s2))
            If C(i) < 0 Then
                C(i) += 10
                C(i + 1) -= 1
            End If
        Next
        Dim w, psy : psy = ""
        If C(UBound(C)) > 0 Or C(UBound(C)) = Nothing Then
            For i = 1 To UBound(C)
                w = C(i) & w
            Next
        Else
            C(1) = 10 - C(1)
            For i = 2 To UBound(C) - 1
                C(i) = 9 - C(i)
            Next
            For i = 1 To UBound(C)
                If C(i) >= 10 Then
                    C(i) -= 10
                    C(i + 1) += 1
                End If
            Next
            For i = 1 To UBound(C) - 1
                w = C(i) & w
            Next
            psy = "-"
        End If
        Dim ks
        For i = 0 To Len(w) - 1
            If w(i) <> "0" And w(i) <> "-" Then
                ks = i
                Exit For
            End If
        Next
        w = Mid(w, ks + 1, Len(w))
        w = psy & w
        TextBox3.Text = w
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim s1 = TextBox1.Text
        Dim s2 = TextBox2.Text
        ReDim A(Math.Max(Len(s1), Len(s2)))
        ReDim B(Math.Max(Len(s1), Len(s2)))
        ReDim C(Len(s1) * Len(s2))
        For i = Len(s1) - 1 To 0 Step -1
            A(Len(s1) - i) = Val(s1(i))
        Next
        For i = Len(s2) - 1 To 0 Step -1
            B(Len(s2) - i) = Val(s2(i))
        Next
        For i = 1 To UBound(A)
            For j = 1 To UBound(B)
                C(i + j - 1) += (A(i) * B(j))
            Next
        Next
        For i = 1 To UBound(C)
            If C(i) >= 10 Then
                Dim ks = Fix(C(i) / 10)
                C(i) -= (10 * ks)
                C(i + 1) += ks
            End If
        Next
        Dim w
        For i = 1 To UBound(C)
            w = C(i) & w
        Next
        TextBox3.Text = w
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
    End Sub
End Class
