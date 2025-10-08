Public Class Form1

    Private Sub TextBox1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        OFD.ShowDialog()
        TextBox1.Text = OFD.FileName
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim bmp As Bitmap
        bmp = New Bitmap(TextBox1.Text)
        Dim g As Graphics = P1.CreateGraphics
        P1.Image = bmp
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim bmp As Bitmap = New Bitmap(P1.Image)
        Dim x1, y1, x2, y2
        x1 = bmp.Width - 1 : y1 = bmp.Height - 1 : x2 = 0 : y2 = 0
        For i = 0 To bmp.Width - 1
            For j = 0 To bmp.Height - 1
                Dim r As Integer = bmp.GetPixel(i, j).R
                Dim g As Integer = bmp.GetPixel(i, j).G
                Dim b As Integer = bmp.GetPixel(i, j).B
                If (r + g + b) / 3 = 0 Then
                    If i < x1 Then
                        x1 = i
                    ElseIf i > x2 Then
                        x2 = i
                    End If
                    If j < y1 Then
                        y1 = j
                    ElseIf j > y2 Then
                        y2 = j
                    End If
                End If
            Next
        Next
        Dim p As Graphics = P1.CreateGraphics
        p.DrawLine(Pens.Red, x1, y1, x1, y2)
        p.DrawLine(Pens.Red, x1, y1, x2, y1)
        p.DrawLine(Pens.Red, x1, y2, x2, y2)
        p.DrawLine(Pens.Red, x2, y1, x2, y2)
    End Sub
End Class
