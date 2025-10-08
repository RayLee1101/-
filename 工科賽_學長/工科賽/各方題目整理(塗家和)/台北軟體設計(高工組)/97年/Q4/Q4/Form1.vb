Public Class Form1
    Dim code(25)
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        code(0) = 100 : code(1) = 115 : code(2) = 102 : code(3) = 100 : code(4) = 59 : code(5) = 107
        code(6) = 102 : code(7) = 111 : code(8) = 65 : code(9) = 44 : code(10) = 46 : code(11) = 105 : code(12) = 121
        code(13) = 101 : code(14) = 119 : code(15) = 114 : code(16) = 107 : code(17) = 108 : code(18) = 100 : code(19) = 74
        code(20) = 75 : code(21) = 68 : code(22) = 72 : code(23) = 83 : code(24) = 85 : code(25) = 66
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim s = T1.Text
        Dim seed = Val(T2.Text)
        Dim w = StrDup(3 - Len(Str(Hex(seed))), "0") & Hex(seed)
        If Len(s) <= 10 And (seed >= 0 And seed <= 15) Then
            For i = 1 To Len(s)
                w = w & StrDup(2 - Len(Hex(Asc(Mid(s, i, 1)) Xor code(seed))), "0") & Hex(Asc(Mid(s, i, 1)) Xor code(seed))
                seed += 1
                If seed > 25 Then
                    seed = 0
                End If
            Next
            T3.Text = w
        Else
            MsgBox("請檢查輸入")
        End If
    End Sub

    Private Sub T4_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T4.TextChanged
        
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim o As Boolean = True
        Dim s = Mid(T3.Text, 3, Len(T3.Text) - 2)
        Dim rs = Mid(T3.Text, 1, 2) : Dim seed = 0
        If IsNumeric(rs(0)) Then
            seed += (Val(rs(0)) * 16)
        Else
            seed += ((Asc(rs(0)) - Asc("A") + 10) * 16)
        End If
        If IsNumeric(rs(1)) Then
            seed += Val(rs(1))
        Else
            seed += (Asc(rs(1)) - Asc("A") + 10)
        End If
        If seed <= 15 Then
            Dim w = ""
            For i = 1 To Len(s) Step 2
                Dim k = Mid(s, i, 2)
                Dim p = 0
                If IsNumeric(k(0)) Then
                    p += (Val(k(0)) * 16)
                Else
                    p += (Asc(k(0)) - Asc("A") + 10) * 16
                    If Asc(k(0)) - Asc("A") + 10 < 10 Or Asc(k(0)) - Asc("A") + 10 > 15 Then
                        o = False
                    End If
                End If
                If IsNumeric(k(1)) Then
                    p += Val(k(1))
                Else
                    p += (Asc(k(1)) - Asc("A") + 10)
                    If Asc(k(1)) - Asc("A") + 10 < 10 Or Asc(k(1)) - Asc("A") + 10 > 15 Then
                        o = False
                    End If
                End If
                w = w & Chr(p Xor code(seed))
                seed += 1
                If seed > 25 Then
                    seed = 0
                End If
            Next
            If o Then
                T4.Text = w
            Else
                T4.Text = "輸入值有誤"
            End If
        Else
            T4.Text = "輸入值有誤"
        End If
    End Sub
End Class
