Public Class Form1
    Dim a, b, map(,), g(), k(), nw, visit(), map2(), tp, sk(), ans
    Dim rou() As Boolean
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        OFD.ShowDialog()
        FileOpen(1, OFD.FileName, OpenMode.Input)
        FileOpen(2, "out.txt", OpenMode.Output)
        Input(1, a) : Input(1, b)
        ReDim g(b)
        ReDim map(a, a)
        ReDim map2(a)
        For i = 1 To b
            Input(1, g(i))
        Next
        For i = 1 To b
            For j = i + 1 To b
                If g(i) > g(j) Then
                    Dim p = g(i)
                    g(i) = g(j)
                    g(j) = p
                End If
            Next
        Next
        'If g(UBound(g)) = a Then
        'ReDim Preserve g(UBound(g))
        'End If
        For i = 1 To a
            For j = 1 To a
                Input(1, map(i, j))
            Next
        Next
        nw = 1
        Dim js As Boolean
        Dim oke = 1
        For i = 1 To UBound(g)
            ReDim rou(a)
            For j = 1 To a
                If map(nw, j) <> 0 Then
                    map2(j) = map(nw, j)
                Else
                    map2(j) = Nothing
                End If
            Next
            Call build(0)
            map2(oke) = 0
            Dim min = 100, q
            For j = 1 To UBound(g)
                If g(j) > 0 Then
                    If map2(g(j)) < min Then
                        min = map2(g(j))
                        q = j
                    End If
                End If
            Next
            If i = UBound(g) Then
                If g(q) <> a Then
                    js = True
                End If
            End If
            ans += map2(g(q))
            nw = g(q)
            oke = nw
            g(q) = 0
        Next
        If js = True Then
            ReDim rou(a)
            For j = 1 To a
                If map(nw, j) <> 0 Then
                    map2(j) = map(nw, j)
                Else
                    map2(j) = Nothing
                End If
            Next
            Call build(0)
            ans += map2(a)
        End If
        Print(2, ans)
    End Sub
    Private Sub build(ByVal k As Integer)
        For i = 1 To a
            If map(nw, i) <> 0 Then
                If map2(i) = Nothing Or (k + map(nw, i)) < map2(i) Then
                    map2(i) = k + map(nw, i)
                End If
            End If
        Next
        For i = 1 To a
            If map2(i) <> Nothing And rou(i) = False Then
                nw = i
                rou(i) = True
                Call build(map2(i))
            End If
        Next
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
