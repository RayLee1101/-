Public Class Form1
    Dim map(40, 40) As PictureBox
    Dim snack() As Point
    Dim tp, ip, dx, dy
    Dim pts = 0
    Dim difficulty = 0
    Dim time = 50 ' ms
    Dim food As Point
    Dim auto = 0
    Dim sprr = 1
    Private Sub Form1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If pts = 0 Then
            Select Case e.KeyCode
                Case Keys.W, Keys.Up
                    If dx <> 0 And dy <> 1 Then
                        dx = 0 : dy = -1
                    End If
                Case Keys.A, Keys.Left
                    If dx <> 1 And dy <> 0 Then
                        dx = -1 : dy = 0
                    End If
                Case Keys.S, Keys.Down
                    If dx <> 0 And dy <> -1 Then
                        dx = 0 : dy = 1
                    End If
                Case Keys.D, Keys.Right
                    If dx <> -1 And dy <> 0 Then
                        dx = 1 : dy = 0
                    End If
            End Select
            pts = 1
        End If
        Me.KeyPreview = False
    End Sub

    Private Sub Form1_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyUp

    End Sub
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        For i = 1 To 40
            For j = 1 To 40
                map(i, j) = New PictureBox
                map(i, j).Width = 16 : map(i, j).Height = 16
                map(i, j).Top = (j - 1) * 15 + 5
                map(i, j).Left = (i - 1) * 15 + 5
                map(i, j).BorderStyle = BorderStyle.None
                Me.Controls.Add(map(i, j))
            Next
        Next
        ip = 1 : tp = 5 : ReDim snack(tp)
        dx = 1 : dy = 0
        snack(1).X = 15 : snack(1).Y = 20
        snack(2).X = 16 : snack(2).Y = 20
        snack(3).X = 17 : snack(3).Y = 20
        snack(4).X = 18 : snack(4).Y = 20
        snack(5).X = 19 : snack(5).Y = 20
        For i = 1 To 5
            map(snack(i).X, snack(i).Y).BackColor = Color.Black
        Next
        Dim bmp As Bitmap = New Bitmap(Me.Width, Me.Height)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp)
        g.DrawLine(Pens.Black, 4, 4, 606, 4)
        g.DrawLine(Pens.Black, 4, 4, 4, 606)
        g.DrawLine(Pens.Black, 606, 4, 606, 606)
        g.DrawLine(Pens.Black, 4, 606, 606, 606)
        Me.BackgroundImage = bmp
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        For i = 1 To sprr
            If auto Then
                If snack(tp).X = food.X Then
                    If snack(tp).Y > food.Y Then
                        dx = 0 : dy = -1
                    Else
                        dx = 0 : dy = 1
                    End If
                ElseIf snack(tp).Y = food.Y Then
                    If snack(tp).X > food.X Then
                        dx = -1 : dy = 0
                    Else
                        dx = 1 : dy = 0
                    End If
                End If
                Dim o = 0
                If die(snack(tp).X + dx, snack(tp).Y + dy) Then
                    'cha(dx, dy)
                    'If o > 4 Then
                    'Call loss()
                    'Exit While
                    'End If
                    'o += 1
                    crr(snack(tp).X, snack(tp).Y)
                End If
            End If
            tp += 1
            ReDim Preserve snack(tp)
            snack(tp).X = snack(tp - 1).X + dx
            snack(tp).Y = snack(tp - 1).Y + dy
            If difficulty = 0 Then
                If snack(tp).X > 40 Then
                    snack(tp).X = 1
                End If
                If snack(tp).Y > 40 Then
                    snack(tp).Y = 1
                End If
                If snack(tp).X < 1 Then
                    snack(tp).X = 40
                End If
                If snack(tp).Y < 1 Then
                    snack(tp).Y = 40
                End If
            End If
            Call press()
            pts = 0
            Me.KeyPreview = True
        Next
    End Sub
    Private Sub press()
        Randomize()
        If difficulty = 0 Then
            For i = ip To tp - 1
                If snack(i) = snack(tp) Then
                    Call loss()
                    Exit For
                End If
            Next
            If snack(tp) = food Then
