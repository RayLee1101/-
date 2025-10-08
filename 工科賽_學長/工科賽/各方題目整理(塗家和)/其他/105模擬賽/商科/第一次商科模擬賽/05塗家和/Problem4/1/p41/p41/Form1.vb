Public Class Form1
    Dim tree(), w, p
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For ss = 1 To 2
            Dim a
            Input(ss, a)
            For k = 1 To a
                Dim b
                Input(ss, b)
                Dim data(b)
                For i = 1 To b
                    Input(ss, data(i))
                Next
                ReDim tree(2 ^ (b + 1) - 1)
                tree(1) = data(1)
                For j = 2 To b
                    make(data(j), 1)
                Next
                While tree(1) <> Nothing
                    Call visit(1)
                End While
                w = w & Mid(p, 1, Len(p) - 1) & vbNewLine
                p = ""
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
        FileClose(1)
        FileClose(2)
        FileClose(3)
    End Sub
    Sub make(ByVal a As Integer, ByVal b As Integer)
        If tree(b) = Nothing Then
            tree(b) = a
        Else
            If a >= tree(b) Then
                make(a, b * 2 + 1)
            Else
                make(a, b * 2)
            End If
        End If
    End Sub
    Sub visit(ByVal a As Integer)
        If tree(a * 2) = Nothing And tree(a * 2 + 1) = Nothing Then
            p = p & tree(a) & ","
            tree(a) = Nothing
        ElseIf tree(a * 2) <> Nothing Then
            visit(a * 2)
        ElseIf tree(a * 2 + 1) <> Nothing Then
            visit(a * 2 + 1)
        End If
    End Sub
End Class
