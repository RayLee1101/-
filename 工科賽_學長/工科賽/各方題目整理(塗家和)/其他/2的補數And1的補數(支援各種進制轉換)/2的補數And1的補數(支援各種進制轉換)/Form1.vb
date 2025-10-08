Imports System.Numerics
Public Class Form1
    Dim data()
    Dim B(15) As Button
    Dim oldstack = 10
    Dim ktt = 0
    Private Sub B16_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B16.Click
        If InStr(T1.Text, ".") = 0 And T1.Text <> "" And oldstack > 0 Then
            T1.Text &= "."
        ElseIf T1.Text = "" Then
            T1.Text = "0."
        End If
    End Sub

    Private Sub T1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles T1.KeyDown

    End Sub

    Private Sub T1_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles T1.KeyUp
        T1.Text = ""
        MsgBox("請不要從鍵盤輸入資料")
    End Sub

    Private Sub T1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T1.TextChanged

    End Sub

    Private Sub B1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B1.Click
        If T1.Text = "溢位" Then
            T1.Text = ""
        End If
        If Len(T1.Text) < UBound(data) And oldstack > 0 Then
        T1.Text &= "1"
        End If
    End Sub

    Private Sub B2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B2.Click
        If T1.Text = "溢位" Then
            T1.Text = ""
        End If
        If Len(T1.Text) < UBound(data) And oldstack > 0 Then
            T1.Text &= "2"
        End If
    End Sub

    Private Sub B3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B3.Click
        If T1.Text = "溢位" Then
            T1.Text = ""
        End If
        If Len(T1.Text) < UBound(data) And oldstack > 0 Then
            T1.Text &= "3"
        End If
    End Sub

    Private Sub B4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B4.Click
        If T1.Text = "溢位" Then
            T1.Text = ""
        End If
        If Len(T1.Text) < UBound(data) And oldstack > 0 Then
            T1.Text &= "4"
        End If
    End Sub

    Private Sub B5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B5.Click
        If T1.Text = "溢位" Then
            T1.Text = ""
        End If
        If Len(T1.Text) < UBound(data) And oldstack > 0 Then
            T1.Text &= "5"
        End If
    End Sub

    Private Sub B6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B6.Click
        If T1.Text = "溢位" Then
            T1.Text = ""
        End If
        If Len(T1.Text) < UBound(data) And oldstack > 0 Then
            T1.Text &= "6"
        End If
    End Sub

    Private Sub B7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B7.Click
        If T1.Text = "溢位" Then
            T1.Text = ""
        End If
        If Len(T1.Text) < UBound(data) And oldstack > 0 Then
            T1.Text &= "7"
        End If
    End Sub

    Private Sub B8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B8.Click
        If T1.Text = "溢位" Then
            T1.Text = ""
        End If
        If Len(T1.Text) < UBound(data) And oldstack > 0 Then
            T1.Text &= "8"
        End If
    End Sub

    Private Sub B9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B9.Click
        If T1.Text = "溢位" Then
            T1.Text = ""
        End If
        If Len(T1.Text) < UBound(data) And oldstack > 0 Then
            T1.Text &= "9"
        End If
    End Sub

    Private Sub B10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B10.Click
        If T1.Text = "溢位" Then
            T1.Text = ""
        End If
        If Len(T1.Text) < UBound(data) And oldstack > 0 Then
            T1.Text &= "A"
        End If
    End Sub

    Private Sub B11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B11.Click
        If T1.Text = "溢位" Then
            T1.Text = ""
        End If
        If Len(T1.Text) < UBound(data) And oldstack > 0 Then
            T1.Text &= "B"
        End If
    End Sub

    Private Sub B12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B12.Click
        If T1.Text = "溢位" Then
            T1.Text = ""
        End If
        If Len(T1.Text) < UBound(data) And oldstack > 0 Then
            T1.Text &= "C"
        End If
    End Sub

    Private Sub B13_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B13.Click
        If T1.Text = "溢位" Then
            T1.Text = ""
        End If
        If Len(T1.Text) < UBound(data) And oldstack > 0 Then
            T1.Text &= "D"
        End If
    End Sub

    Private Sub B14_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B14.Click
        If T1.Text = "溢位" Then
            T1.Text = ""
        End If
        If Len(T1.Text) < UBound(data) And oldstack > 0 Then
            T1.Text &= "E"
        End If
    End Sub

    Private Sub B15_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B15.Click
        If T1.Text = "溢位" Then
            T1.Text = ""
        End If
        If Len(T1.Text) < UBound(data) And oldstack > 0 Then
            T1.Text &= "F"
        End If
    End Sub

    Private Sub B17_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B17.Click
        T1.Text = ""
        oldstack = 10
        C1.Text = "10"
    End Sub

    Private Sub B0_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B0.Click
        If T1.Text <> "" And Len(T1.Text) < UBound(data) And oldstack > 0 Then
            T1.Text &= "0"
        End If
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T2.TextChanged
        T1.Text = ""
        ReDim data(Val(T2.Text))
        oldstack = Val(C1.Text)
    End Sub

    Private Sub C1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles C1.SelectedIndexChanged
        If ktt = 1 Then
            Try
                If oldstack < 0 Then
                    MsgBox("已進行過特殊運算的數字無法再運算，請按AC清除資料")
                Else
                    T1.Text = cha1(oldstack, Val(C1.Text))
                    If Len(T1.Text) > UBound(data) Then
                        T1.Text = "溢位"
                    End If
                    If T1.Text <> "溢位" Then
                        T1.Text = StrDup(UBound(data) - Len(T1.Text), "0") & T1.Text
                    End If
                    oldstack = Val(C1.Text)
                    For i = 1 To Val(C1.Text) - 1
                        B(i).Enabled = True
                    Next
                    For i = Val(C1.Text) To 15
                        B(i).Enabled = False
                    Next
                    If T1.Text = StrDup(CInt(Val(T2.Text)), "0") Then
                        T1.Text = ""
                    End If
                End If
            Catch ex As Exception
                For i = 1 To Val(C1.Text) - 1
                    B(i).Enabled = True
                Next
                For i = Val(C1.Text) To 15
                    B(i).Enabled = False
                Next
                T1.Text = ""
            End Try
        End If
        ktt = 1
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        B(1) = B1 : B(2) = B2 : B(3) = B3 : B(4) = B4
        B(5) = B5 : B(6) = B6 : B(7) = B7 : B(8) = B8
        B(9) = B9 : B(10) = B10 : B(11) = B11 : B(12) = B12
        B(13) = B13 : B(14) = B14 : B(15) = B15
    End Sub
    Function cha1(ByVal a As Integer, ByVal b As Integer)
        Dim s = T1.Text
        Dim ans As Double = 0 ' 十進位暫存器
        Dim o = 0 : Dim tk = 0
        If InStr(s, ".") <> 0 Then
            o = Len(s) - InStr(s, ".") : tk = o + 1
        End If
        For i = Len(s) - 1 To 0 Step -1
            If o > 0 Then
                ans += Val(s(i)) * (a ^ (-o))
                o -= 1
            ElseIf IsNumeric(s(i)) Then
                ans += Val(s(i)) * (a ^ (Len(s) - 1 - i - tk))
            ElseIf s(i) <> "." Then
                ans += (Asc(s(i)) - Asc("A") + 10) * (a ^ (Len(s) - 1 - i - tk))
            End If
        Next
        Dim kt = ""
        If tk = 0 Then
            While ans <> 0
                Dim p As Integer
                p = ans Mod b
                If p < 10 Then
                    kt = p.ToString & kt
                Else
                    kt = Chr(Val(p.ToString) + Asc("A") - 10) & kt
                End If
                ans = Fix(ans / b)
            End While
        Else
            Dim s1 = Fix(ans)
            Dim s2 = ans - s1
            While s1 <> 0
                Dim p As Integer
                p = s1 Mod b
                If p < 10 Then
                    kt = p.ToString & kt
                Else
                    kt = Chr(Val(p.ToString) + Asc("A") - 10) & kt
                End If
                s1 = Fix(s1 / b)
            End While
            kt = kt & "."
            Dim tick = 0
            While s2 <> 0
                s2 *= b
                kt &= Fix(s2)
                s2 = s2 - Fix(s2)
                tick += 1
                If tick > UBound(data) Then
                    Return "溢位"
                End If
            End While
        End If
        Return kt
    End Function
    Private Function creat()
        ReDim data(UBound(data))
        Dim s = cha1(oldstack, 2)
        If Len(s) <= UBound(data) And Len(s) <> 0 And s <> "溢位" Then
            For i = 0 To Len(s) - 1
                data(i + 1) = s(Len(s) - 1 - i)
            Next
        Else
            Return False
        End If
        Return True
    End Function
    Private Sub Button20_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button20.Click
        If creat() And oldstack > 0 And T1.Text <> "" And T1.Text <> "溢位" Then
            Dim w = ""
            oldstack = -1
            For i = 1 To UBound(data)
                If data(i) = "1" Then
                    data(i) = "0"
                ElseIf data(i) = "0" Or data(i) = Nothing Then
                    data(i) = "1"
                End If
            Next
            For i = UBound(data) To 1 Step -1
                If data(i) <> Nothing Then
                    w = w & data(i)
                End If
            Next
            T1.Text = w
        Else
            MsgBox("已進行過特殊運算的數字無法再運算，請按AC清除資料" & vbNewLine & "。或者發生了溢位，請檢查位元數")
        End If
    End Sub

    Private Sub Button19_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button19.Click
        If oldstack > 0 And creat() And T1.Text <> "溢位" Then
            Dim w = ""
            oldstack = -2
            For i = 1 To UBound(data)
                If data(i) = "1" Then
                    data(i) = "0"
                ElseIf data(i) = "0" Or data(i) = Nothing Then
                    data(i) = "1"
                End If
            Next
            Dim kst = 1
            For i = 1 To UBound(data)
                If data(i) <> "." Then
                    If kst + Val(data(i)) = 2 Then
                        data(i) = "0" : kst = 1
                    ElseIf kst + Val(data(i)) = 1 Then
                        data(i) = "1" : kst = 0
                    ElseIf kst + Val(data(i)) = 0 Then
                        data(i) = "0" : kst = 0
                    End If
                End If
            Next
            For i = UBound(data) To 1 Step -1
                If data(i) <> Nothing Then
                    w = w & data(i)
                End If
            Next
            T1.Text = w
        Else
            MsgBox("已進行過特殊運算的數字無法再運算，請按AC清除資料" & vbNewLine & "。或者發生了溢位，請檢查位元數")
        End If
    End Sub

    Private Sub Button21_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button21.Click
        If oldstack > 0 And creat() And InStr(T1.Text, ".") = 0 And T1.Text <> "溢位" Then
            oldstack = -3
            For i = UBound(data) To 1 Step -1
                If data(i) = Nothing Then
                    data(i) = 0
                End If
            Next
            Dim w = data(UBound(data))
            For i = UBound(data) - 1 To 1 Step -1
                w = w & (Val(data(i)) Xor Val(data(i + 1)))
            Next
            T1.Text = w
        ElseIf oldstack = -3 And InStr(T1.Text, ".") = 0 Then
            Dim w = Mid(T1.Text, 1, 1)
            Dim s = T1.Text
            For i = 2 To Len(s) - 1
                w = w & (Val(w(Len(w) - 1)) Xor Val(s(i)))
            Next
            T1.Text = w
            oldstack = 2
        ElseIf InStr(T1.Text, ".") <> 0 Then
            MsgBox("請不要拿小數轉成葛雷碼")
        Else
            MsgBox("已進行過特殊運算的數字無法再運算，請按AC清除資料" & vbNewLine & "。或者發生了溢位，請檢查位元數")
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If T1.Text <> "" Then
            Dim s = T1.Text : Dim o = Len(s) - 1
            For i = 0 To Len(s) - 1
                If s(i) <> "0" Then
                    o = i
                    Exit For
                End If
            Next
            s = Mid(s, o + 1, Len(s) - o)
            T1.Text = s
        End If
    End Sub

    Private Sub Button22_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button22.Click
        If oldstack > 0 And T1.Text <> "" And InStr(T1.Text, ".") = 0 And T1.Text <> "溢位" Then
            Dim a = cha1(oldstack, 10)
            oldstack = -4
            Dim w = ""
            While a <> 0
                T1.Text = a Mod 10
                w = StrDup(4 - Len(cha1(10, 2)), "0") & cha1(10, 2) & w
                a = Fix(a / 10)
            End While
            T1.Text = w
        ElseIf InStr(T1.Text, ".") <> 0 Then
            MsgBox("請不要拿小數轉成BCD碼")
        Else
            MsgBox("已進行過特殊運算的數字無法再運算，請按AC清除資料" & vbNewLine & "。或者發生了溢位，請檢查位元數")
        End If
    End Sub

    Private Sub Button23_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button23.Click
        If oldstack > 0 And T1.Text <> "" And InStr(T1.Text, ".") = 0 And T1.Text <> "溢位" Then
            Dim a = cha1(oldstack, 10)
            oldstack = -5
            Dim w = ""
            While a <> 0
                T1.Text = ((a Mod 10) + 3)
                w = StrDup(4 - Len(cha1(10, 2)), "0") & cha1(10, 2) & w
                a = Fix(a / 10)
            End While
            T1.Text = w
        ElseIf InStr(T1.Text, ".") <> 0 Then
            MsgBox("請不要拿小數轉成加三碼")
        Else
            MsgBox("已進行過特殊運算的數字無法再運算，請按AC清除資料" & vbNewLine & "。或者發生了溢位，請檢查位元數")
        End If
    End Sub
End Class
