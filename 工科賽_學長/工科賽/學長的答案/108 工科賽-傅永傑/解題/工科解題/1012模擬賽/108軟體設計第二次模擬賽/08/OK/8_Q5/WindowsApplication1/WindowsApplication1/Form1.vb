Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        '前轉 中 後
        TextBox2.Text = Conver3(TextBox1.Text)
        TextBox3.Text = Conver2(Conver3(TextBox1.Text))
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        '中轉 前 後
        TextBox1.Text = Conver1(TextBox2.Text)
        TextBox3.Text = Conver2(TextBox2.Text)
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        '後轉 前 中
        TextBox1.Text = Conver1(Conver4(TextBox3.Text))
        TextBox2.Text = Conver4(TextBox3.Text)
    End Sub

    Function Conver1(ByVal Text As String) As String
        '中轉前
        Dim Stack As New Stack
        Dim Ans As String = ""
        For i = Len(Text) To 1 Step -1
            If P(Mid(Text, i, 1)) = -1 Then '如果是數字則輸出
                Ans = Mid(Text, i, 1) & Ans
            Else
                '如果是括號
                If Mid(Text, i, 1) = ")" Then
                    Stack.Push(")")
                ElseIf Mid(Text, i, 1) = "(" Then
                    '將所有東西拉出來直到拉到(
                    Do Until Stack.Peek = ")"
                        Ans = Stack.Pop & Ans
                        If Stack.Count = 0 Then
                            Exit Do
                        End If
                    Loop
                    Stack.Pop()
                Else
                    If Stack.Count <> 0 Then 'stack如果有東西
                        If P(Mid(Text, i, 1)) <= P(Stack.Peek) Then '如果推進去的東西比頂端的小 則把頂端拉出來
                            Do Until P(Stack.Peek) <= P(Mid(Text, i, 1))
                                Ans = Stack.Pop & Ans
                                If Stack.Count = 0 Then
                                    Exit Do
                                End If
                            Loop
                        End If
                    End If
                    Stack.Push(Mid(Text, i, 1))
                End If
            End If
        Next
        Do Until Stack.Count = 0
            Ans = Stack.Pop & Ans
        Loop
        Return Ans
    End Function
    Function Conver2(ByVal Text As String) As String
        '中轉後
        Dim Stack As New Stack
        Dim Ans As String = ""
        For i = 1 To Len(Text)
            If P(Mid(Text, i, 1)) = -1 Then '如果是數字則輸出
                Ans &= Mid(Text, i, 1)
            Else
                '如果是括號
                If Mid(Text, i, 1) = "(" Then
                    Stack.Push("(")
                ElseIf Mid(Text, i, 1) = ")" Then
                    '將所有東西拉出來直到拉到(
                    Do Until Stack.Peek = "("
                        Ans &= Stack.Pop
                        If Stack.Count = 0 Then
                            Exit Do
                        End If
                    Loop
                    Stack.Pop()
                Else
                    If Stack.Count <> 0 Then
                        If P(Mid(Text, i, 1)) <= P(Stack.Peek) Then '如果推進去的東西比頂端的小 則把頂端拉出來
                            Do Until P(Stack.Peek) < P(Mid(Text, i, 1))
                                Ans &= Stack.Pop
                                If Stack.Count = 0 Then
                                    Exit Do
                                End If
                            Loop
                        End If
                    End If
                    Stack.Push(Mid(Text, i, 1))
                End If
            End If
        Next
        Do Until Stack.Count = 0
            Ans &= Stack.Pop
        Loop
        Return Ans
    End Function
    Function Conver3(ByVal Text As String) As String
        '前轉中
        Dim Stack As New Stack
        Dim Ans As String = ""
        For i = 1 To Len(Text)
            If P(Mid(Text, i, 1)) = -1 Then '如果是數字則輸出
                Ans &= Mid(Text, i, 1)
                If Stack.Count <> 0 Then
                    Ans &= Stack.Pop
                End If
            Else
                '如果是括號
                If Mid(Text, i, 1) = "(" Then
                    Stack.Push("(")
                ElseIf Mid(Text, i, 1) = ")" Then
                    '將所有東西拉出來直到拉到(
                    Do Until Stack.Peek = "("
                        Ans &= Stack.Pop
                        If Stack.Count = 0 Then
                            Exit Do
                        End If
                    Loop
                    Stack.Pop()
                Else
                    If Stack.Count <> 0 Then
                        If P(Mid(Text, i, 1)) < P(Stack.Peek) Then '如果推進去的東西比頂端的小 則把頂端拉出來
                            Do Until P(Stack.Peek) < P(Mid(Text, i, 1))
                                Ans &= Stack.Pop
                                If Stack.Count = 0 Then
                                    Exit Do
                                End If
                            Loop
                        End If
                    End If
                    Stack.Push(Mid(Text, i, 1))
                End If
            End If
        Next
        Do Until Stack.Count = 0
            Ans &= Stack.Pop
        Loop
        Return Ans
    End Function
    Function Conver4(ByVal Text As String) As String
        '後轉中
        Dim Stack As New Stack
        Dim Ans As String = ""
        For i = Len(Text) To 1 Step -1
            If P(Mid(Text, i, 1)) = -1 Then '如果是數字則輸出
                Ans = Mid(Text, i, 1) & Ans
                If Stack.Count <> 0 Then
                    Ans = Stack.Pop & Ans
                End If
            Else
                '如果是括號
                If Mid(Text, i, 1) = "(" Then
                    Stack.Push("(")
                ElseIf Mid(Text, i, 1) = ")" Then
                    '將所有東西拉出來直到拉到(
                    Do Until Stack.Peek = "("
                        Ans = Stack.Pop & Ans
                        If Stack.Count = 0 Then
                            Exit Do
                        End If
                    Loop
                    Stack.Pop()
                Else
                    If Stack.Count <> 0 Then
                        If P(Mid(Text, i, 1)) < P(Stack.Peek) Then '如果推進去的東西比頂端的小 則把頂端拉出來
                            Do Until P(Stack.Peek) < P(Mid(Text, i, 1))
                                Ans = Stack.Pop & Ans
                                If Stack.Count = 0 Then
                                    Exit Do
                                End If
                            Loop
                        End If
                    End If
                    Stack.Push(Mid(Text, i, 1))
                End If
            End If
        Next
        Do Until Stack.Count = 0
            Ans = Stack.Pop & Ans
        Loop
        Return Ans
    End Function
    Function P(ByVal Text As String) As Integer
        If Text = "(" Or Text = ")" Then
            Return 0
        ElseIf Text = "+" Or Text = "-" Then
            Return 1
        ElseIf Text = "/" Or Text = "*" Then
            Return 2
        Else
            Return -1
        End If
    End Function
End Class
