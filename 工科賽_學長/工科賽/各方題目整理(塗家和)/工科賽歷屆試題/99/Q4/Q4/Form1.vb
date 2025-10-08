Public Class Form1
    Dim k
    Dim r1 As Boolean = True
    Dim r2 As Boolean = True
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Label3.Visible = True
        k = Val(TextBox1.Text)
        Dim Data(k, k), w
        For i = 1 To Fix(k / 2) + 1
            Dim a As Integer = ((k - 1) / 2) - i + 1
            For j = 1 To 1 + ((i - 1) * 2)
                Data(i, a + j) = "＊"
            Next
        Next
        For i = 1 To Fix(k / 2) + 1
            For j = 1 To k
                If Data(i, j) = "" Then
                    w = w & "　"
                Else
                    w = w & Data(i, j)
                End If
            Next
            w = w & vbNewLine
        Next
        Label3.Text = w
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        r1 = True
        Call draw()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        r1 = False
        Call draw()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        If r2 = False Then
            r2 = True
        Else
            r2 = False
        End If
        Call draw()
    End Sub
    Private Sub draw()
        Label7.Visible = True
        k = Val(TextBox1.Text)
        Dim Data(k, k), w2
        For i = 1 To Fix(k / 2) + 1
            Dim a As Integer = ((k - 1) / 2) - i + 1
            For j = 1 To 1 + ((i - 1) * 2)
                If r2 = False And i <> Fix(k / 2) + 1 Then
                    Data(i, a + 1) = "＊" : Data(i, a + 1 + ((i - 1) * 2)) = "＊"
                    Exit For
                Else
                    Data(i, a + j) = "＊"
                End If
            Next
        Next
        If r1 = True Then
            For i = 1 To Fix(k / 2) + 1
                For j = 1 To k
                    If Data(i, j) = "" Then
                        w2 = w2 & "　"
                    Else
                        w2 = w2 & Data(i, j)
                    End If
                Next
                w2 = w2 & vbNewLine
            Next
        Else
            For i = Fix(k / 2) + 1 To 1 Step -1
                For j = 1 To k
                    If Data(i, j) = "" Then
                        w2 = w2 & "　"
                    Else
                        w2 = w2 & Data(i, j)
                    End If
                Next
                w2 = w2 & vbNewLine
            Next
        End If
        Label7.Text = w2
        If r1 = True Then
            Label5.Text = "顯示方向：正向"
        Else
            Label5.Text = "顯示方向：正向"
        End If
        If r2 = True Then
            Label4.Visible = False
        Else
            Label4.Visible = True
            Label4.Text = "設為中空"
        End If
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged
        Label1.Text = "數值：            " & TextBox1.Text
        Label6.Text = "數值：            " & TextBox1.Text
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Label3.Visible = False
        Label7.Visible = False
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Close()
    End Sub
End Class
