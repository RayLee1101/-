Public Class Form1
    Dim tmp As Integer
    Dim Road() As L
    Dim X, Y As Integer '起始
    Dim arr(7, 7) As Boolean
    Dim BT As New Bitmap(320, 320)
    Dim G As Graphics = Graphics.FromImage(BT)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        X = Val(TextBox1.Text) : Y = Val(TextBox2.Text)
        tmp = 1
        ReDim Road(9999), arr(7, 7)
        arr(X, Y) = True
        Road(tmp).X = X : Road(tmp).Y = Y
        FS(X, Y) '走訪
        '畫圖
        Pic()
        Pic2()
    End Sub
    Sub Pic()
        G.Clear(Color.White)
        For I = 0 To 7
            For J = 0 To 7
                If I Mod 2 = 1 And J Mod 2 = 0 Then
                    G.FillRectangle(Brushes.Orange, I * 40, J * 40, 40, 40)
                End If
                If I Mod 2 = 0 And J Mod 2 = 1 Then
                    G.FillRectangle(Brushes.Orange, I * 40, J * 40, 40, 40)
                End If
            Next
        Next
        PictureBox1.Image = BT
    End Sub
    Sub Pic2()
        Dim TmpX, TmpY As Single
        Dim NewPen As New Pen(Brushes.Black)
        NewPen.Width = 3
        For i = 1 To tmp
            TmpX = Road(i).X : TmpY = Road(i).Y            
            If i Mod 2 = 1 Then
                'RED
                NewPen.Color = Color.Red
                If i <> tmp Then
                    G.DrawLine(NewPen, TmpX * 40 + 20, TmpY * 40 + 20, Road(i + 1).X * 40 + 20, Road(i + 1).Y * 40 + 20)
                End If
                G.FillEllipse(Brushes.Red, TmpX * 40 + 18, TmpY * 40 + 18, 5, 5)
            Else
                'BLUE
                NewPen.Color = Color.Blue
                If i <> tmp Then
                    G.DrawLine(NewPen, TmpX * 40 + 20, TmpY * 40 + 20, Road(i + 1).X * 40 + 20, Road(i + 1).Y * 40 + 20)
                End If
                G.FillEllipse(Brushes.Blue, TmpX * 40 + 18, TmpY * 40 + 18, 5, 5)
            End If
            G.DrawString(i, Me.Font, Brushes.Black, TmpX * 40, TmpY * 40)
        Next
    End Sub
    Function FS(ByVal tmpX As Integer, ByVal tmpY As Integer)
        If tmp = 64 Then
            Exit Function
        End If
        '下
        For i = -1 To 1 Step 2
            If Move(tmpX + i, tmpY + 2) = True Then
                FS(X, Y)
            End If
        Next
        '右
        For j = -1 To 1 Step 2
            If Move(tmpX + 2, tmpY + j) = True Then
                FS(X, Y)
            End If
        Next
        '上
        For i = -1 To 1 Step 2
            If Move(tmpX - 1, tmpY - 2) = True Then
                FS(X, Y)
            End If
        Next
        '左
        For i = -1 To 1 Step 2
            If Move(tmpX - 2, tmpY + i) = True Then
                FS(X, Y)
            End If
        Next
    End Function
    Function Move(ByVal tmpX As Integer, ByVal tmpY As Integer) As Boolean
        If tmpX <= 7 And tmpY <= 7 And tmpX >= 0 And tmpY >= 0 Then '判斷是否可走
            If arr(tmpX, tmpY) = False Then
                tmp += 1
                X = tmpX : Y = tmpY
                Road(tmp).X = X : Road(tmp).Y = Y
                arr(X, Y) = True
                Return True
            End If
        End If
        Return False
    End Function
    Structure L
        Dim X As Integer
        Dim Y As Integer
    End Structure
End Class
