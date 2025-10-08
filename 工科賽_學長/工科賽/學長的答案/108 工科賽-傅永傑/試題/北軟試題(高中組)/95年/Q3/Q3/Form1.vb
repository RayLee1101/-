Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "data.in", OpenMode.Input)
        FileOpen(2, "data.out", OpenMode.Output)
        Dim data = ""
        While Not EOF(1)
            Dim k = LineInput(1)
            If k <> "＠" Then
                data &= k
            End If
        End While
        Dim kt = 0
        For i = 1 To Len(data) - 2
            If data(i) = " " Then
                If islatter(data(i - 1), data(i + 1)) = False Then
                    data = Mid(data, 1, i) & Mid(data, 2 + i)
                    kt += 1
                    i -= 1
                End If
            End If
            If i = Len(data) - 2 Then
                Exit For
            End If
        Next
        Dim ans = "" : Dim blank = 0
        For i = 0 To Len(data) - 1
            If data(i) = "{" Then
                blank += 2
                ans &= data(i) & vbNewLine & StrDup(blank, " ")
            ElseIf data(i) = "}" Then
                ans &= data(i) & vbNewLine & StrDup(blank, " ")
            ElseIf data(i) = ";" Then
                If data(i + 1) = "}" Then
                    blank -= 2
                End If
                ans &= data(i) & vbNewLine & StrDup(blank, " ")
            Else
                ans &= data(i)
            End If
        Next
        Print(2, ans)
        FileClose(1)
        FileClose(2)
        Close()
    End Sub
    Private Function islatter(ByVal a As Char, ByVal b As Char)
        Dim o As Boolean = True
        If (Not (a >= "A" And a <= "Z")) And (Not (a >= "a" And a <= "z")) Then
            o = False
        End If
        If (Not (b >= "A" And b <= "Z")) And (Not (b >= "a" And b <= "z")) Then
            o = False
        End If
        Return o
    End Function
End Class
