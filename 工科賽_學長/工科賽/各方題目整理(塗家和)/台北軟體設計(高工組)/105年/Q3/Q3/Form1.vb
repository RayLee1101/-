Public Class Form1
    Dim bmp As Bitmap
    Dim code As String = "hello world"
    Private Sub Form1_DragEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles Me.DragEnter
        e.Effect = DragDropEffects.All
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.AllowDrop = True
    End Sub

    Private Sub Form1_DragDrop(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles MyBase.DragDrop
        L1.Text = "搜尋中..."
        Dim DragFilePath As String = CType(e.Data.GetData("FileNameW"), Array).GetValue(0)
        Try
            bmp = New Bitmap(DragFilePath)
            Dim nbmp As Bitmap = New Bitmap(P1.Width, P1.Height)
            Dim g As Graphics = System.Drawing.Graphics.FromImage(nbmp)
            g.DrawImage(bmp, 0, 0, P1.Width, P1.Height)
            P1.Image = nbmp
            P1.Refresh()
            For i = 0 To bmp.Width - 1
                For j = 0 To bmp.Height - 1
                    Dim p As Point = New Point(i, j)
                    If GoR(p) = code Then
                        L1.Text = "找到神秘字串" & vbNewLine & "hello world"
                        Exit Sub
                    End If
                    If GoG(p) = code Then
                        L1.Text = "找到神秘字串" & vbNewLine & "hello world"
                        Exit Sub
                    End If
                    If GoB(p) = code Then
                        L1.Text = "找到神秘字串" & vbNewLine & "hello world"
                        Exit Sub
                    End If
                Next
            Next
            L1.Text = "未找到神秘字串"
        Catch ex As Exception
            MsgBox("這並不是圖片")
            L1.Text = "正在等待圖片..."
        End Try
    End Sub
    Private Function cha1(ByVal k As Integer)
        Return k Mod 2
    End Function
    Private Function check(ByVal k As String)
        Dim o As Integer = 0
        For i = Len(k) - 1 To 0 Step -1
            o += (Val(k(i)) * (2 ^ (Len(k) - 1 - i)))
        Next
        Return Chr(o)
    End Function
    Private Function GoR(ByVal p As Point)
        Dim k = ""
        Dim str = ""
        Dim ost As Boolean = False
        For i = 0 To bmp.Width - 1
            For j = 0 To bmp.Height - 1
                If ost = False Then
                    i = p.X : j = p.Y
                    ost = True
                End If
                k = k & cha1(bmp.GetPixel(i, j).R)
                If Len(k) = 8 Then
                    str &= check(k)
                    k = ""
                End If
                If Len(str) = Len(code) Then
                    Exit For
                End If
            Next
            If Len(str) = Len(code) Then
                Exit For
            End If
        Next
        Return str
    End Function
    Private Function GoG(ByVal p As Point)
        Dim k = ""
        Dim str = ""
        Dim ost As Boolean = False
        For i = 0 To bmp.Width - 1
            For j = 0 To bmp.Height - 1
                If ost = False Then
                    i = p.X : j = p.Y
                    ost = True
                End If
                k = k & cha1(bmp.GetPixel(i, j).G)
                If Len(k) = 8 Then
                    str &= check(k)
                    k = ""
                End If
                If Len(str) = Len(code) Then
                    Exit For
                End If
            Next
            If Len(str) = Len(code) Then
                Exit For
            End If
        Next
        Return str
    End Function
    Private Function GoB(ByVal p As Point)
        Dim k = ""
        Dim str = ""
        Dim ost As Boolean = False
        For i = 0 To bmp.Width - 1
            For j = 0 To bmp.Height - 1
                If ost = False Then
                    i = p.X : j = p.Y
                    ost = True
                End If
                k = k & cha1(bmp.GetPixel(i, j).B)
                If Len(k) = 8 Then
                    str &= check(k)
                    k = ""
                End If
                If Len(str) = Len(code) Then
                    Exit For
                End If
            Next
            If Len(str) = Len(code) Then
                Exit For
            End If
        Next
        Return str
    End Function
End Class
