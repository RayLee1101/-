Module Module1
    Dim pi = 3.14
    Dim MetaData(4, 50), nu
    Sub Main()
        While pi = 3.14
            Dim a, b, c
            Call list()
            a = Console.ReadLine()
            If Val(a) = 1 Then
                Call No1()
            ElseIf Val(a) = 2 Then
                Call No2()
            End If
        End While
    End Sub
    Sub list()
        Console.WriteLine("請選擇操作項目：")
        Console.WriteLine("      (1)請輸入模型資料：")
        Console.WriteLine("      (2)計算平均相似度：")
        Console.WriteLine("      (3)顯示個資料相似度：")
        Console.Write("請選擇：")
    End Sub
    Sub No1()
        For i = 1 To 50
            MetaData(1, i) = "" : MetaData(2, i) = "" : MetaData(3, i) = ""
        Next
        Dim a, k1, k2, k3, k4, t
        Console.Write(vbNewLine)
        Console.Write("輸入模型資料，總比數為：")
        a = Console.ReadLine() : a = Val(a)
        Console.Write(vbNewLine & "     序列(x軸)：") : k1 = Console.ReadLine()
        Console.Write(vbNewLine & "數值串列(上限)：") : k2 = Console.ReadLine()
        Console.Write(vbNewLine & "數值串列(中心)：") : k3 = Console.ReadLine()
        Console.Write(vbNewLine & "數值串列(下限)：") : k4 = Console.ReadLine()
        Dim Data1() = Split(k1, " ")
        Dim Data2() = Split(k2, " ")
        Dim Data3() = Split(k3, " ")
        Dim Data4() = Split(k4, " ")
        For i = 0 To a - 1
            MetaData(1, i) = Val(Data2(i))
            MetaData(2, i) = Val(Data3(i))
            MetaData(3, i) = Val(Data4(i))
            MetaData(4, i) = Val(Data1(i))
        Next
        nu = a

        Console.Write(vbNewLine & "繼續：請按1，結束：請按0 ：") : t = Console.ReadLine
        If Val(t) = 0 Then
            pi = 0
        End If
    End Sub
    Sub No2()
        Dim fi, k, sum, t
        Console.Write(vbNewLine & "請輸入「資料串列」檔名：") : fi = Console.ReadLine()
        FileOpen(1, fi, OpenMode.Input)
        Console.Write(vbNewLine & "已開啟「資料串列」檔名：" & fi & vbNewLine)
        k = LineInput(1)
        FileClose(1)
        Dim td() = Split(k, " ")
        For i = 0 To nu - 1
            If Val(td(i)) > MetaData(3, i) And Val(td(i)) < MetaData(1, i) Then
                If Val(td(i)) < MetaData(2, i) Then
                    sum += ((Val(td(i)) - MetaData(3, i)) / (MetaData(2, i) - MetaData(3, i)))
                Else
                    sum += (1 - ((Val(td(i)) - MetaData(2, i)) / (MetaData(1, i) - MetaData(2, i))))
                End If
            End If
        Next
        sum /= nu
        Console.Write(vbNewLine & "平均相似度為：" & sum & vbNewLine)
        Console.Write(vbNewLine & "繼續：請按1，結束：請按0 ：") : t = Console.ReadLine
        If Val(t) = 0 Then
            pi = 0
        End If
    End Sub
End Module