C:
                food.X = Fix(Rnd() * 40) + 1
                food.Y = Fix(Rnd() * 40) + 1
                If check(food) = False Then
                    GoTo C
                End If
                map(food.X, food.Y).BackColor = Color.Black
                map(snack(tp).X, snack(tp).Y).BackColor = Color.Red
                map(snack(tp - 1).X, snack(tp - 1).Y).BackColor = Color.FromArgb(Val(Label2.Text), Val(Label2.Text), Val(Label2.Text))
                Label2.Text = Val(Label2.Text + 1)
            Else
                map(snack(tp).X, snack(tp).Y).BackColor = Color.Red
                map(snack(tp - 1).X, snack(tp - 1).Y).BackColor = Color.FromArgb(Val(Label2.Text), Val(Label2.Text), Val(Label2.Text))
                map(snack(ip).X, snack(ip).Y).BackColor = Color.White
                ip += 1
            End If
        ElseIf difficulty = 1 Then
            If snack(tp).X > 40 Or snack(tp).Y > 40 Or snack(tp).X < 1 Or snack(tp).Y < 1 Then
                Timer1.Stop()
                Call loss()
            Else
                For i = ip To tp - 1
                    If snack(i) = snack(tp) Then
                        Call loss()
                        Exit For
                    End If
                Next
                If snack(tp) = food Then
B:
                    food.X = Fix(Rnd() * 40) + 1
                    food.Y = Fix(Rnd() * 40) + 1
                    If check(food) = False Then
                        GoTo B
                    End If
                    map(food.X, food.Y).BackColor = Color.Black
                    map(snack(tp).X, snack(tp).Y).BackColor = Color.Red
                    map(snack(tp - 1).X, snack(tp - 1).Y).BackColor = Color.FromArgb(Val(Label2.Text), Val(Label2.Text), Val(Label2.Text))
                    Label2.Text = Val(Label2.Text + 1)
                Else
                    map(snack(tp).X, snack(tp).Y).BackColor = Color.Red
                    map(snack(tp - 1).X, snack(tp - 1).Y).BackColor = Color.FromArgb(Val(Label2.Text), Val(Label2.Text), Val(Label2.Text))
                    map(snack(ip).X, snack(ip).Y).BackColor = Color.White
                    ip += 1
                End If
            End If
        End If

    End Sub
    Private Sub loss()
        Timer1.Stop()
        Dim k = MsgBox("恭喜你輸了" & vbNewLine & "再玩一次?", MsgBoxStyle.YesNo)
        If k = MsgBoxResult.Yes Then
            Call Reset()
        End If
    End Sub
    Private Sub Reset()
        ip = 1 : tp = 5 : ReDim snack(tp)
        dx = 1 : dy = 0
        snack(1).X = 15 : snack(1).Y = 20
        snack(2).X = 16 : snack(2).Y = 20
        snack(3).X = 17 : snack(3).Y = 20
        snack(4).X = 18 : snack(4).Y = 20
        snack(5).X = 19 : snack(5).Y = 20
        For i = 1 To 40
            For j = 1 To 40
                map(i, j).BackColor = Color.White
            Next
        Next
        For i = 1 To 5
            map(snack(i).X, snack(i).Y).BackColor = Color.Black
        Next
