Public Class Form1
    Dim ks(4, 0), s(), data, g
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        data = TextBox1.Text
        Dim ip
        ip = 0
        g = False
        For i = 0 To Len(data) - 1
            If data(i) = " " Then
                ip += 1
                ReDim Preserve s(ip)
                s(ip) = i + 1
            End If
        Next
        ReDim ks(4, ip)
        For i = 1 To ip
            ks(1, i) = False
            ks(2, i) = False
            ks(3, i) = False
            ks(4, i) = False
        Next
        Call creat(1)
        If g = False Then
            Label3.Visible = True
            Label3.Text = "NO EXPRESSION"
        End If
    End Sub
    Function check(ByVal p As String)
        Try
            Dim k = CreateObject("ScriptControl")
            k.language = "VBScript"
            If k.Eval(p) = Val(TextBox2.Text) Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function
    Sub creat(ByVal a As Integer)
        If a = UBound(ks, 2) + 1 Then
            Dim o = check(data)
            If o Then
                g = True
                Label3.Visible = True
                Label3.Text = "運算式結果：" & data & "=" & TextBox2.Text
            End If
        End If
        For i = a To UBound(ks, 2)
            If ks(1, i) = False Then
                data = Mid(data, 1, s(i) - 1) & "+" & Mid(data, s(i) + 1, Len(data) - s(i) + 1)
                Call creat(i + 1)
            End If
            If ks(2, i) = False Then
                data = Mid(data, 1, s(i) - 1) & "-" & Mid(data, s(i) + 1, Len(data) - s(i) + 1)
                Call creat(i + 1)
            End If
            If ks(3, i) = False Then
                data = Mid(data, 1, s(i) - 1) & "*" & Mid(data, s(i) + 1, Len(data) - s(i) + 1)
                Call creat(i + 1)
            End If
            If ks(4, i) = False Then
                data = Mid(data, 1, s(i) - 1) & "/" & Mid(data, s(i) + 1, Len(data) - s(i) + 1)
                Call creat(i + 1)
            End If
        Next
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
