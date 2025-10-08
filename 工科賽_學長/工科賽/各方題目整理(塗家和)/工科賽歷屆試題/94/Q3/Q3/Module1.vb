Module Module1
    Dim map(7, 7), hx, hy
    Sub Main()
        Console.Write("馬的位置與一些障礙物：")
        Dim k = Console.ReadLine
        Dim data() = Split(k, " ")
        hx = Val(data(1)) - 1 : hy = Val(data(0)) - 1
        For i = 2 To UBound(data) Step 2
            map(Val(data(i + 1)) - 1, Val(data(i)) - 1) = 1
        Next
        While 1
            Console.Write("輸入移動數字鍵：")
            Dim a = Val(Console.ReadLine)
            If a < 0 Or a > 7 Then
                Exit While
            End If
            Select Case a
                Case 0
                    Call key0()
                Case 1
                    Call key1()
                Case 2
                    Call key2()
                Case 3
                    Call key3()
                Case 4
                    Call key4()
                Case 5
                    Call key5()
                Case 6
                    Call key6()
                Case 7
                    Call key7()
            End Select
            Console.WriteLine("馬移動至新位置" & hy + 1 & " " & hx + 1)
        End While
    End Sub
    Sub key0()
        Try
            If map(hx + 1, hy) = 0 Then
                hx = hx + 2
                hy = hy + 1
                map(hx, hy) = 0
            End If
        Catch ex As Exception

        End Try
    End Sub
    Sub key1()
        Try
            If map(hx + 1, hy) = 0 Then
                hx = hx + 2
                hy = hy - 1
                map(hx, hy) = 0
            End If
        Catch ex As Exception

        End Try
    End Sub
    Sub key2()
        Try
            If map(hx, hy - 1) = 0 Then
                hx = hx + 1
                hy = hy - 2
                map(hx, hy) = 0
            End If
        Catch ex As Exception

        End Try
    End Sub
    Sub key3()
        Try
            If map(hx, hy - 1) = 0 Then
                hx = hx - 1
                hy = hy - 2
                map(hx, hy) = 0
            End If
        Catch ex As Exception

        End Try
    End Sub
    Sub key4()
        Try
            If map(hx - 1, hy) = 0 Then
                hx = hx - 2
                hy = hy - 1
                map(hx, hy) = 0
            End If
        Catch ex As Exception

        End Try
    End Sub
    Sub key5()
        Try
            If map(hx - 1, hy) = 0 Then
                hx = hx - 2
                hy = hy + 1
                map(hx, hy) = 0
            End If
        Catch ex As Exception

        End Try
    End Sub
    Sub key6()
        Try
            If map(hx, hy + 1) = 0 Then
                hx = hx - 1
                hy = hy + 2
                map(hx, hy) = 0
            End If
        Catch ex As Exception

        End Try
    End Sub
    Sub key7()
        Try
            If map(hx, hy + 1) = 0 Then
                hx = hx + 1
                hy = hy + 2
                map(hx, hy) = 0
            End If
        Catch ex As Exception

        End Try
    End Sub

End Module
