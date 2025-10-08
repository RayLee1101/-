Public Class Form1
    Dim tree(), ans(), ip, n, k
    Dim p() As PictureBox
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If IsNothing(p) = False Then
            For i = 0 To UBound(p)
                Me.Controls.Remove(p(i))
            Next
        End If
        n = Val(TextBox1.Text) : k = 0
        ReDim tree(2 ^ n)
        ip = 0
        ReDim ans(ip)
        tree(1) = 1
        Call creat()
        Dim r = 20
        Dim d = 75
        Dim k1 = (2 ^ (n - 1) - 1) * d + (4 * r)
        Dim k2 = d * 0.5 * n * (n - 1) / 2 + (4 * r)
        ReDim p(UBound(ans))
        p(1) = New PictureBox
        p(1).Width = k1 : p(1).Height = k2
        p(1).Top = 64 : p(1).Left = 40
        Dim gk = 0
        Me.Controls.Add(p(1))
        For i = 2 To UBound(p)
            If i Mod 5 = 0 Then
                gk += 1
                p(i) = New PictureBox
                p(i).Width = k1 : p(i).Height = k2
                p(i).Top = 64 + (gk * (k1 + 5)) : p(i).Left = 40
                p(i).Image = Nothing
            Else
                p(i) = New PictureBox
                p(i).Width = k1 : p(i).Height = k2
                p(i).Top = 64 + (gk * (k1 + 5)) : p(i).Left = p(i - 1).Left + p(i - 1).Width + 10
                p(i).Image = Nothing
            End If
            Me.Controls.Add(p(i))
        Next
        For i = 1 To UBound(p)
            Dim bmp As Bitmap = New Bitmap(Me.Width, Me.Height)
            Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp)
            Call draw(g, d, r, ans(i))
            p(i).Image = bmp
        Next
    End Sub
    Sub creat()
        If k = n - 1 Then
            ip += 1
            ReDim Preserve ans(ip)
            For i = 1 To UBound(tree)
                If tree(i) = 1 Then
                    ans(ip) &= i & " "
                End If
            Next
            ans(ip) = Trim(ans(ip))
            For i = 1 To ip - 1
                If ans(i) = ans(ip) Then
                    ans(ip) = ""
                    ip -= 1
                    ReDim Preserve ans(ip)
                    Exit For
                End If
            Next
        Else
            For i = 1 To 2 ^ (n - 1) - 1
                If tree(i) = 1 And tree(i * 2) = 0 Then
                    tree(i * 2) = 1
                    k += 1
                    Call creat()
                    k -= 1
                    tree(i * 2) = 0
                End If
                If tree(i) = 1 And tree(i * 2 + 1) = 0 Then
                    tree(i * 2 + 1) = 1
                    k += 1
                    Call creat()
                    k -= 1
                    tree(i * 2 + 1) = 0
                End If
            Next
        End If
    End Sub
    Sub draw(ByVal g As Graphics, ByVal d As Integer, ByVal r As Integer, ByVal s As String)
        Dim tr(2 ^ n - 1, 2)
        Dim kt() = Split(s, " ")
        Dim k1 = (n - 1) * 0.5 * d ' 高
        Dim k2 = (2 ^ (n - 1) - 1) * d / 2 ' 寬
        tr(1, 1) = r : tr(1, 2) = k2
        For i = 2 To UBound(tr, 1)
            If Isint(Math.Log(i, 2)) And i <> 2 Then
                k1 -= (0.5 * d)
            End If
            If i Mod 2 = 0 Then
                tr(i, 1) = tr(i / 2, 1) + k1 ' y
                tr(i, 2) = tr(i / 2, 2) - k1 ' x
            Else
                tr(i, 1) = tr(Fix(i / 2), 1) + k1 ' y
                tr(i, 2) = tr(Fix(i / 2), 2) + k1 ' x
            End If
        Next
        Dim o(2 ^ n - 1)
        For i = 0 To UBound(kt)
            o(kt(i)) = 1
            g.DrawEllipse(Pens.Black, CInt(tr(Val(kt(i)), 2)), CInt(tr(Val(kt(i)), 1)), r, r)
        Next
        For i = 1 To UBound(kt)
            If kt(i) Mod 2 = 0 Then
                g.DrawLine(Pens.Black, CInt(tr(kt(i), 2) + r / 2), CInt(tr(kt(i), 1)), CInt(tr(kt(i) / 2, 2) + r / 2), CInt(tr(kt(i) / 2, 1) + r))
            Else
                g.DrawLine(Pens.Black, CInt(tr(kt(i), 2) + r / 2), CInt(tr(kt(i), 1)), CInt(tr(Fix(kt(i) / 2), 2) + r / 2), CInt(tr(Fix(kt(i) / 2), 1) + r))
            End If
        Next
    End Sub
    Function Isint(ByVal a As Double)
        Dim Re As Boolean = False
        If Fix(a) = a Then
            Re = True
        End If
        Return Re
    End Function
End Class