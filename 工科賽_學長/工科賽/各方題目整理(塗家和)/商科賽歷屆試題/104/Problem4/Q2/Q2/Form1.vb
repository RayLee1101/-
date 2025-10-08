Public Class Form1
    Dim map(,), road(,)
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim w
        For s = 1 To 2
            Dim k : Input(s, k)
            For r = 1 To k
                Dim rst() = Split(LineInput(s), " ")
                Dim Data(UBound(rst) + 1)
                For i = 0 To UBound(rst)
                    Data(i + 1) = Split(rst(i), ",")
                Next
                Dim max = 0 : Dim list(100)
                For i = 1 To UBound(Data)
                    Dim ok = 0
                    For j = 1 To max
                        If Data(i)(0) = list(j) Then
                            ok = 1
                        End If
                    Next
                    If ok = 0 Then
                        max += 1
                        list(max) = Data(i)(0)
                    End If
                    ok = 0
                    For j = 1 To max
                        If Data(i)(1) = list(j) Then
                            ok = 1
                        End If
                    Next
                    If ok = 0 Then
                        max += 1
                        list(max) = Data(i)(1)
                    End If
                Next
                ReDim map(26, 26)
                ReDim road(max - 1, 3)
                For i = 1 To UBound(Data)
                    map((Asc(Data(i)(0)) - 64), (Asc(Data(i)(1)) - 64)) = Val(Data(i)(2))
                Next
                For i = 1 To max - 1
                    Dim min = 10000 : Dim x, y
                    For s1 = 1 To 26
                        For s2 = 1 To 26
                            If map(s1, s2) < min And map(s1, s2) <> Nothing Then
                                min = map(s1, s2) : x = s1 : y = s2
                            End If
                        Next
                    Next
                    road(i, 1) = x : road(i, 2) = y : road(i, 3) = min
                    map(x, y) = Nothing
                    If check(i) = 1 Then
                        i -= 1
                    End If
                Next
                Dim ans = 0
                For i = 1 To max - 1
                    ans += road(i, 3)
                Next
                w = w & ans & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
    Function check(ByVal a As Integer)
        Dim opt(UBound(map)) As Boolean : Dim ip = 1 : Dim top = 2 : Dim ans = 0
        Dim tm(UBound(map), UBound(map)) : Dim stack(UBound(map))
        For i = 1 To a
            tm(road(i, 1), road(i, 2)) = 1
        Next
        stack(1) = road(1, 1) : opt(stack(1)) = True
        While ip < top
            For i = 1 To UBound(map)
                If tm(stack(ip), i) = 1 Then
                    tm(stack(ip), i) = 0
                    stack(top) = i
                    If opt(stack(top)) = True Then
                        ans = 1
                        Exit While
                    Else
                        opt(stack(top)) = True
                    End If
                    top += 1
                End If
                If tm(i, stack(ip)) = 1 Then
                    tm(i, stack(ip)) = 0
                    stack(top) = i
                    If opt(stack(top)) = True Then
                        ans = 1
                        Exit While
                    Else
                        opt(stack(top)) = True
                    End If
                    top += 1
                End If
            Next
            ip += 1
        End While
        Return ans
    End Function
End Class
