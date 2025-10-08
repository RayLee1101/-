Module Module1

    Sub Main()
        Dim code(9), gs(5)
        code(0) = "零" : code(1) = "壹" : code(2) = "貳" : code(3) = "參" : code(4) = "肆"
        code(5) = "伍" : code(6) = "陸" : code(7) = "柒" : code(8) = "仈" : code(9) = "玖"
        gs(1) = "拾" : gs(2) = "佰" : gs(3) = "仟" : gs(4) = "萬" : gs(5) = "億"
        While 1
            Dim n = Val(Console.ReadLine)
            For ss = 1 To n
                Dim k = Console.ReadLine
                k = Val(Mid(k, 2))
                Dim ans = "" : Dim kst = 0 : Dim rps = 0
                For i = 1 To Len(k)
                    Dim s = Mid(k, i, 1)
                    If (Val(s) = 0 And kst = 0) Or (Val(s) <> 0) Then
                        If Val(s) = 0 And kst = 0 And (Len(k) - i) Mod 4 <> 0 Then
                            ans &= code(Val(s))
                        ElseIf Val(s) <> 0 Then
                            ans &= code(Val(s))
                        End If
                        If Val(s) = 0 Then
                            kst = 1
                            If (Len(k) - i) Mod 4 = 0 Then
                                If Len(k) - i = 8 Then
                                    ans &= gs(5)
                                ElseIf Len(k) - i = 4 Then
                                    ans &= gs(4)
                                End If

                            End If
                        Else
                            kst = 0
                            If (Len(k) - i) Mod 4 <> 0 Then
                                ans &= gs((Len(k) - i) Mod 4)
                            Else
                                If Len(k) - i = 8 Then
                                    ans &= gs(5)
                                ElseIf Len(k) - i = 4 Then
                                    ans &= gs(4)
                                End If
                            End If
                        End If
                    End If
                Next
                If kst = 1 And ans(Len(ans) - 1) = "零" Then
                    ans = Mid(ans, 1, Len(ans) - 1)
                End If
                Console.WriteLine(ans & "元整")
            Next
        End While
    End Sub

End Module
