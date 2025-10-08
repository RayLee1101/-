Module Module1
    Sub Main()
        Dim a(10)
        While 1
            Dim data = Console.ReadLine()
            If data = "" Then
                Dim w = ""
                For i = 0 To 8
                    w = w & i & "0---" & i & "9   " & StrDup(CInt(Fix((a(i) + 1) / 2)), "*") & vbNewLine
                Next
                w = w & "99---100  " & StrDup(CInt(Fix((a(9) + a(10) + 1) / 2)), "*")
                ReDim a(10)
                Console.WriteLine(w)
            Else
                Dim r() = Split(data, ",")
                For i = 0 To UBound(r)
                    If r(i) <> "" Then
                        a(Fix(Val(r(i)) / 10)) += 1
                    End If
                Next
            End If
        End While
    End Sub
End Module
