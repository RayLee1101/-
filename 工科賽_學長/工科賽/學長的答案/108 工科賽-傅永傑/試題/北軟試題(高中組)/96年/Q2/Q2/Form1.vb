Public Class Form1
    Dim map(,)
    Dim visit() As Boolean : Dim cst() As Integer : Dim ip = 0 : Dim arr() As ArrayList
    Dim psg() As String
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "data.in", OpenMode.Input)
        FileOpen(2, "data.out", OpenMode.Output)
        Dim n = Val(LineInput(1))
        ReDim map(n, n)
        ReDim visit(n)
        ReDim psg(n)
        Dim ans(n) As Integer
        For s = 1 To n
            Dim k = LineInput(1)
            k = Replace(k, "#", "") : k = Replace(k, "(", "")
            Dim r() = Split(k, ")")
            For i = 0 To UBound(r) - 1
                Dim ps() = Split(r(i), ".")
                map(ps(0), ps(1)) = ps(2)
            Next
        Next
        Dim w = ""
        For i = 2 To n
            ans(i) = Go(i)
        Next
        For i = 2 To n
            w = w & ans(i) & "[" & psg(i) & "]" & vbNewLine
        Next
        Print(2, w)
        FileClose(1)
        FileClose(2)
        Close()
    End Sub
    Private Function Go(ByVal k As Integer)
        ip = 1 : ReDim cst(ip) : ReDim arr(ip) : arr(ip) = New ArrayList
        Call justGo(1, k)
        Dim min = cst(1) : Dim ps = 1
        For i = 2 To ip - 1
            If cst(i) < min Then
                min = cst(i) : ps = i
            End If
        Next
        arr(ps).Remove(k)
        psg(k) = Join(arr(ps).ToArray, ".")
        Return min
    End Function
    Sub justGo(ByVal a As Integer, ByVal b As Integer)
        If a = b Then
            ip += 1
            ReDim Preserve cst(ip), arr(ip)
            arr(ip) = New ArrayList
            arr(ip) = arr(ip - 1).Clone
            cst(ip) = cst(ip - 1)
        Else
            For i = 2 To UBound(map, 1)
                If map(a, i) <> Nothing And visit(i) <> True Then
                    visit(i) = True
                    cst(ip) += map(a, i)
                    arr(ip).Add(i)

                    Call justGo(i, b)

                    arr(ip).Remove(i)
                    cst(ip) -= map(a, i)
                    visit(i) = False
                End If
            Next
        End If
    End Sub
End Class