A:
        food.X = Fix(Rnd() * 40) + 1
        food.Y = Fix(Rnd() * 40) + 1
        If check(food) = False Then
            GoTo A
        End If
        map(food.X, food.Y).BackColor = Color.Black
        Select Case C1.Text
            Case "簡單"
                difficulty = 0
            Case "困難"
                difficulty = 1
        End Select
        Select Case C2.Text
            Case "超慢"
                time = 1000
            Case "很慢"
                time = 800
            Case "慢"
                time = 500
            Case "快"
                time = 200
            Case "很快"
                time = 100
            Case "超快"
                time = 50
            Case "超速級"
                time = 20
            Case "光速級"
                time = 10
        End Select
        Label2.Text = 0
        Timer1.Interval = time
        Timer1.Start()
    End Sub
    Private Sub Form1_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseDown

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        ComboBox1.Focus()
        auto = 0
        Call Reset()
    End Sub
    Private Function check(ByVal p As Point)
        For i = ip To tp
            If p = snack(i) Then
                Return False
            End If
        Next
        Return True
    End Function

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        auto = 1
        ComboBox1.Focus()
        Call Reset()
    End Sub
    Private Function die(ByVal x As Integer, ByVal y As Integer)
        If x > 40 Then
            x = 1
        ElseIf x < 1 Then
            x = 40
        End If
        If y > 40 Then
            y = 1
        ElseIf y < 1 Then
            y = 40
        End If
        For i = ip To tp
            If snack(i).X = x And snack(i).Y = y Then
                Return True
            End If
        Next
        Return False
    End Function
    Private Sub cha(ByRef a As Integer, ByRef b As Integer)
        If a = 0 And b = -1 Then
            a = 1 : b = 0
        ElseIf a = 1 And b = 0 Then
            a = 0 : b = 1
        ElseIf a = 0 And b = 1 Then
            a = -1 : b = 0
        ElseIf a = -1 And b = 0 Then
            a = 0 : b = -1
        End If
    End Sub
    Private Sub crr(ByVal a As Integer, ByVal b As Integer)
        If a > 40 Then
            a = 1
        ElseIf a < 1 Then
            a = 40
        End If
        If b > 40 Then
            b = 1
        ElseIf b < 1 Then
            b = 40
        End If
        Dim m1, m2, m3, m4
        m1 = 0 : m2 = 0 : m3 = 0 : m4 = 0
        For i = ip To tp - 1
            If snack(i).X = a Then
                If snack(i).Y > b Then
                    If (m3 = 0 Or snack(i).Y - b < m3) Then
                        m3 = snack(i).Y - b
                        If 40 - m3 < m1 Or m1 = 0 Then
                            m1 = 40 - m3
                        End If
                    End If
                Else
                    If m1 = 0 Or b - snack(i).Y < m1 Then
                        m1 = b - snack(i).Y
                        If 40 - m1 < m3 Or m3 = 0 Then
                            m3 = 40 - m1
                        End If
                    End If
                End If
            ElseIf snack(i).Y = b Then
                If snack(i).X > a Then
                    If (m2 = 0 Or snack(i).X - a < m2) Then
                        m2 = snack(i).X - a
                        If 40 - m2 < m4 Or m4 = 0 Then
                            m4 = 40 - m2
                        End If
                    End If
                Else
                    If m4 = 0 Or a - snack(i).X < m4 Then
                        m4 = a - snack(i).X
                        If 40 - m4 < m2 Or m2 = 0 Then
                            m2 = 40 - m4
                        End If
                    End If
                End If
            End If
        Next
        For i = 40 To 1 Step -1
            If m1 = i Then
                dx = 0 : dy = -1
                Exit For
            ElseIf m2 = i Then
                dx = 1 : dy = 0
                Exit For
            ElseIf m3 = i Then
                dx = 0 : dy = 1
                Exit For
            ElseIf m4 = i Then
                dx = -1 : dy = 0
                Exit For
            End If
        Next
        If m1 = 0 Then
            dx = 0 : dy = -1
        ElseIf m2 = 0 Then
            dx = 1 : dy = 0
        ElseIf m3 = 0 Then
            dx = 0 : dy = 1
        ElseIf m4 = 0 Then
            dx = -1 : dy = 0
        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If Button3.Text = "開啟" Then
            sprr = 5
            Button3.Text = "極速運轉中"
            Button3.BackColor = Color.Red
            Button3.ForeColor = Color.Blue
        Else
            Button3.Text = "開啟"
            sprr = 1
            Button3.BackColor = Color.White
        End If
        ComboBox1.Focus()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Timer1.Enabled = Not Timer1.Enabled
        ComboBox1.Focus()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        auto = 0
        ComboBox1.Focus()
    End Sub
End Class
