Module Module1

    Sub Main()
        While 1
            Console.Write("1.基底：")
            Dim a = Val(Console.ReadLine())
            Console.Write("2.數值：")
            Dim b = Console.ReadLine()
            Dim ans, k, o : ans = 0 : o = 0
            For i = Len(b) - 1 To 0 Step -1
                If IsNumeric(b(i)) = True Then
                    k = Val(b(i))
                Else
                    k = Val(Asc(b(i)) - Asc("A") + 10)
                End If
                If k >= a Then
                    o = 1
                    Exit For
                End If
                ans += k * (a ^ (Len(b) - 1 - i))
            Next
            If o = 0 Then
                Console.WriteLine(ans)
            Else
                Console.WriteLine("輸入錯誤")
            End If
        End While
    End Sub

End Module
