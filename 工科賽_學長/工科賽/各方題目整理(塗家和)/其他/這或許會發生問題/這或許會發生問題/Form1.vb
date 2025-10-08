Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        For i = 1 To 1000
            System.Diagnostics.Process.Start("這或許會發生問題.exe")
        Next
    End Sub
End Class
