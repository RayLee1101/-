Public Class Form1
    Dim s1, s2(3, 0), ip
    Dim o As Boolean = False
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        If OFD.ShowDialog = DialogResult.OK Then
            o = True
            ReDim s2(3, 0) : ip = 0
            FileOpen(1, OFD.FileName, OpenMode.Input)
            While Not EOF(1)
                ip += 1
                ReDim Preserve s2(3, ip)
                Dim k = Split(LineInput(1), " ")
                s2(1, ip) = k(0)
                For i = 1 To UBound(k)
                    s2(2, ip) &= k(i)
                Next
            End While
            o = True
            FileClose(1)
            If o Then
                Call Ref()
            End If
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        If OFD.ShowDialog = DialogResult.OK Then
            FileOpen(1, OFD.FileName, OpenMode.Input)
            While Not EOF(1)
                s1 &= (LineInput(1) & vbNewLine)
            End While
            R1.Text = s1
            FileClose(1)
            If o Then
                Call Ref()
            End If
        End If
    End Sub

    Private Sub R1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles R1.Click
        Try
            Dim k = R1.SelectionStart
            R1.SelectionLength = 1
            While R1.SelectionBackColor = Color.Yellow
                R1.SelectionStart -= 1
            End While
            R1.SelectionStart += 1
            While R1.SelectionBackColor = Color.Yellow
                R1.SelectionLength += 1
            End While
            R1.SelectionLength -= 1
            For i = 1 To ip
                If R1.SelectedText = s2(1, i) Then
                    L1.Text = s2(1, i) & " " & s2(2, i) & " " & s2(3, i)
                    L1.Visible = True
                    Exit For
                End If
            Next
        Catch ex As Exception

        End Try
    End Sub

    Private Sub R1_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles R1.GotFocus

    End Sub

    Private Sub R1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R1.TextChanged

    End Sub
    Private Sub Ref()
        For i = 1 To ip
            For j = 1 To R1.TextLength - Len(s2(1, i))
                R1.SelectionStart = j
                R1.SelectionLength = Len(s2(1, i))
                If R1.SelectedText = s2(1, i) And check(Mid(R1.Text, j + Len(s2(1, i)) + 1, 1)) And check((Mid(R1.Text, j, 1))) Then
                    R1.SelectionBackColor = Color.Yellow
                End If
            Next
        Next
    End Sub
    Private Function check(ByVal s As Char)
        If (Asc(s) >= Asc("A") And Asc(s) <= Asc("Z")) Or (Asc(s) >= Asc("a") And Asc(s) <= Asc("z")) Then
            Return False
        End If
        Return True
    End Function
End Class
