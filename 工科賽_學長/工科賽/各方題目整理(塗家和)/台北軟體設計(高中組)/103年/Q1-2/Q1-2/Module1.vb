Module Module1

    Sub Main()
        While True
            Dim p() = Split(Console.ReadLine(), " ")
            Dim n = Val(p(0)) : Dim d = Val(p(1))
            Dim q = p(2) : Dim w : Dim s()
            For i = 0 To Len(q) - 1
                ReDim Preserve s(i)
                s(i) = Val(q(i))
            Next
            Dim f(d)
            For i = 0 To d - 1
                If Val(s(i)) > (n - 1) / 2 Then
                    f(i) = False
                Else
                    f(i) = True
                End If
            Next
            Dim o As Boolean = False
            For j = 1 To n * 2
                For i = 0 To d - 1
                    If f(i) Then
                            For sg = 1 To j
                            s(i) += 1
                            Dim kpt As Boolean = False
                            For sor = 0 To UBound(s)
                                If Val(s(sor)) > (n - 1) Or Val(s(sor)) < 0 Then
                                    kpt = True
                                    Exit For
                                End If
                            Next
                            If kpt = False Then
                                For sss = 0 To UBound(s)
                                    w = w & s(sss)
                                Next
                                w = w & " "
                            End If
                            Next
                            f(i) = False
                    Else
                            For sg = 1 To j
                            s(i) -= 1
                            Dim kpt As Boolean = False
                            For sor = 0 To UBound(s)
                                If Val(s(sor)) > (n - 1) Or Val(s(sor)) < 0 Then
                                    kpt = True
                                    Exit For
                                End If
                            Next
                            If kpt = False Then
                                For sss = 0 To UBound(s)
                                    w = w & s(sss)
                                Next
                                w = w & " "
                            End If
                            Next
                            f(i) = True
                        End If
                Next
            Next
        End While
    End Sub
End Module
