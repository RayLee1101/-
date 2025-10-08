Public Class Form1
    Dim BT As New Bitmap(500, 380)
    Dim G As Graphics = Graphics.FromImage(BT)
    Dim P() As PX
    Structure PX
        Dim X As Integer
        Dim Y As Integer
        Dim XL As Integer
        Dim YL As Integer
    End Structure
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        'x 500
        'y 380
        Dim n As Integer = Val(TextBox1.Text)
        Dim Rand As New Random
        ReDim P(n)
        For i = 1 To n
            P(i).X = Rand.Next(25, 390)
            P(i).Y = Rand.Next(25, 350)
            P(i).XL = Rand.Next(10, 26)
            P(i).YL = Rand.Next(10, 26)
        Next
        'P(1).X = 30 : P(1).Y = 10 : P(1).XL = 20 : P(1).YL = 20
        'P(2).X = 20 : P(2).Y = 20 : P(2).XL = 20 : P(2).YL = 20
        'P(3).X = 10 : P(3).Y = 10 : P(3).XL = 20 : P(3).YL = 20
        'P(4).X = 10 : P(4).Y = 10 : P(4).XL = 20 : P(4).YL = 20

        Pic()
    End Sub
    Sub Pic()
        G.Clear(Color.White)
        For I = 1 To UBound(P)
            G.DrawRectangle(Pens.Black, P(I).X, P(I).Y, P(I).XL, P(I).YL)
        Next
        PictureBox1.Image = BT
    End Sub
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim all As Integer = 0
        For I = 1 To UBound(P)
            For J = 1 To UBound(P)
                If I <> J Then
                    Dim t As Boolean = False
                    '如果是左上角
                    If P(J).X >= P(I).X And P(J).X <= P(I).X + P(I).XL And P(J).Y >= P(I).Y And P(J).Y <= P(I).Y + P(I).YL Then
                        If P(J).Y + P(J).YL <= P(I).Y + P(I).YL And P(J).Y + P(J).YL <= P(I).Y Then
                            G.FillRectangle(Brushes.Black, P(J).X, P(J).Y, Math.Abs(P(J).X - (P(I).X + P(I).XL)), P(J).YL)
                        Else
                            G.FillRectangle(Brushes.Black, P(J).X, P(J).Y, Math.Abs(P(J).X - (P(I).X + P(I).XL)), Math.Abs(P(J).Y - (P(I).Y + P(I).YL)))
                        End If
                        t = True
                    End If
                    '右上
                    If P(J).X + P(J).XL >= P(I).X And P(J).X + P(J).XL <= P(I).X + P(I).XL And P(J).Y >= P(I).Y And P(J).Y <= P(I).Y + P(I).YL Then
                        If P(J).Y + P(J).YL <= P(I).Y + P(I).YL And P(J).Y + P(J).YL <= P(I).Y Then
                            G.FillRectangle(Brushes.Black, P(I).X, P(J).Y, Math.Abs(P(I).X - (P(J).X + P(J).XL)), P(J).YL)
                        Else
                            G.FillRectangle(Brushes.Black, P(I).X, P(J).Y, Math.Abs(P(I).X - (P(J).X + P(J).XL)), Math.Abs(P(I).Y - P(J).Y))
                        End If
                        t = True
                    End If
                    '左下
                    If P(J).X >= P(I).X And P(J).X <= P(I).X + P(I).XL And P(J).Y + P(J).YL >= P(I).Y And P(J).Y + P(J).YL <= P(I).Y + P(I).YL Then
                        If P(J).Y + P(J).YL <= P(I).Y + P(I).YL And P(J).Y + P(J).YL <= P(I).Y Then
                            G.FillRectangle(Brushes.Black, P(J).X, P(J).Y, Math.Abs(P(J).X - (P(I).X + P(I).XL)), P(J).YL)
                        Else
                            G.FillRectangle(Brushes.Black, P(J).X, P(I).Y, Math.Abs(P(J).X - (P(I).X + P(I).XL)), Math.Abs(P(I).Y - (P(J).Y + P(J).YL)))
                        End If
                        t = True
                    End If
                    '右下
                    If P(J).X + P(J).XL >= P(I).X And P(J).X + P(J).XL <= P(I).X + P(I).XL And P(J).Y + P(J).YL >= P(I).Y And P(J).Y + P(J).YL <= P(I).Y + P(I).YL Then
                        If P(J).Y + P(J).YL <= P(I).Y + P(I).YL And P(J).Y + P(J).YL <= P(I).Y Then
                            G.FillRectangle(Brushes.Black, P(I).X, P(J).Y, Math.Abs(P(I).X - (P(J).X + P(J).XL)), P(J).YL)
                        Else
                            G.FillRectangle(Brushes.Black, P(I).X, P(I).Y, Math.Abs(P(I).X - (P(J).X + P(J).XL)), Math.Abs(P(I).Y - (P(J).Y + P(J).YL)))
                        End If
                        t = True
                    End If
                    If t = True Then
                        all += 1
                    End If
                End If
            Next
        Next
        TextBox2.Text = all
        PictureBox1.Image = BT
    End Sub
End Class
