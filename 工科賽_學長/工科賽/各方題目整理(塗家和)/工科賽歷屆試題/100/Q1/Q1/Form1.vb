Public Class Form1

    Private Sub RadioButton4_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R3.CheckedChanged

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim n = Val(T1.Text)
        Dim p As New Pen(Brushes.Black)
        If R1.Checked = True Then
            p.Color = Color.Blue
        ElseIf R2.Checked = True Then
            p.Color = Color.Green
        ElseIf R3.Checked = True Then
            p.Color = Color.Red
        Else
            p.Color = Color.Black
        End If
        Dim x = CInt(PictureBox1.Width / 2) : Dim y = CInt(PictureBox1.Height / 2)
        Dim r = 100
        Dim poi(0) As Point
        For i = 0 To n - 1
            ReDim Preserve poi(i)
            poi(i).X = r * Math.Cos(Math.PI * 2 / n * (i + 1)) + x
            poi(i).Y = y - r * Math.Sin(Math.PI * 2 / n * (i + 1))
        Next
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.Clear(Color.White)
        For i = 0 To UBound(poi)
            For j = 0 To UBound(poi)
                g.DrawLine(p, poi(i), poi(j))
            Next
        Next
    End Sub
End Class
