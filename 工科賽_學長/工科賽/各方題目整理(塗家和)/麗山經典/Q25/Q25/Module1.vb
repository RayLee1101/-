Module Module1

    Sub Main()
        While True
            Dim data() = Split(Console.ReadLine(), " ")
            Dim a As Object = Val(data(0)) : Dim b As Object = Val(data(1))
            Dim w = ""
            Dim o As Boolean = False
            Dim ip = 2
            While a > 0
                If a / b >= 1 / ip Then
                    a = a * ip - b
                    b = b * ip
                    w = w & ip & " "
                    simple(a, b)
                End If
                ip += 1
                If ip > 10000000 Then
                    o = True
                    Exit While
                End If
            End While
            If o Then
                Console.WriteLine(w & "...")
            Else
                Console.WriteLine(w)
            End If

        End While
    End Sub
    Sub simple(ByRef a As Object, ByRef b As Object)
        Dim k
        For i = 1 To a
            If a Mod i = 0 And b Mod i = 0 Then
                k = i
            End If
        Next
        a /= k
        b /= k
    End Sub

End Module
