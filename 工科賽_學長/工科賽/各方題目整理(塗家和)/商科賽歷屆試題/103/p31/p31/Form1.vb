Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim w = ""
        For ss = 1 To 2
            Dim n = Val(LineInput(ss))
            For s = 1 To n
                Dim card(6) As Integer
                For i = 1 To 6
                    Input(ss, card(i))
                Next
                Dim poi = 0
                If No7(card) = True Then
                    poi = 7
                Else
                    For i = 1 To 6
                        card(i) = card(i) Mod 13
                        If card(i) = 0 Then
                            card(i) = 13
                        End If
                    Next
                End If
                If poi = 0 And No6(card) Then
                    poi = 6
                End If
                If poi = 0 And No5(card) Then
                    poi = 5
                End If
                If poi = 0 And No4(card) Then
                    poi = 4
                End If
                If poi = 0 And No3(card) Then
                    poi = 3
                End If
                If poi = 0 And No2(card) Then
                    poi = 2
                End If
                If poi = 0 And No1(card) Then
                    poi = 1
                End If
                w = w & poi & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
        Close()
    End Sub
    Private Function No7(ByVal k() As Integer)
        For i = 1 To 6
            Dim gs = k(i)
            Dim op = 1
            Dim ts = Fix(k(i) / 13)
            If gs >= (11 + (13 * ts)) Then
                op = 0
            Else
                For j = 1 To 4
                    Dim pt = gs + j
                    If pt > (13 * (ts + 1)) Then
                        pt -= (13 * (ts + 1))
                    End If
                    If search(k, pt) = False Then
                        op = 0
                        Exit For
                    End If
                Next
            End If
            If op = 1 Then
                Return True
            End If
        Next
        Return False
    End Function
    Private Function No6(ByVal k() As Integer)
        For i = 1 To 6
            Dim o = 0
            For j = 1 To i
                If k(i) = k(j) Then
                    o += 1
                End If
            Next
            If o = 4 Then
                Return True
            End If
        Next
        Return False
    End Function
    Private Function No5(ByVal k() As Integer)
        Dim k1 = 0 : Dim k2 = 0
        For i = 1 To 6
            Dim o = 0
            For j = 1 To 6
                If k(i) = k(j) Then
                    o += 1
                End If
            Next
            If o = 3 Then
                k1 = 1
            ElseIf o = 2 Then
                k2 = 1
            End If
        Next
        If k1 And k2 Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Function No4(ByVal k() As Integer)
        For i = 1 To 6
            Dim gs = k(i)
            Dim op = 1
            If gs >= 11 Then
                op = 0
            Else
                For j = 1 To 4
                    Dim pt = gs + j
                    If pt = 14 Then
                        pt = 1
                    End If
                    If search(k, pt) = False Then
                        op = 0
                        Exit For
                    End If
                Next
            End If
            If op = 1 Then
                Return True
            End If
        Next
        Return False
    End Function
    Private Function No3(ByVal k() As Integer)
        For i = 1 To 6
            Dim o = 0
            For j = 1 To 6
                If k(i) = k(j) Then
                    o += 1
                End If
            Next
            If o = 3 Then
                Return True
            End If
        Next
        Return False
    End Function
    Private Function No2(ByVal k() As Integer)
        Dim k1 = 0 : Dim psc = 0
        For i = 1 To 6
            Dim o = 0
            For j = 1 To 6
                If k(i) = k(j) Then
                    o += 1
                End If
            Next
            If o = 2 And k(i) <> k1 Then
                k1 = k(i)
                psc += 1
            End If
        Next
        If psc >= 2 Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Function No1(ByVal k() As Integer)
        For i = 1 To 6
            Dim o = 0
            For j = 1 To 6
                If k(i) = k(j) Then
                    o += 1
                End If
            Next
            If o = 2 Then
                Return True
            End If
        Next
        Return False
    End Function
    Private Function search(ByVal k() As Integer, ByVal a As Integer)
        For i = 1 To 6
            If k(i) = a Then
                Return True
            End If
        Next
        Return False
    End Function
End Class
