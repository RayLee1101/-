Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim o1(6), o2(6), o3(6)
        o1(1) = T1 : o1(2) = T2 : o1(3) = T3 : o1(4) = T4 : o1(5) = T5 : o1(6) = T6
        o2(1) = T7 : o2(2) = T8 : o2(3) = T9 : o2(4) = T10 : o2(5) = T11 : o2(6) = T12
        o3(1) = o1 : o3(2) = o2 : o3(3) = o3 : o3(4) = O4 : o3(5) = O5 : o3(6) = O6
        Dim price(6), weight(6), CP(6)
        For i = 1 To 6
            price(i) = Val(o1(i).Text)
            weight(i) = Val(o2(i).Text)
            CP(i) = price(i) / weight(i)
        Next
        Dim t = Val(T13.Text)
        Dim ans(6)
        While t > 0
            Dim p = 1
            For i = 1 To 6
                If CP(i) > CP(p) Then
                    p = i
                End If
            Next
            Dim k = Fix(t / weight(p))
            ans(p) = k
            t -= (k * weight(p))
            CP(p) = 0
        End While
        Dim w, sum
        sum = 0
        For i = 1 To 6
            If ans(i) <> 0 Then
                w = w & o3(i).Text & "*" & ans(i) & " + "
                sum += (price(i) * ans(i))
            End If
        Next
        L1.Visible = True
        L2.Visible = True
        w = Mid(w, 1, Len(w) - 2)
        L1.Text = w
        L2.Text = sum
    End Sub
End Class
