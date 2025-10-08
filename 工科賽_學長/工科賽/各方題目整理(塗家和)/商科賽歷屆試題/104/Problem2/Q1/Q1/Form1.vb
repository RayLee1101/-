Public Class Form1
    Dim Data(), g, ip
    Dim che() As Boolean
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim w
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For s = 1 To 2
            Dim k : Input(s, k)
            For r = 1 To k
                Dim meta As String
                Dim a, b
                Input(s, meta) : Input(s, a) : Input(s, b)
                Dim ss = Len(meta)
                ReDim Data(n(ss) + 1)
                ReDim che(n(ss) + 1)
                g = Len(meta)
                ip = 1
                Call p()
                w = w & Val(Data(a)) + Val(Data(b)) & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
    Private Sub p()
        If Len(Data(ip)) = g Then
            ip += 1
        End If
        For i = 1 To g
            If che(i) = False Then
                If Len(Data(ip)) = 0 And ip <> 1 Then
                    Dim o = 0
                    For j = 1 To g
                        If che(j) = True Then
                            o += 1
                        End If
                        Data(ip) = Mid(Data(ip - 1), 1, o)
                    Next
                End If
                Data(ip) = Data(ip) & i

                che(i) = True
                Call p()
                che(i) = False
            End If
        Next
    End Sub
    Function n(ByVal a As Integer)
        Dim ans = 1
        For i = 1 To a
            ans *= i
        Next
        Return ans
    End Function
End Class
