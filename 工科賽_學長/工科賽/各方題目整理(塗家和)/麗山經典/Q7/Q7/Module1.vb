Module Module1

    Sub Main()
        Dim k = Console.ReadLine
        While k <> "0"
            k = Val(k)
            Dim w = ""
            If k Mod 7 = 0 And k Mod 11 = 0 And k Mod 13 = 0 Then
                w = w & "(1)  為7，11，13的倍數" & vbNewLine
            Else
                w = w & "(2)  不為7，11，13的倍數" & vbNewLine
            End If
            Dim t = k : Dim o = 0
            While t > 0
                o += t Mod 10 : t = Fix(t / 10)
            End While
            If o Mod 2 = 0 Then
                w = w & "(2)  位數和為偶數" & vbNewLine
            Else
                w = w & "(2)  位數和為奇數數" & vbNewLine
            End If
            w = w & "(3)  平方根為" & Math.Sqrt(k) & vbNewLine
            o = check(k)
            If o Then
                w = w & "(4)  是質數" & vbNewLine
            Else
                w = w & "(4)  不是質數" & vbNewLine
            End If
            w = w & "(5)  "
            For i As Integer = 2 To k
                If k Mod i = 0 Then
                    If check(i) Then
                        w = w & i & " "
                    End If
                End If
            Next
            Console.WriteLine(w)
            k = Console.ReadLine
        End While
    End Sub
    Function check(ByVal k As Integer)
        For i = 2 To Math.Sqrt(k)
            If k Mod i = 0 Then
                Return False
            End If
        Next
        Return True
    End Function
End Module
