Public Class Form1
    Dim bmp As Bitmap = New Bitmap(640, 480)
    Dim rst(640, 480)
    Dim rst2(640, 480)
    Dim count = 0
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Randomize()
        P1.Image = Nothing
        T2.Text = ""
        bmp = New Bitmap(640, 480)
        ReDim rst(640, 480), rst2(640, 480)
        count = 0
        For i = 1 To Val(T1.Text)
            Dim s As Point = New Point(0, 0)
            Dim w, h As Integer : w = 0 : h = 0
            While s.X < 30 Or s.X > 600
                s.X = Fix(Rnd() * 600)
            End While
            While s.Y < 30 Or s.Y > 450
                s.Y = Fix(Rnd() * 450)
            End While
            While w < 10 Or w > 25
                w = Fix(Rnd() * 25)
            End While
            While h < 10 Or h > 25
                h = Fix(Rnd() * 25)
            End While
            Dim pkt() As Integer : Dim ip = 0 : ReDim pkt(ip)
            Dim psq As Boolean = False
            For k1 = s.X To s.X + w
                For k2 = s.Y To s.Y + h
                    If rst(k1, k2) = Nothing Then
                        If k1 = s.X Or k2 = s.Y Or k1 = s.X + w Or k2 = s.Y + h Then
                            rst(k1, k2) = -1 * i
                        Else
                            rst(k1, k2) = i
                        End If
                    Else
                        Dim o As Boolean = True
                        For pt = 1 To ip
                            If pkt(pt) = Math.Abs(rst(k1, k2)) Then
                                o = False
                                Exit For
                            End If
                        Next
                        If o = True Then
                            If psq = False Then
                                count += 1
                                psq = True
                            End If
                            ip += 1
                            ReDim Preserve pkt(ip)
                            pkt(ip) = Math.Abs(rst(k1, k2))
                            count += 1
                        End If
                        rst2(k1, k2) = 1
                        If k1 = s.X Or k2 = s.Y Or k1 = s.X + w Or k2 = s.Y + h Then
                            rst(k1, k2) = -1 * i
                        Else
                            If rst(k1, k2) > 0 Then
                                rst(k1, k2) = i
                            End If
                        End If
                    End If
                Next
            Next
        Next
        For k1 = 1 To 640
            For k2 = 1 To 480
                If rst(k1, k2) < 0 Then
                    bmp.SetPixel(k1, k2, Color.Black)
                End If
            Next
        Next
        P1.Image = bmp
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        For i = 1 To 640
            For j = 1 To 480
                If rst2(i, j) = 1 Then
                    bmp.SetPixel(i, j, Color.Black)
                End If
            Next
        Next
        P1.Image = bmp
        T2.Text = count
    End Sub
End Class
