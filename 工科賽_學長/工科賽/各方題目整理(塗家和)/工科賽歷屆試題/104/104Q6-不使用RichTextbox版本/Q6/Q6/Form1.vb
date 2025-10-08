Public Class Form1
    Dim Data, Data2, kt()
    Private Sub RichTextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        OpenFileDialog1.ShowDialog()
        Try
            Dim fn = OpenFileDialog1.FileName
            FileOpen(1, fn, OpenMode.Input)
            Dim ip = 0 : Dim k(300)
            While Not EOF(1)
                ip += 1
                k(ip) = LineInput(1)
            End While
            Dim w
            ReDim kt(ip)
            For i = 1 To ip
                Data &= k(i) & " "
                Data2 &= k(i)
                w = w & k(i) & vbNewLine
            Next
            Dim g As Graphics = PictureBox1.CreateGraphics
            g.Clear(Color.White)
            Dim x = 0 : Dim y = 0
            For i = 0 To Len(Data) - 1
                g.DrawString(Data(i), Label1.Font, Brushes.Black, x, y)
                If Data(i) = " " Then
                    x = 0 : y += 18
                Else
                    x += 18
                End If
            Next
        Catch ex As Exception

        End Try

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim bs(), s, ip
        ip = 0
        s = TextBox1.Text
        ReDim bs(ip)
        For i = 1 To Len(Data2) - Len(s)
            Dim sc = Mid(Data2, i, Len(s))
            If sc = s Then
                ip += 1
                ReDim Preserve bs(ip)
                bs(ip) = i - 1
            End If
        Next
        ip = 1
        For i = 0 To Len(Data) - 1
            If Data(i) = " " Then
                kt(ip) = i
                ip += 1
            End If
        Next
        For i = 1 To UBound(bs)
            For j = 1 To UBound(kt)
                If bs(i) < kt(j) Then
                    bs(i) += (j - 1)
                    Exit For
                End If
            Next
        Next
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.Clear(Color.White)
        ip = 1
        Dim x = 0 : Dim y = 0
        For i = 0 To Len(Data) - 1
            If i = bs(ip) Then
                g.DrawString(s, Label1.Font, Brushes.Red, x, y)
                x += (18 * (Len(s)))
                i += Len(s) - 1
                ip += 1
                If ip > UBound(bs) Then
                    ip -= 1
                End If
            Else
                g.DrawString(Data(i), Label1.Font, Brushes.Black, x, y)
                If Data(i) = " " Then
                    x = 0 : y += 18
                Else
                    x += 18
                End If
            End If
        Next
    End Sub
End Class
