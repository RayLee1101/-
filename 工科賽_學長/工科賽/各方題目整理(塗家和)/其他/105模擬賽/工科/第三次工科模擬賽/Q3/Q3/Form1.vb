Public Class Form1
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim k() = Split(T1.Text, vbCrLf)
        Dim n = Val(k(0))
        Dim map(Val(k(0)), Val(k(0)))
        Dim w = ""
        For i = 1 To UBound(k)
            For j = 0 To Len(k(i)) - 1
                map(i, j + 1) = Val(k(i)(j))
            Next
        Next
        Dim ans(0) : Dim ip = 0
        For i = 1 To n
            For j = 1 To n
                If map(i, j) = 1 Then
                    Dim stack() As Point, top : top = 1 : ReDim stack(top) : stack(top).X = i : stack(top).Y = j
                    map(i, j) = 1 : Dim ip2 = 0
                    ip += 1 : ReDim Preserve ans(ip)
                    Dim max = 0
                    While ip2 < top
                        ip2 += 1
                        Dim ps As Point = stack(ip2)
                        max = Math.Max(max, map(ps.X, ps.Y))
                        If ps.X + 1 <= n Then
                            If map(ps.X + 1, ps.Y) = 1 Then
                                top += 1
                                ReDim Preserve stack(top)
                                stack(top).X = ps.X + 1 : stack(top).Y = ps.Y
                                map(ps.X + 1, ps.Y) = map(ps.X, ps.Y) + 1
                            End If
                        End If

                        If ps.Y + 1 <= n Then
                            If map(ps.X, ps.Y + 1) = 1 Then
                                top += 1
                                ReDim Preserve stack(top)
                                stack(top).X = ps.X : stack(top).Y = ps.Y + 1
                                map(ps.X, ps.Y + 1) = map(ps.X, ps.Y) + 1
                            End If
                        End If

                        If ps.X - 1 > 0 Then
                            If map(ps.X - 1, ps.Y) = 1 Then
                                top += 1
                                ReDim Preserve stack(top)
                                stack(top).X = ps.X - 1 : stack(top).Y = ps.Y
                                map(ps.X - 1, ps.Y) = map(ps.X, ps.Y) + 1
                            End If
                        End If

                        If ps.Y - 1 > 0 Then
                            If map(ps.X, ps.Y - 1) = 1 Then
                                top += 1
                                ReDim Preserve stack(top)
                                stack(top).X = ps.X : stack(top).Y = ps.Y - 1
                                map(ps.X, ps.Y - 1) = map(ps.X, ps.Y) + 1
                            End If
                        End If
                    End While
                    map(i, j) = -1
                    ans(ip) = max
                End If
            Next
        Next
        w = w & UBound(ans) & vbNewLine
        For i = 1 To UBound(ans)
            w = w & ans(i) & vbNewLine
        Next
        T2.Text = w
    End Sub
End Class
