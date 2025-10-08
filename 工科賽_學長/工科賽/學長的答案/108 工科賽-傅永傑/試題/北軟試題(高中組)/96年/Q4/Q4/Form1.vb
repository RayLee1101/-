Public Class Form1
    Dim rst() As Double : Dim ip
    Dim map(,) : Dim che() As Integer
    Dim o As Boolean = False
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "out.txt", OpenMode.Output)
        Dim n, k
        Input(1, n) : Input(1, k)
        ReDim map(n, n)
        For s = 1 To k
            Dim s1, s2
            Input(1, s1) : Input(1, s2)
            Input(1, map(Asc(s1) - Asc("A") + 1, Asc(s2) - Asc("A") + 1))
            map(Asc(s1) - Asc("A") + 1, Asc(s2) - Asc("A") + 1) = CDbl(map(Asc(s1) - Asc("A") + 1, Asc(s2) - Asc("A") + 1))
        Next
        Dim sta, en, pas
        Input(1, sta) : Input(1, en) : Input(1, pas)
        sta = CInt(Asc(sta) - Asc("A") + 1)
        en = CInt(Asc(en) - Asc("A") + 1)
        pas = CInt(Asc(pas) - Asc("A") + 1)
        ip = 1 : ReDim rst(ip) : rst(ip) = 1 : ReDim che(0)
        Call creat(sta, en, pas)
        Dim sum As Double = 0 : Dim ha As Double = 0
        For i = 1 To ip - 1
            sum += rst(i)
        Next
        For i = 1 To UBound(che)
            ha += rst(che(i))
        Next
        Print(2, Trim(Math.Round(ha / sum, 4)))
        FileClose(1)
        FileClose(2)
        Close()
    End Sub

    Private Sub creat(ByVal a As Integer, ByVal b As Integer, ByVal c As Integer)
        If a = b Then
            ip += 1
            ReDim Preserve rst(ip)
            rst(ip) = rst(ip - 1)
            If o Then
                ReDim Preserve che(UBound(che) + 1)
                che(UBound(che)) = ip - 1
            End If
        Else
            For i = 1 To UBound(map)
                If map(a, i) <> Nothing Then
                    rst(ip) *= map(a, i)
                    If a = c Then
                        o = True
                    End If
                    Call creat(i, b, c)
                    If a = c Then
                        o = False
                    End If
                    rst(ip) /= map(a, i)
                End If
            Next
        End If

    End Sub
End Class
