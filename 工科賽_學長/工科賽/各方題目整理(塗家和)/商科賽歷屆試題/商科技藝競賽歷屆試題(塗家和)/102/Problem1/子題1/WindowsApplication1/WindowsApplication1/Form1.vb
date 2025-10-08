
Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim a, b, r
        Dim D(5) As String
        Dim C(5, 10)
        r = 0
        FileOpen(1, "in1.txt", OpenMode.Input)
        Input(1, a)
        For i = 1 To a
            Input(1, D(i))
        Next
        FileClose(1)
        For i = 1 To a
            b = Len(D(i))
            For j = 0 To b - 1
                For k = 48 To 57
                    If Asc(D(i)(j)) = k Then
                        C(i, k - 48) = 1
                    End If
                Next
            Next
        Next
        For i = 1 To a
            For j = 0 To 9
                If C(i, j) = 1 Then
                    My.Computer.FileSystem.WriteAllText("out.txt", j, True)
                    r = 1
                End If
            Next
            If r = 0 Then
                My.Computer.FileSystem.WriteAllText("out.txt", "N", True)
            End If
            My.Computer.FileSystem.WriteAllText("out.txt", vbNewLine, True)
            r = 0
        Next
        My.Computer.FileSystem.WriteAllText("out.txt", vbNewLine, True)
        FileOpen(1, "in2.txt", OpenMode.Input)
        For i = 1 To 5
            For j = 0 To 10
                C(i, j) = 0
            Next
        Next
        Input(1, a)
        For i = 1 To a
            Input(1, D(i))
        Next
        FileClose(1)
        For i = 1 To a
            b = Len(D(i))
            For j = 0 To b - 1
                For k = 48 To 57
                    If Asc(D(i)(j)) = k Then
                        C(i, k - 48) = 1
                    End If
                Next
            Next
        Next
        For i = 1 To a
            For j = 0 To 9
                If C(i, j) = 1 Then
                    My.Computer.FileSystem.WriteAllText("out.txt", j, True)
                    r = 1
                End If
            Next
            If r = 0 Then
                My.Computer.FileSystem.WriteAllText("out.txt", "N", True)
            End If
            My.Computer.FileSystem.WriteAllText("out.txt", vbNewLine, True)
            r = 0
        Next

    End Sub
End Class
