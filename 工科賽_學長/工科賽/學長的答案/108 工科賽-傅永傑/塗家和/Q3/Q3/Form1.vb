Public Class Form1
    Dim T(4, 4) As TextBox
    Dim S(4, 4)
    Dim w = ""
    Private Class struct
        Public i As Integer
        Public i2 As Integer
        Public j As Integer
        Public num As Integer
    End Class
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim code(4, 4) As String
        For i = 1 To 4
            For j = 1 To 4
                code(i, j) = T(i, j).text
            Next
        Next
        w = ""

        While check(code)
            For j = 1 To 4
                For i = 1 To 4
                    If code(i, j) = "1" Then
                        Call Go(code, i, j)
                    End If
                Next
            Next
        End While

        If Len(w) >= 1 Then
            w = Mid(w, 1, Len(w) - 1)
        Else
            w = "1"
        End If

        L1.Text = w
        L1.Visible = True
    End Sub
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        T(1, 1) = T1 : T(1, 2) = T2 : T(1, 3) = T3 : T(1, 4) = T4
        T(2, 1) = T5 : T(2, 2) = T6 : T(2, 3) = T7 : T(2, 4) = T8
        T(3, 1) = T9 : T(3, 2) = T10 : T(3, 3) = T11 : T(3, 4) = T12
        T(4, 1) = T13 : T(4, 2) = T14 : T(4, 3) = T15 : T(4, 4) = T16
        S(1, 1) = "0000"
        S(1, 2) = "0100"
        S(1, 3) = "1100"
        S(1, 4) = "1000"
        S(2, 1) = "0001"
        S(2, 2) = "0101"
        S(2, 3) = "1101"
        S(2, 4) = "1001"
        S(3, 1) = "0011"
        S(3, 2) = "0111"
        S(3, 3) = "1111"
        S(3, 4) = "1011"
        S(4, 1) = "0010"
        S(4, 2) = "0110"
        S(4, 3) = "1110"
        S(4, 4) = "1010"
    End Sub
    Private Function check(ByVal k(,) As String)
        For i = 1 To 4
            For j = 1 To 4
                If k(i, j) = "1" Then
                    Return True
                End If
            Next
        Next
        Return False
    End Function
    Private Function whatS(ByVal a As Integer, ByVal b As Integer)
        If a > 4 Then
            a -= 4
        ElseIf a <= 0 Then
            a = 4 + a
        End If
        If b > 4 Then
            b -= 4
        ElseIf b <= 0 Then
            b = 4 + b
        End If
        Return S(a, b)
    End Function
    Private Function ok(ByVal map(,) As String, ByVal a As Integer, ByVal b As Integer)
        If a > 4 Then
            a -= 4
        ElseIf a <= 0 Then
            a = 4 + a
        End If
        If b > 4 Then
            b -= 4
        ElseIf b <= 0 Then
            b = 4 + b
        End If
        If map(a, b) = "1" Or map(a, b) = "*" Then
            Return True
        End If
        Return False
    End Function
    Private Sub cha(ByRef map(,) As String, ByVal a As Integer, ByVal b As Integer)
        If a > 4 Then
            a -= 4
        ElseIf a <= 0 Then
            a = 4 + a
        End If
        If b > 4 Then
            b -= 4
        ElseIf b <= 0 Then
            b = 4 + b
        End If
        map(a, b) = "*"
    End Sub
    Private Sub Go(ByRef code(,) As String, ByVal a As Integer, ByVal b As Integer)
        Dim str(16, 16) As struct : Dim top(16)
        For i = 0 To 16
            For j = 0 To 16
                str(i, j) = New struct
            Next
            top(i) = 0
        Next
        For i = 4 To 1 Step -1

            For i2 = 4 To 1 Step -1

                If checks(i, i2) Then
                    Dim kst As ArrayList = New ArrayList
                    For j = 1 To 4
                        Dim o As Boolean = True
                        For k1 = 0 To i - 1
                            For k2 = 0 To i2 - 1
                                Select Case j
                                    Case 1
                                        If ok(code, a + k1, b + k2) = False Then
                                            o = False
                                            Exit For
                                        End If
                                    Case 2
                                        If ok(code, a + k1, b - k2) = False Then
                                            o = False
                                            Exit For
                                        End If
                                    Case 3
                                        If ok(code, a - k1, b - k2) = False Then
                                            o = False
                                            Exit For
                                        End If
                                    Case 4
                                        If ok(code, a - k1, b + k2) = False Then
                                            o = False
                                            Exit For
                                        End If
                                End Select
                            Next
                            If o = False Then
                                Exit For
                            End If
                        Next
                        If o = True Then
                            kst.Add(j)
                        End If
                    Next
                    If kst.Count >= 1 Then
                        Dim pst As ArrayList = kst.Clone
                        For ss = 0 To kst.Count - 1
                            kst.Item(ss) = count(code, i, i2, kst.Item(ss), a, b)
                        Next
                        Dim max = kst.ToArray.Max
                        Dim order = kst.IndexOf(max)

                        top(i * i2) += 1
                        With str(i * i2, top(i * i2))
                            .i = i
                            .i2 = i2
                            .j = pst(order)
                            .num = kst(order)
                        End With

                    End If
                End If
            Next
        Next
        For i = 16 To 0 Step -1
            If top(i) <> 0 Then
                Dim max = 0, maxorder = 0
                For j = 0 To top(i)
                    If str(i, j).num > max Then
                        max = str(i, j).num
                        maxorder = j
                    End If
                Next
                Dim arr As ArrayList = New ArrayList
                For k1 = 0 To str(i, maxorder).i - 1
                    For k2 = 0 To str(i, maxorder).i2 - 1
                        Select Case str(i, maxorder).j
                            Case 1
                                cha(code, a + k1, b + k2)
                                arr.Add(whatS(a + k1, b + k2))
                            Case 2
                                cha(code, a + k1, b - k2)
                                arr.Add(whatS(a + k1, b - k2))
                            Case 3
                                cha(code, a - k1, b - k2)
                                arr.Add(whatS(a - k1, b - k2))
                            Case 4
                                cha(code, a - k1, b + k2)
                                arr.Add(whatS(a - k1, b + k2))
                        End Select
                    Next
                Next
                Call creat(arr)
                Exit Sub

            End If
        Next
    End Sub
    Private Function count(ByVal code(,) As String, ByVal x As Integer, ByVal y As Integer, ByVal j As Integer, ByVal a As Integer, ByVal b As Integer)
        Dim sum As Integer = 0
        For k1 = 0 To x - 1
            For k2 = 0 To y - 1
                Select Case j
                    Case 1
                        If is1(code, a + k1, b + k2) Then
                            sum += 1
                        End If
                    Case 2
                        If is1(code, a + k1, b - k2) Then
                            sum += 1
                        End If
                    Case 3
                        If is1(code, a - k1, b - k2) Then
                            sum += 1
                        End If
                    Case 4
                        If is1(code, a - k1, b + k2) Then
                            sum += 1
                        End If
                End Select
            Next
        Next
        Return sum
    End Function
    Private Function is1(ByVal code(,) As String, ByVal a As Integer, ByVal b As Integer)
        If a > 4 Then
            a -= 4
        ElseIf a <= 0 Then
            a = 4 + a
        End If
        If b > 4 Then
            b -= 4
        ElseIf b <= 0 Then
            b = 4 + b
        End If
        If code(a, b) = "1" Then
            Return True
        End If
        Return False
    End Function
    Private Function checks(ByVal k As Integer, ByVal k2 As Integer)
        For i = 0 To 4
            If k * k2 = 2 ^ i Then
                Return True
            End If
        Next
        Return False
    End Function
    Private Sub creat(ByVal arr As ArrayList)
        Dim k(3)
        For i = 0 To 3
            k(i) = arr.Item(0)(i)
        Next
        For i = 1 To arr.Count - 1
            For j = 0 To 3
                If k(j) <> arr.Item(i)(j) Then
                    k(j) = Nothing
                End If
            Next
        Next
        Dim rst = "CDAB"
        Dim pst = ""
        For i = 0 To 3
            If k(i) = "0" Then
                pst = pst & "|" & rst(i) & "*"
            ElseIf k(i) = "1" Then
                pst = pst & rst(i) & "*"
            End If
        Next
        Try
            w = w & Mid(pst, 1, Len(pst) - 1) & "+"
        Catch ex As Exception

        End Try
    End Sub
End Class
