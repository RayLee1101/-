Public Class Form1
    Dim map(8, 8) As TextBox
    Dim count(8, 8)
    Dim t, x, y
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        For i = 1 To 8
            For j = 1 To 8
                map(i, j) = New TextBox
                map(i, j).Width = 30
                map(i, j).Height = 30
                map(i, j).Top = 45 + ((i - 1) * 21)
                map(i, j).Left = 40 + ((j - 1) * 29)
                map(i, j).TextAlign = HorizontalAlignment.Center
                map(i, j).BorderStyle = BorderStyle.FixedSingle
                Me.Controls.Add(map(i, j))
            Next
        Next
        map(4, 4).Text = "Ck"
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        For i = 1 To 8
            For j = 1 To 8
                count(i, j) = 0
            Next
        Next
        t = 0
        x = 4 : y = 4
        Timer1.Start()
    End Sub
    Function check()
        Dim ans As Boolean = True
        For i = 1 To 8
            For j = 1 To 8
                If count(i, j) <= 0 Then
                    ans = False
                End If
            Next
        Next
        Return ans
    End Function
    Function mov(ByVal k As Integer, ByVal x As Integer, ByVal y As Integer)
        Dim x1 = x : Dim y1 = y
A:
        Select Case k
            Case 1
                y -= 1
            Case 2
                x += 1
                y -= 1
            Case 3
                x += 1
            Case 4
                x += 1
                y += 1
            Case 5
                y += 1
            Case 6
                x -= 1
                y += 1
            Case 7
                x -= 1
            Case 8
                x -= 1
                y -= 1
        End Select
        If x = 0 Or y = 0 Or x = 9 Or y = 9 Then
            x = x1
            y = y1
            k = (k + 1) Mod 8
            GoTo A
        End If
        count(x, y) += 1
        Return x & " " & y
    End Function

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        'Threading.Thread.Sleep(1000)
        Randomize(TimeOfDay.ToOADate)
        Dim k = 0
        While k <= 0 Or k > 8
            k = Fix(Rnd() * 10)
        End While
        Dim r() = Split(mov(k, x, y), " ")
        map(x, y).Text = ""
        x = Val(r(0)) : y = Val(r(1))
        map(x, y).Text = "CK"
        If check() = True Or t = 5000 Then
            Label3.Text = t
            Label3.Visible = True
            Timer1.Stop()
        End If
        t += 1
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        For i = 1 To 8
            For j = 1 To 8
                map(i, j).Text = count(i, j)
            Next
        Next
        Label3.Text = t
        Label3.Visible = True
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Timer1.Stop()
    End Sub
End Class
