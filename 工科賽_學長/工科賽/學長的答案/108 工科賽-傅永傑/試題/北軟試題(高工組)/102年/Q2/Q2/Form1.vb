Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim x1, x2, x3, y1, y2, y3
        x1 = Val(T1.Text) : y1 = Val(T2.Text)
        x2 = Val(T3.Text) : y2 = Val(T4.Text)
        x3 = Val(T5.Text) : y3 = Val(T6.Text)
        Dim d1, d2, d3
        d1 = Math.Round(Math.Sqrt(((x1 - x2) ^ 2) + ((y1 - y2) ^ 2)), 3)
        d2 = Math.Round(Math.Sqrt(((x3 - x2) ^ 2) + ((y3 - y2) ^ 2)), 3)
        d3 = Math.Round(Math.Sqrt(((x1 - x3) ^ 2) + ((y1 - y3) ^ 2)), 3)
        L1.Visible = True : L2.Visible = True : L3.Visible = True : L4.Visible = True
        L1.Text = "座標1~座標2的邊長=" & d1
        L2.Text = "座標2~座標3的邊長=" & d2
        L3.Text = "座標3~座標1的邊長=" & d3
        Dim o As Boolean = False
        If o = False Then
            If d1 = 0 Or d2 = 0 Or d3 = 0 Then
                o = True
                L4.Text = "有相同的點座標!"
            End If
        End If
        If o = False Then
            If ((x2 - x1) / (y2 - y1)) = ((x3 - x2) / (y3 - y2)) Then
                o = True
                L4.Text = "此為三點一直線!"
            End If
        End If
        If o = False Then
            If d1 = d2 And d2 = d3 Then
                o = True
                L4.Text = "此為正三角形!"
            End If
        End If
        If o = False Then
            Dim a, b
            If d1 = d2 Then
                a = d1
                b = d3
            ElseIf d1 = d3 Then
                a = d1
                b = d2
            ElseIf d2 = d3 Then
                a = d3
                b = d1
            Else
                a = -1
                b = 0
            End If
            If a > 0 And b = Math.Round(Math.Sqrt(2) * a, 3) Then
                o = True
                L4.Text = "此為等腰直角三角形!"
            End If
        End If
        If o = False Then
            Dim a, b
            If d1 = d2 Then
                a = d1
                b = d3
            ElseIf d1 = d3 Then
                a = d1
                b = d2
            ElseIf d2 = d3 Then
                a = d3
                b = d1
            Else
                a = -1
                b = 0
            End If
            If a > 0 Then
                o = True
                L4.Text = "此為等腰三角形!"
            End If
        End If
        If o = False Then
            Dim a = Math.Min(d1, Math.Min(d2, d3))
            Dim c = Math.Max(d1, Math.Max(d2, d3))
            Dim b
            If (a = d1 And c = d2) Or (a = d2 And c = d1) Then
                b = d3
            ElseIf (a = d2 And c = d3) Or (a = d3 And c = d2) Then
                b = d1
            Else
                b = d2
            End If
            If (a ^ 2) + (b ^ 2) = c ^ 2 Then
                o = True
                L4.Text = "此為直角三角形!"
            End If
        End If
        If o = False Then
            Dim a = Math.Min(d1, Math.Min(d2, d3))
            Dim c = Math.Max(d1, Math.Max(d2, d3))
            Dim b
            If (a = d1 And c = d2) Or (a = d2 And c = d1) Then
                b = d3
            ElseIf (a = d2 And c = d3) Or (a = d3 And c = d2) Then
                b = d1
            Else
                b = d2
            End If
            If (a ^ 2) + (b ^ 2) < c ^ 2 Then
                o = True
                L4.Text = "此為鈍角三角形!"
            End If
        End If
        If o = False Then
            Dim a = Math.Min(d1, Math.Min(d2, d3))
            Dim c = Math.Max(d1, Math.Max(d2, d3))
            Dim b
            If (a = d1 And c = d2) Or (a = d2 And c = d1) Then
                b = d3
            ElseIf (a = d2 And c = d3) Or (a = d3 And c = d2) Then
                b = d1
            Else
                b = d2
            End If
            If (a ^ 2) + (b ^ 2) > c ^ 2 Then
                o = True
                L4.Text = "此為銳角三角形!"
            End If
        End If
    End Sub
End Class
