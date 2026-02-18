Imports System.Console
Module Module1

    Sub Main()
        Dim num As Integer = 100
        Dim count As Integer = 0
        Do While num <= 200
            If num Mod 10 = 7 Then
                WriteLine(num)
                count += 1
            End If
            num += 1
        Loop

        WriteLine("total count of values ending with 7 : " & count)
        ReadLine()
    End Sub

End Module
