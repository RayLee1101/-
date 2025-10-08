Public Class Form1
    Dim bmp As Bitmap
    Dim k(,)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        OFD.ShowDialog()
        bmp = New Bitmap(OFD.FileName)
        ReDim k(bmp.Width - 1, bmp.Height - 1)
        Dim w
        For i = 0 To UBound(k, 1)
            For j = 0 To UBound(k, 2)
                Dim r As Integer = bmp.GetPixel(i, j).R
                Dim g As Integer = bmp.GetPixel(i, j).G
                Dim b As Integer = bmp.GetPixel(i, j).B
                k(i, j) = Fix((r + g + b) / 3)
                w = w & k(i, j) & StrDup(5 - Len(Str(k(i, j))), "_")
            Next
            w = w & vbNewLine
        Next
        TextBox1.Text = OFD.FileName
        TextBox2.Text = w
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim p
        For i = 0 To UBound(k, 1)
            For j = 0 To UBound(k, 2)
                If k(i, j) > 128 Then
                    p = k(i, j) - 255
                    k(i, j) = 255
                Else
                    p = k(i, j)
                    k(i, j) = 0
                End If
                Try
                    k(i + 1, j) += p * 6 / 5
                Catch ex As Exception

                End Try
                Try
                    k(i + 1, j - 1) += p * 3 / 16
                Catch ex As Exception

                End Try
                Try
                    k(i + 1, j + 1) += p / 16
                Catch ex As Exception

                End Try
                Try
                    k(i + 1, j) += p * 7 / 16
                Catch ex As Exception

                End Try
            Next
        Next
        Dim w
        For i = 0 To UBound(k, 1)
            For j = 0 To UBound(k, 2)
                w = w & k(i, j) & StrDup(5 - Len(Str(k(i, j))), "_")
            Next
            w = w & vbNewLine
        Next
        TextBox3.Text = w
    End Sub
End Class
