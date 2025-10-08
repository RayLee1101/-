Public Class Form1
    Dim stack = 0
    Dim p(3) As Point
    Dim tar(3, 3) : Dim ip(3)
    Dim kst(3)
    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles P2.Click

    End Sub
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim bmp As Bitmap = New Bitmap(100, 120)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp)
        g.FillRectangle(Brushes.Black, 40, 0, 20, 120)
        Ps1.Image = bmp
        Ps2.Image = bmp
        Ps3.Image = bmp
        p(1).X = P1.Left : p(1).Y = P1.Top
        p(2).X = P2.Left : p(2).Y = P2.Top
        p(3).X = P3.Left : p(3).Y = P3.Top
        tar(1, 1) = P3 : tar(1, 2) = P2 : tar(1, 3) = P1
        ip(1) = 3 : ip(2) = 0 : ip(3) = 0
        kst(1) = 82 : kst(2) = 216 : kst(3) = 350
    End Sub
    Private Sub P3_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles P3.MouseDown
        For i = 1 To 3
            Try
                If tar(i, ip(i)).Equals(P3) Then
                    stack = 3
                    tar(i, ip(i)) = Nothing
                    ip(i) -= 1
                End If
            Catch ex As Exception

            End Try
        Next
    End Sub
    Private Sub P1_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles P1.MouseDown
        For i = 1 To 3
            Try
                If tar(i, ip(i)).Equals(P1) Then
                    stack = 1
                    p(1).X -= e.X
                    p(1).Y -= e.Y
                    tar(i, ip(i)) = Nothing
                    ip(i) -= 1
                End If
            Catch ex As Exception

            End Try
        Next
    End Sub
    Private Sub P1_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles P1.MouseUp
        If stack = 1 Then
            P1.Top = e.Y + p(1).Y
            P1.Left = e.X + p(1).X
            p(1).X = P1.Left : p(1).Y = P1.Top
            ip(check(p(1).X)) += 1
            tar(check(p(1).X), ip(check(p(1).X))) = P1
            p(1).X = kst(check(p(1).X)) + 24 : p(1).Y = 194 - (ip(check(p(1).X)) * 18)
            P1.Top = p(1).Y
            P1.Left = p(1).X
            stack = 0
            If loss() Then
                MsgBox("你輸了")
            ElseIf win() Then
                MsgBox("你贏了")
            End If
        End If
    End Sub
    Private Sub P2_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles P2.MouseDown
        For i = 1 To 3
            Try
                If tar(i, ip(i)).Equals(P2) Then
                    stack = 2
                    p(2).X -= e.X
                    p(2).Y -= e.Y
                    tar(i, ip(i)) = Nothing
                    ip(i) -= 1
                End If
            Catch ex As Exception

            End Try
        Next
    End Sub
    Private Sub P2_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles P2.MouseUp
        If stack = 2 Then
            P2.Top = e.Y + p(2).Y
            P2.Left = e.X + p(2).X
            p(2).X = P2.Left : p(2).Y = P2.Top
            ip(check(p(2).X)) += 1
            tar(check(p(2).X), ip(check(p(2).X))) = P2
            p(2).X = kst(check(p(2).X)) + 9 : p(2).Y = 194 - (ip(check(p(2).X)) * 18)
            P2.Top = p(2).Y
            P2.Left = p(2).X
            If loss() Then
                MsgBox("你輸了")
            ElseIf win() Then
                MsgBox("你贏了")
            End If
            stack = 0
        End If
    End Sub
    Private Sub P3_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles P3.MouseUp
        If stack = 3 Then
            P3.Top = e.Y + p(3).Y
            P3.Left = e.X + p(3).X
            p(3).X = P3.Left : p(3).Y = P3.Top
            ip(check(p(3).X)) += 1
            tar(check(p(3).X), ip(check(p(3).X))) = P3
            p(3).X = kst(check(p(3).X)) : p(3).Y = 194 - (ip(check(p(3).X)) * 18)
            P3.Top = p(3).Y
            P3.Left = p(3).X
            If loss() Then
                MsgBox("你輸了")
            ElseIf win() Then
                MsgBox("你贏了")
            End If
            stack = 0
        End If
    End Sub
    Private Function check(ByVal x As Integer)
        If x <= 199 Then
            Return 1
        ElseIf x > 199 And x <= 329 Then
            Return 2
        Else
            Return 3
        End If
    End Function
    Private Function loss()
        For i = 1 To 3
            For j = 1 To ip(i) - 1
                If Val(Mid(tar(i, j + 1).name.ToString, 2, 1)) > Val(Mid(tar(i, j).name.ToString, 2, 1)) Then
                    Return True
                End If
            Next
        Next
        Return False
    End Function
    Private Function win()
        Try
            If tar(3, 1).Equals(P3) And tar(3, 2).Equals(P2) And tar(3, 3).Equals(P1) Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        P3.Top = 176 : P3.Left = 82
        P2.Top = 159 : P2.Left = 93
        P1.Top = 142 : P1.Left = 106
        p(1).X = P1.Left : p(1).Y = P1.Top
        p(2).X = P2.Left : p(2).Y = P2.Top
        p(3).X = P3.Left : p(3).Y = P3.Top
        tar(1, 1) = P3 : tar(1, 2) = P2 : tar(1, 3) = P1
        For i = 1 To 3
            tar(2, i) = Nothing
            tar(3, i) = Nothing
        Next
        ip(1) = 3 : ip(2) = 0 : ip(3) = 0
        kst(1) = 82 : kst(2) = 216 : kst(3) = 350

    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

    End Sub

    Private Sub P1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles P1.Click

    End Sub
End Class
