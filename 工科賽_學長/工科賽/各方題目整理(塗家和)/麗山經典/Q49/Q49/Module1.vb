Module Module1

    Sub Main()
        Dim ans(5, 2)
        Dim nl = 50
        Dim ks1, ks2, w : w = "" : ks1 = 0 : ks2 = 0
        For i = 1 To 5
            nl = 50
            For j = 1 To 50
                Dim ks = Fix(Rnd() * 10)
                If ks >= 0 And ks <= 4 Then
                    ans(i, 2) += 1
                    nl += 1
                ElseIf ks >= 8 And ks <= 9 Then
                    ans(i, 2) += 1
                    nl -= 1
                End If
            Next
            ans(i, 1) = nl
            ks1 += ans(i, 1) : ks2 += ans(i, 2)
            w = w & "estimated data " & i & ": 離頂點 " & ans(i, 1) & " dm , 移動總距離 " & ans(i, 2) & "dm" & vbNewLine
        Next
        w = w & vbNewLine
        w = w & "**average value" & ": 離頂點 " & ks1 / 5 & " dm , 移動總距離 " & ks2 / 5 & "dm" & vbNewLine
        Console.WriteLine(w)
        Console.ReadKey()
    End Sub

End Module
