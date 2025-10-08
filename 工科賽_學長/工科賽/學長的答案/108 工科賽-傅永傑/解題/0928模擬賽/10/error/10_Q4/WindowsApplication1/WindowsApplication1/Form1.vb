Public Class Form1
    Dim inTXT() As String
    Sub aaa(ByVal iNSTR As String)
        Dim m, r As Double
        Dim Str As String = ""
        For i = 1 To Len(conver2(iNSTR))
            Str &= conver(conver2(Mid(iNSTR, i, 1)))
        Next
        m = Len(Str)
        Do Until m + r + 1 <= 2 ^ r
            r += 1
        Loop
        Dim n As Double = m + r
        Dim Ans(n) As String


        For i = 0 To r - 1
            Ans(2 ^ i) = -1
        Next
        Dim tmp As Integer = 0
        For i = 1 To n
            If Ans(i) = 0 Then
                tmp += 1
                Ans(i) = Mid(Str, tmp, 1)
            End If
        Next
        For i = 0 To r - 1
            Dim T As Integer = 0
            For j = 1 To n
                If 2 ^ i <> j And Ans(j) = 1 Then
                    Dim Text As String = conver(j)
                    Do Until Len(Text) = 5
                        Text = "0" & Text
                    Loop
                    If Val(Mid(Text, 5 - i, 1)) = 1 Then
                        T += 1
                    End If
                End If
            Next
            If T Mod 2 = 1 Then
                TextBox2.Text &= 1
            Else
                TextBox2.Text &= 0
            End If
        Next
        TextBox2.Text &= vbNewLine
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        TextBox2.Text = ""
        For I = 1 To UBound(inTXT)
            aaa(inTXT(I))
        Next
    End Sub
    Function conver2(ByVal num As String) As Integer
        Dim ans As Double = 0
        For i = 1 To Len(num) Step 1
            If IsNumeric(Mid(num, Len(num) - i + 1, 1)) = False Then
                ans = (Asc(UCase(Mid(num, Len(num) - i + 1, 1))) - Asc("A") + 10)
            Else
                ans = Val(num)
            End If
        Next
        Return ans
    End Function
    Function conver(ByVal num As Integer)
        Dim ans As String = ""
        Do Until num / 2 = 0
            ans = num Mod 2 & ans
            num = num \ 2
        Loop
        Do Until Len(ans) >= 4
            ans = "0" & ans
        Loop
        Return ans
    End Function

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            FileOpen(1, OpenFileDialog1.FileName, OpenMode.Input)
            Dim N As Integer
            Input(1, N)
            ReDim inTXT(N)
            For I = 1 To N
                inTXT(I) = LineInput(1)
            Next
        End If
    End Sub
End Class
