Public Class Form1

    Private Sub Form1_DragDrop(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles Me.DragDrop
        Dim arr As Array = CType(e.Data.GetData("FileNameW"), Array)
        For i = 0 To arr.Length - 1
            Dim s As String = My.Computer.FileSystem.GetName(arr.GetValue(i))
            Dim o As Integer = 0
            For j = Len(s) - 1 To 0 Step -1
                If s(j) = "." Then
                    o = j
                    Exit For
                End If
            Next
            Dim s2 As String = Mid(s, o + 2)
            Try
                If s2 = "txt" Then
                    R1.Visible = True
                    Dim w = ""
                    FileOpen(1, arr.GetValue(i), OpenMode.Input)
                    While Not EOF(1)
                        w &= (LineInput(1) & vbNewLine)
                    End While
                    FileClose(1)
                    R1.Text = w
                Else
                    P1.Visible = True
                    Dim bmp As Bitmap = New Bitmap(CStr(arr.GetValue(i)))
                    P1.Image = bmp
                End If
            Catch ex As Exception
                MsgBox("請不要拖曳奇怪的檔案")
            End Try
            
        Next
    End Sub

    Private Sub Form1_DragEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles Me.DragEnter
        e.Effect = DragDropEffects.All
        R1.Visible = False
        P1.Visible = False
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
