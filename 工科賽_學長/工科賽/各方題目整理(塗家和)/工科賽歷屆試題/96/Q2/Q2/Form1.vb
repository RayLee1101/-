Public Class Form1
    Dim tb(5) As TextBox
    Dim rear, front As Integer
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        tb(0) = New TextBox
        tb(0).Width = 40
        tb(0).Height = 20
        tb(0).Top = 70
        tb(0).Left = 40
        Me.Controls.Add(tb(0))
        For i = 1 To 5
            tb(i) = New TextBox
            tb(i).Width = 40
            tb(i).Height = 20
            tb(i).Top = 70
            tb(i).Left = 40 + (i * 45)
            Me.Controls.Add(tb(i))
        Next
        Randomize()
        front = (Fix(Rnd() * 6) + 1) Mod 5
        rear = front + 1
        tb(front).Text = Fix(Rnd() * 1000)
        tb(rear).Text = Fix(Rnd() * 1000)
        front -= 1
        If front < 0 Then
            front = UBound(tb)
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim k = Fix(Rnd() * 1000)
        rear += 1
        If rear > UBound(tb) Then
            rear = 0
        End If
        If rear = front Then
            Dim g = UBound(tb)
            ReDim Preserve tb(g + 6)
            For i = g + 1 To g + 6
                tb(i) = New TextBox
                tb(i).Width = 40
                tb(i).Height = 20
                tb(i).Top = 70
                tb(i).Left = 40 + tb(i - 1).Left
                Me.Controls.Add(tb(i))
            Next
            For i = front To g
                tb(i + 6).Text = tb(i).Text
                tb(i).Text = ""
            Next
            front += 6
            tb(rear).Text = k
            TextBox1.Text = "Add " & k
        Else
            tb(rear).Text = k
            TextBox1.Text = "Add " & k
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        front += 1
        If front > UBound(tb) Then
            front = 0
        End If
        If front = rear + 1 Then
            front -= 1
            TextBox1.Text = "Queue is empty"
        Else
            TextBox1.Text = "Remove " & tb(front).Text
            tb(front).Text = ""
        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Close()
    End Sub
End Class
