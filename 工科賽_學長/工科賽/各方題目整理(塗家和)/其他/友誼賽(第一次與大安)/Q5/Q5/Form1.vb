Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        OFD.ShowDialog()
        FileOpen(1, OFD.FileName, OpenMode.Input)
        FileOpen(2, "out.txt", OpenMode.Output)

    End Sub
End Class
