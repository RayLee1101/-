Public Class Form1
    Dim A(1), n, k, ip, ip2, p, w
    Dim g(), rps As Boolean
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        OFD.ShowDialog()
        FileOpen(1, OFD.FileName, OpenMode.Input)
        FileOpen(2, "out.txt", OpenMode.Output)
        Input(1, n) : Input(1, k)
        ip = 1 : ip2 = 0 : p = 0 : w = ""
        ReDim g(n)
        Call c(1)
        For i = 1 To UBound(A)
            A(i) = Trim(A(i))
        Next
        If Len(A(UBound(A))) < Len(A(UBound(A) - 1)) Then
            ReDim Preserve A(UBound(A) - 1)
        End If
        Dim str, qs
        qs = 0
        str = LineInput(1)
        For i = 1 To UBound(A)
            If A(i) = str Then
                qs = i
                Exit For
            End If
        Next
        w &= (qs & vbNewLine)
        If qs < UBound(A) Then
            w &= A(qs + 1)
        Else
            w &= "no next combination"
        End If
        Print(2, w)
        FileClose(1) : FileClose(2)
    End Sub
    Private Sub c(ByVal psi As Integer)
        For i = psi To n
            If g(i) = False Then
                If rps = True Then
                    rps = False
                    For j = psi To n
                        g(j) = False
                    Next
                    ip += 1
                    If Len(A(ip - 1)) < Len(A(ip - 2)) Then
                        ip -= 1
                    End If
                    ReDim Preserve A(ip)
                    Dim qs = 0, pst = 0
                    For j = 0 To Len(A(ip - 1)) - 1
                        If A(ip - 1)(j) = " " Then
                            qs += 1
                        End If
                        If qs = ip2 Then
                            pst = j
                            Exit For
                        End If
                    Next
                    A(ip) = Mid(A(ip - 1), 1, pst)
                    If Len(A(ip)) > 0 Then
                        A(ip) &= " "
                    End If
                    A(ip) &= (i & " ")
                    ip2 += 1
                    Call c(i + 1)
                    ip2 -= 1
                    g(i) = False
                ElseIf ip2 = k Then
                    ip += 1
                    ip2 -= 1
                    ReDim Preserve A(ip)
                    Dim qs = 0, pst = 0
                    For j = 0 To Len(A(ip - 1)) - 1
                        If A(ip - 1)(j) = " " Then
                            qs += 1
                        End If
                        If qs = ip2 Then
                            pst = j
                            Exit For
                        End If
                    Next
                    A(ip) = Mid(A(ip - 1), 1, pst)
                    If Len(A(ip)) > 0 Then
                        A(ip) &= " "
                    End If
                    A(ip) &= (i & " ")
                    g(i) = True
                    ip2 += 1
                Else
                    A(ip) &= (i & " ")
                    g(i) = True
                    ip2 += 1
                    Call c(i + 1)
                    ip2 -= 1
                    g(i) = False
                End If
            End If
        Next
        rps = True
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
