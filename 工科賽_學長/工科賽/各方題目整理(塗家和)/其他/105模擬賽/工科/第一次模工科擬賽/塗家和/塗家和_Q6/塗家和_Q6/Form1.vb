Public Class Form1
    Dim map(9, 9) As TextBox
    Dim rock()
    Dim p1, p2 As Point
    Dim check(9, 9), w
    Dim rtp(9, 9), ppp
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ppp = 0
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If ppp = 0 Then
            For i = 1 To 9
                For j = 1 To 9
                    map(i, j) = New TextBox
                    map(i, j).Width = 27 : map(i, j).Height = 22
                    map(i, j).Top = 100 + (i - 1) * 22
                    map(i, j).Left = 120 + (j - 1) * 27
                    map(i, j).TextAlign = TextBox1.TextAlign
                    Me.Controls.Add(map(i, j))
                    check(i, j) = 0
                Next
            Next
            ppp = 1
            Label2.Visible = True
            Label3.Visible = True
            Label4.Visible = True
            Label5.Visible = True
            Label6.Visible = True
            Label7.Visible = True
            Label8.Visible = True
            Label9.Visible = True
            Label10.Visible = True
            TextBox1.Visible = True
            TextBox2.Visible = True
            TextBox3.Visible = True
        Else
            For i = 1 To 9
                For j = 1 To 9
                    map(i, j).BackColor = TextBox1.BackColor
                    map(i, j).Text = ""
                Next
            Next
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim k = Val(TextBox5.Text)
        If k >= 20 And k <= 50 Then
            For i = 1 To 9
                For j = 1 To 9
                    map(i, j).BackColor = TextBox1.BackColor
                Next
            Next
            ReDim rock(k)
            For i = 1 To k
A:
                Dim x As Integer = Fix(Rnd() * 10)
                Dim y As Integer = Fix(Rnd() * 10)
                For j = 1 To i - 1
                    If (x & y = rock(j)) Or (x = 0) Or (y = 0) Then
                        GoTo A
                    End If
                Next
                If x = 0 Or y = 0 Then
                    GoTo A
                End If
                rock(i) = x & y
                map(x, y).BackColor = TextBox2.BackColor
            Next
        Else
            MsgBox("錯誤的輸入")
        End If
        
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        For i = 1 To 9
            For j = 1 To 9
                map(i, j).Text = ""
                If map(i, j).BackColor = TextBox3.BackColor Then
                    map(i, j).BackColor = TextBox1.BackColor
                End If
            Next
        Next
B:
        Dim x = Fix(Rnd() * 10)
        Dim y = Fix(Rnd() * 10)
        For i = 1 To UBound(rock)
            If x & y = rock(i) Or x = 0 Or y = 0 Then
                GoTo B
            End If
        Next
C:
        Dim x1 = Fix(Rnd() * 10)
        Dim y1 = Fix(Rnd() * 10)
        For i = 1 To UBound(rock)
            If x1 & y1 = rock(i) Or x1 = 0 Or y1 = 0 Or (x1 = x And y1 = y) Then
                GoTo C
            End If
        Next
        p1.X = x : p1.Y = y
        p2.X = x1 : p2.Y = y1
        map(x, y).Text = "S"
        map(x1, y1).Text = "T"
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim stack() As Point
        Dim ip
        ip = 1
        ReDim stack(ip)
        stack(ip).X = p1.X : stack(ip).Y = p1.Y
        Dim ans = 0
        Dim top = 1
        For i = 1 To 9
            For j = 1 To 9
                check(i, j) = 0
            Next
        Next
        check(p1.X, p1.Y) = 1
        While ip <= top
            If stack(ip).X = p2.X And stack(ip).Y = p2.Y Then
                ans = 1
                Exit While
            End If
            Try
                If map(stack(ip).X - 1, stack(ip).Y).BackColor = TextBox1.BackColor And check(stack(ip).X - 1, stack(ip).Y) = 0 Then
                    check(stack(ip).X - 1, stack(ip).Y) = 1
                    top += 1
                    ReDim Preserve stack(top)
                    stack(top).X = stack(ip).X - 1 : stack(top).Y = stack(ip).Y
                    rtp(stack(top).X, stack(top).Y) = stack(ip).X & stack(ip).Y
                End If
            Catch ex As Exception

            End Try
            Try
                If map(stack(ip).X + 1, stack(ip).Y).BackColor = TextBox1.BackColor And check(stack(ip).X + 1, stack(ip).Y) = 0 Then
                    check(stack(ip).X + 1, stack(ip).Y) = 1
                    top += 1
                    ReDim Preserve stack(top)
                    stack(top).X = stack(ip).X + 1 : stack(top).Y = stack(ip).Y
                    rtp(stack(top).X, stack(top).Y) = stack(ip).X & stack(ip).Y
                End If
            Catch ex As Exception

            End Try
            Try
                If map(stack(ip).X, stack(ip).Y - 1).BackColor = TextBox1.BackColor And check(stack(ip).X, stack(ip).Y - 1) = 0 Then
                    check(stack(ip).X, stack(ip).Y - 1) = 1
                    top += 1
                    ReDim Preserve stack(top)
                    stack(top).X = stack(ip).X : stack(top).Y = stack(ip).Y - 1
                    rtp(stack(top).X, stack(top).Y) = stack(ip).X & stack(ip).Y
                End If
            Catch ex As Exception

            End Try
            Try
                If map(stack(ip).X, stack(ip).Y + 1).BackColor = TextBox1.BackColor And check(stack(ip).X, stack(ip).Y + 1) = 0 Then
                    check(stack(ip).X, stack(ip).Y + 1) = 1
                    top += 1
                    ReDim Preserve stack(top)
                    stack(top).X = stack(ip).X : stack(top).Y = stack(ip).Y + 1
                    rtp(stack(top).X, stack(top).Y) = stack(ip).X & stack(ip).Y
                End If
            Catch ex As Exception

            End Try
            ip += 1
        End While
        If ans = 1 Then
            Call draw(p2.X, p2.Y)
            TextBox6.Text = "Yes"
        Else
            TextBox6.Text = "no"
        End If
    End Sub
    Sub draw(ByVal a As Integer, ByVal b As Integer)
        map(a, b).BackColor = TextBox3.BackColor
        Dim data = rtp(a, b)
        If a <> p1.X Or b <> p1.Y Then
            Call draw(Val(data(0)), Val(data(1)))
        End If
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Close()
    End Sub
End Class
