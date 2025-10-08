Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim k(6)
        Dim g As Boolean = True
        k(1) = Val(T1.Text) : k(2) = Val(T2.Text) : k(3) = Val(T3.Text) : k(4) = Val(T4.Text) : k(5) = Val(T5.Text) : k(6) = Val(T6.Text)
        For i = 1 To 6
            If k(i) > 20 Or k(i) < -20 Then
                g = False
                Exit For
            End If
        Next
        If g Then
            Dim a, b, c, d
            b = (k(1) + k(2) - k(6)) / 2
            a = k(2) - b
            c = k(1) - b
            d = k(5) - b
            Dim o As Boolean = True
            If a + b <> k(2) Or a + c <> k(6) Or b + c <> k(1) Or c + d <> k(3) Or a + d <> k(4) Or b + d <> k(5) Then
                o = False
            End If
            If o Then
                L1.Text = a
                L2.Text = b
                L3.Text = c
                L4.Text = d
                L5.Visible = False
            Else
                L1.Text = "a"
                L2.Text = "b"
                L3.Text = "c"
                L4.Text = "d"
                L5.Text = "無解"
                L5.Visible = True
            End If
        Else
            L1.Text = "a"
            L2.Text = "b"
            L3.Text = "c"
            L4.Text = "d"
            L5.Text = "數値超過範圍"
            L5.Visible = True
        End If
        
    End Sub
End Class
