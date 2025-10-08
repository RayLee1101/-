Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim k1(100), k2(100), k3(10000), w
        Dim r1() = Split(T1.Text, " ")
        Dim r2() = Split(T3.Text, " ")
        w = ""
        For i = 0 To UBound(r1) Step 2
            k1(Val(r1(i + 1))) = Val(r1(i))
        Next
        For i = 0 To UBound(r2) Step 2
            k2(Val(r2(i + 1))) = Val(r2(i))
        Next
        Select Case T2.Text
            Case "+"
                For i = 0 To 100
                    k3(i) = k1(i) + k2(i)
                Next
            Case "-"
                For i = 0 To 100
                    k3(i) = k1(i) - k2(i)
                Next
            Case "*"
                For i = 0 To 100
                    For j = 0 To 100
                        k3(i + j) += (k1(i) * k2(j))
                    Next
                Next
        End Select
        For i = 10000 To 0 Step -1
            If k3(i) <> 0 Then
                w = w & k3(i) & " " & i & " "
            End If
        Next
        T4.Text = w
    End Sub
End Class
