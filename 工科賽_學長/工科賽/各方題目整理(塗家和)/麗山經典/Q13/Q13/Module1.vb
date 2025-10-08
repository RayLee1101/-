Module Module1
    Dim two, oct, ten, hex
    Sub Main()
        Dim k = Console.ReadLine
        While k <> ""
            k = Val(k)
            two = Nothing : oct = Nothing : hex = Nothing
            cha(k, 10) ' 改這個10可以換不同的進制 :)
            Console.Write(two & " " & oct & " " & hex & vbNewLine)
            k = Console.ReadLine
        End While
    End Sub
    Sub cha(ByVal s As String, ByVal k As Integer)
        Dim ans = 0
        For i = 0 To Len(s) - 1
            If IsNumeric(s(Len(s) - i - 1)) Then
                ans += (Val(s(Len(s) - i - 1)) * (k ^ (i)))
            Else
                ans += ((Asc(s(Len(s) - i - 1)) - Asc("A") + 10) * (k ^ (i)))
            End If
        Next
        ten = Val(ans)
        If two = Nothing Then
            Dim ks = ten
            While ks <> 0
                two = ((ks Mod 2) & two)
                ks = Fix(ks / 2)
            End While
        End If
        If oct = Nothing Then
            Dim ks = ten
            While ks <> 0
                oct = ((ks Mod 8) & oct)
                ks = Fix(ks / 8)
            End While
        End If
        If hex = Nothing Then
            Dim ks = ten
            While ks <> 0
                If ks Mod 16 < 10 Then
                    hex = ((ks Mod 16) & hex)
                Else
                    hex = Chr(Asc("A") - 10 + (ks Mod 16)) & hex
                End If
                ks = Fix(ks / 16)
            End While
        End If
    End Sub
End Module
