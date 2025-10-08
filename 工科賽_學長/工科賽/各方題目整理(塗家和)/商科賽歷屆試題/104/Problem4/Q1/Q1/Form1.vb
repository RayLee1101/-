Public Class Form1
    Dim Data(), Tree(), checkdata, ru, w
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim w2
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For s = 1 To 2
            Dim k : Input(s, k)
            For r = 1 To k
                Dim t : Input(s, t)
                ReDim Data(t)
                Dim rs : rs = 1
                For i = 1 To t - 1
                    rs = rs * 2 + 1
                Next
                ReDim Tree(rs)
                For i = 1 To t
                    Input(s, Data(i))
                Next
                Tree(1) = Data(1)
                For i = 2 To t
                    checkdata = Data(i)
                    Call sort(1)
                    Tree(ru) = Data(i)
                Next
                Dim ans = check(1) : ans = Mid(ans, 1, Len(ans) - 1)
                w = ""
                w2 = w2 & ans & vbNewLine
            Next
            w2 = w2 & vbNewLine
        Next
        Print(3, w2)
    End Sub
    Private Sub sort(ByVal a As Integer)
        If Tree(a) = Nothing Then
            ru = a
            Exit Sub
        ElseIf checkdata > Tree(a) Then
            sort(a * 2 + 1)
        Else
            sort(a * 2)
        End If
    End Sub
    Function check(ByVal a As Integer)
        If (a * 2 + 1) <= UBound(Tree) Then
            If Tree(a * 2) <> Nothing Then
                check(a * 2)
            End If
            If Tree(a * 2 + 1) <> Nothing Then
                check(a * 2 + 1)
            End If
        End If
        w = w & Tree(a) & ","
        If a = 1 Then
            Return w
        End If
    End Function
End Class
