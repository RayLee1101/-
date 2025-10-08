Public Class Form1
    Dim code(26), t(9)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim data = TextBox1.Text
        For i = 0 To Len(data) - 1
            code(i + 1) = data(i)
        Next
        code(Len(data) + 1) = "A"
        For i = Len(data) + 1 To 26
            While check(i) = False
                code(i) = Chr(Asc(code(i)) + 1)
            End While
            If i <= 25 Then
                code(i + 1) = Chr(Asc(code(i)) + 1)
            End If
        Next

    End Sub
    Function check(ByVal a As Integer)
        If Asc(code(a)) > Asc("Z") Then
            code(a) = "A"
        End If
        For i = 1 To a - 1
            If code(i) = code(a) Then
                Return False
            End If
        Next
        Return True
    End Function

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim ans, o, k : ans = ""
        o = False
        Dim data = TextBox2.Text
        k = 1
        While k < Len(data)
            For i = 1 To 6
                Dim g = Mid(data, k, i)
                If check2(g) <> -1 Then
                    ans = ans & check2(g)
                    k += i
                    i = 1
                End If
            Next
            If k < Len(data) Then
                o = True
                Exit While
            End If
        End While
        If o Then
            MsgBox("輸入二進制的新編碼有誤")
        Else
            Try
                Label3.Text = "解碼結果為：" & code(Val(ans))
                Label3.Visible = True
            Catch ex As Exception
                MsgBox("超出範圍")
            End Try
        End If
    End Sub
    Function check2(ByVal s As String)
        For i = 0 To 9
            If s = t(i) Then
                Return i
            End If
        Next
        Return -1
    End Function
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        t(0) = "00"
        t(1) = "01"
        t(2) = "100"
        t(3) = "101"
        t(4) = "1100"
        t(5) = "1101"
        t(6) = "11100"
        t(7) = "11101"
        t(8) = "111100"
        t(9) = "111101"
    End Sub
End Class
