Public Class Form1
    Dim k As Integer = 0
    Dim P(5) As PictureBox
    Dim R(5) As RadioButton
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        While k < 1 Or k > 5
            k = Fix(Rnd() * 10)
        End While
        P(1) = P1 : P(2) = P2 : P(3) = P3 : P(4) = P4 : P(5) = P5
        R(1) = R1 : R(2) = R2 : R(3) = R3 : R(4) = R4 : R(5) = R5
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If R(k).Checked = True Then
            MsgBox("恭喜你猜對了")
        Else
            MsgBox("真可惜,請再接再厲!")
        End If
        For i = 1 To 5
            P(i).Image = Nothing
        Next
        P(k).Image = New Bitmap(PictureBox6.Image)
        k = 0
        While k < 1 Or k > 5
            k = Fix(Rnd() * 10)
        End While
    End Sub
End Class
