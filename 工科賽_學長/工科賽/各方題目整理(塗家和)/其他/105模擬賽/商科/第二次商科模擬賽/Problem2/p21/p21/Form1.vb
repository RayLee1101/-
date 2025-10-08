Public Class Form1
    Dim list(), data(100, 2), k
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim w = ""
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For ss = 1 To 2
            k = LineInput(ss)
            Dim ip
            ip = 0
            ReDim list(0)
            For s As Integer = 1 To k
                Input(ss, data(s, 1)) : Input(ss, data(s, 2))
                If data(s, 2) <> "---" Then
                    ip += 2
                    ReDim Preserve list(ip)
                    list(ip - 1) = data(s, 1)
                    list(ip) = data(s, 2)
                Else
                    ip += 1
                    ReDim Preserve list(ip)
                    list(ip) = data(s, 1)
                End If
            Next
            Call clear()
            ReDim Preserve list(k)
            Dim root
            For i As Integer = 1 To k
                If data(i, 2) = "---" Then
                    root = data(i, 1)
                End If
            Next
            Dim ost(), ip2
            ip2 = 0 : ReDim ost(ip2)
            For i As Integer = 1 To k
                Dim o = 0
                For j As Integer = 1 To k
                    If list(i) = data(j, 2) Then
                        o = 1
                        Exit For
                    End If
                Next
                If o = 0 Then
                    ip2 += 1
                    ReDim Preserve ost(ip2)
                    ost(ip2) = list(i)
                End If
            Next
            Dim ans(ip2)
            For i = 1 To ip2
                ans(i) = search(ost(i), root)
                w = w & ost(i) & " " & ans(i) & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
        FileClose(1)
        FileClose(2)
        FileClose(3)
        Close()
    End Sub
    Sub clear()
        Dim o = 0
        For i = 1 To UBound(list)
            For j = 1 To i - 1
                If list(i) = list(j) And list(i) <> Nothing Then
                    list(i) = Nothing
                    For p = i To UBound(list) - 1
                        list(p) = list(p + 1)
                    Next
                End If
            Next
        Next
        ReDim Preserve list(UBound(list) - o)
    End Sub
    Function search(ByVal sta As String, ByVal root As String)
        Dim ans = 0 : Dim ks = sta
A:
        For i As Integer = 1 To k
            If ks = root Then
                Return ans
            End If
            If ks = data(i, 1) Then
                ks = data(i, 2)
                ans += 1
                GoTo A
            End If
        Next
    End Function
End Class
