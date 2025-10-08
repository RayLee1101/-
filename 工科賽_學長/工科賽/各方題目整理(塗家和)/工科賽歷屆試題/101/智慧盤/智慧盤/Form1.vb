Public Class Form1
    ' 本題應使用BFS而非DFS 一開始寫成DFS硬是把它修成了BFS 也加了深度限制(50步)  應該會是最佳解
    Dim dn, da As sta
    Dim n() As sta
    Dim ip As Integer
    Dim ans As Integer = 0
    Dim obt(3, 3) As TextBox
    Dim gs As Integer = 1
    Dim rt As Integer = 1
    Dim osre = 1
    Private Class sta
        Public d(3, 3) As Integer
        Public x, y
        Public Function up()
            If x > 1 Then
                Dim k = d(x - 1, y)
                d(x - 1, y) = d(x, y)
                d(x, y) = k
                x -= 1
                Return True
            Else
                Return False
            End If
        End Function
        Public Function Down()
            If x < 3 Then
                Dim k = d(x + 1, y)
                d(x + 1, y) = d(x, y)
                d(x, y) = k
                x += 1
                Return True
            Else
                Return False
            End If
        End Function
        Public Function Left()
            If y > 1 Then
                Dim k = d(x, y - 1)
                d(x, y - 1) = d(x, y)
                d(x, y) = k
                y -= 1
                Return True
            Else
                Return False
            End If
        End Function
        Public Function Right()
            If y < 3 Then
                Dim k = d(x, y + 1)
                d(x, y + 1) = d(x, y)
                d(x, y) = k
                y += 1
                Return True
            Else
                Return False
            End If
        End Function
        Public Sub Ref()
            For i = 1 To 3
                For j = 1 To 3
                    If d(i, j) = 0 Then
                        x = i : y = j
                    End If
                Next
            Next
        End Sub
        Public Function res(ByVal a As sta)
            For i = 1 To 3
                For j = 1 To 3
                    If MyClass.d(i, j) <> a.d(i, j) Then
                        Return False
                    End If
                Next
            Next
            Return True
        End Function
        Public Sub New(Optional ByVal a As sta = Nothing)
            If Not (a Is Nothing) Then
                For i = 1 To 3
                    For j = 1 To 3
                        MyClass.d(i, j) = a.d(i, j)
                    Next
                Next
                x = a.x : y = a.y
            Else
                For i = 1 To 3
                    For j = 1 To 3
                        MyClass.d(i, j) = Nothing
                    Next
                Next
            End If
        End Sub
    End Class
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        dn = New sta
        da = New sta
        obt(1, 1) = T1 : obt(1, 2) = T2 : obt(1, 3) = T3
        obt(2, 1) = T4 : obt(2, 2) = T5 : obt(2, 3) = T6
        obt(3, 1) = T7 : obt(3, 2) = T8 : obt(3, 3) = T9
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Call up()
        ip = 1 : gs = 0 : ans = 0 : osre = 1
        ReDim n(ip) : n(ip) = New sta(dn)
        While ans = 0 And osre < 50
            Call go(n(ip).x, n(ip).y)
            osre += 1
        End While
        If ans - 1 < 0 Then
            T19.Text = "無解"
        Else
            T19.Text = ans - 1
        End If
    End Sub
    Private Sub up()
        dn.d(1, 1) = Val(T1.Text) : dn.d(1, 2) = Val(T2.Text) : dn.d(1, 3) = Val(T3.Text)
        dn.d(2, 1) = Val(T4.Text) : dn.d(2, 2) = Val(T5.Text) : dn.d(2, 3) = Val(T6.Text)
        dn.d(3, 1) = Val(T7.Text) : dn.d(3, 2) = Val(T8.Text) : dn.d(3, 3) = Val(T9.Text)
        da.d(1, 1) = Val(T10.Text) : da.d(1, 2) = Val(T11.Text) : da.d(1, 3) = Val(T12.Text)
        da.d(2, 1) = Val(T13.Text) : da.d(2, 2) = Val(T14.Text) : da.d(2, 3) = Val(T15.Text)
        da.d(3, 1) = Val(T16.Text) : da.d(3, 2) = Val(T17.Text) : da.d(3, 3) = Val(T18.Text)
        dn.Ref() : da.Ref() : ans = 0
    End Sub
    Private Sub go(ByVal x As Integer, ByVal y As Integer)
        If check(n(ip)) Then
            ans = ip
            If gs = 1 Then
                rt = 1
                Timer1.Start()
            End If
        ElseIf ans = 0 And ip < osre Then
            If dn.up() And ans = 0 Then
                ip += 1
                ReDim Preserve n(ip)
                n(ip) = New sta(dn)
                If die(dn) = False Then
                    Call go(n(ip).x, n(ip).y)
                End If
                If ans = 0 Then
                    dn.Down()
                    ip -= 1
                    ReDim Preserve n(ip)
                End If
            End If
            If dn.Down() And ans = 0 Then
                ip += 1
                ReDim Preserve n(ip)
                n(ip) = New sta(dn)
                If die(dn) = False Then
                    Call go(n(ip).x, n(ip).y)
                End If
                If ans = 0 Then
                    dn.up()
                    ip -= 1
                    ReDim Preserve n(ip)
                End If
            End If
            If dn.Right() And ans = 0 Then
                ip += 1
                ReDim Preserve n(ip)
                n(ip) = New sta(dn)
                If die(dn) = False Then
                    Call go(n(ip).x, n(ip).y)
                End If
                If ans = 0 Then
                    dn.Left()
                    ip -= 1
                    ReDim Preserve n(ip)
                End If
            End If

            If dn.Left() And ans = 0 Then
                ip += 1
                ReDim Preserve n(ip)
                n(ip) = New sta(dn)
                If die(dn) = False Then
                    Call go(n(ip).x, n(ip).y)
                End If
                If ans = 0 Then
                    dn.Right()
                    ip -= 1
                    ReDim Preserve n(ip)
                End If
            End If
        End If
    End Sub
    Private Function check(ByVal a As sta)
        If a.res(da) Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Function die(ByVal a As sta)
        For i = 1 To ip - 1
            If n(i).res(a) Then
                Return True
            End If
        Next
        Return False
    End Function

    Public Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Call up()
        ip = 1 : gs = 1 : ans = 0
        ReDim n(ip) : n(ip) = New sta(dn)
        While ans = 0 And osre < 50
            Call go(n(ip).x, n(ip).y)
            osre += 1
        End While
        If ans - 1 < 0 Then
            T19.Text = "無解"
        Else
            T19.Text = ans - 1
            Timer1.Start()
        End If
    End Sub
    Private Sub press(ByVal a As sta)
        For i = 1 To 3
            For j = 1 To 3
                If a.d(i, j) = 0 Then
                    obt(i, j).Text = ""
                Else
                    obt(i, j).Text = a.d(i, j)
                End If
            Next
        Next
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Call press(n(rt))
        rt += 1
        If rt > ip Then
            Timer1.Stop()
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim k = Fix(Rnd() * 10)
        For i = 1 To 3
            For j = 1 To 3
                If k > 8 Then
                    k = 0
                End If
                If k = 0 Then
                    obt(i, j).Text = ""
                Else
                    obt(i, j).Text = k
                End If
                k += 1
            Next
        Next
    End Sub
End Class
