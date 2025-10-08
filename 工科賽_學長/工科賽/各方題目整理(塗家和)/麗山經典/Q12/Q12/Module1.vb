Module Module1

    Sub Main()
        Dim r = 0
        Dim t = 1
        Dim ans()
        While r < 5
            If check((2 ^ t) - 1) Then
                r += 1
                ReDim Preserve ans(r)
                ans(r) = t
            End If
            t += 1
        End While
        Dim w = ""
        For i = 1 To 5
            w = w & (2 ^ ans(i) - 1) * (2 ^ (ans(i) - 1)) & " " '請參照歐基里德 幾何原本第九捲的最後一個定理
        Next
        Console.WriteLine(w)
        Console.ReadKey()
    End Sub
    Function check(ByVal k As Integer)
        If k = 1 Then
            Return False
        End If
        For i = 2 To Math.Sqrt(k)
            If k Mod i = 0 Then
                Return False
            End If
        Next
        Return True
    End Function
End Module
