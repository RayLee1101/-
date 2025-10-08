Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        If OFD.ShowDialog = DialogResult.OK Then
            FileOpen(1, OFD.FileName, OpenMode.Input)
            Dim fruit(2, 0) : Dim ip = 0
            While Not EOF(1)
                Dim r = LineInput(1)
                Dim data() = Split(r, "、")
                For i = 0 To UBound(data)
                    Dim o As Integer = 0
                    For j = 1 To ip
                        If fruit(1, j) = data(i) Then
                            o = j
                            Exit For
                        End If
                    Next
                    If o = 0 Then
                        ip += 1
                        ReDim Preserve fruit(2, ip)
                        fruit(1, ip) = data(i)
                        fruit(2, ip) = 1
                    Else
                        fruit(2, o) += 1
                    End If
                Next
            End While
            Dim ks(4) : ks(1) = 0 : ks(2) = 0 : ks(3) = 0 : ks(4) = 0
            For s = 1 To 4
                Dim ps As Integer = 0
                For s2 = 1 To ip
                    If fruit(2, s2) > ks(s) Then
                        ks(s) = fruit(2, s2)
                        ps = s2
                    End If
                Next
                ks(s) = fruit(1, ps)
                fruit(2, ps) = 0
            Next
            Dim min = 100000
            Dim os As Integer = 0
            For s = 1 To ip
                If fruit(2, s) <> 0 And fruit(2, s) < min Then
                    min = fruit(2, s)
                    os = s
                End If
            Next
            T1.Text = ks(1)
            T2.Text = ks(2)
            T3.Text = ks(3)
            T4.Text = ks(4)
            T5.Text = fruit(1, os)
        End If
    End Sub
End Class
