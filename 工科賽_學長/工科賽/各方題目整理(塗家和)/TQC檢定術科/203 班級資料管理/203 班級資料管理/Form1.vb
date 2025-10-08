Imports System.IO
Public Class Form1
    Dim filename As String
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim FBD As FolderBrowserDialog = New FolderBrowserDialog
        FBD.ShowDialog()
        T1.Text = FBD.SelectedPath
        lvList(FBD.SelectedPath)
    End Sub
    Sub lvList(ByVal dir As String)
        ListView1.Items.Clear()
        filename = dir & "\"
        Try
            Dim k = My.Computer.FileSystem.GetFiles(filename, FileIO.SearchOption.SearchTopLevelOnly, "*.dat")
            ListView1.LargeImageList = ImageList1
            For Each fn In k
                ListView1.Items.Add(My.Computer.FileSystem.GetName(fn), 0)
            Next
        Catch ex As Exception

        End Try
    End Sub
    Public Sub Refre()
        lvList(filename)
    End Sub
    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Call Refre()
    End Sub

    Private Sub Btn_01_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_01.Click
        If ListView1.SelectedItems.Count <> 0 Then
            Dim k As String = ListView1.SelectedItems(0).ToString : k = Mid(k, 16, Len(k) - 16)
            FileOpen(1, filename & k, OpenMode.Input)
            Dim data(5, 2), ip : ip = 1 : Dim w = ""
            While Not EOF(1)
                Dim r() = Split(LineInput(1), "	")
                data(ip, 1) = r(0) : data(ip, 2) = r(1)
                w &= data(ip, 2) & " "
                ip += 1
            End While
            FileClose(1)
            Form2.T1.Text = w & k & " " & filename
            Form2.Show()
        Else
            MsgBox("請先選擇資料檔")
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If T1.Text <> "" Then
            Form2.T1.Text = "      " & filename
            Form2.Show()
        Else
            MsgBox("請先選擇資料夾", , "操作錯誤")
        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If ListView1.SelectedItems.Count <> 0 Then
            Dim k As String = ListView1.SelectedItems(0).ToString : k = Mid(k, 16, Len(k) - 16)
            File.Delete(filename & k)
        Else
            MsgBox("請先選擇資料檔")
        End If
        Call Refre()
    End Sub
End Class
