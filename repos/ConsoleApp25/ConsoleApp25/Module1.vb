Imports System.Console
Module Module1

    Sub Main()
        WriteLine("enter a number :")
        Dim number As Integer = ReadLine()

        For i As Integer = 1 To number
            WriteLine(i & "squared =" & (i * i))
        Next
        ReadLine()
    End Sub

End Module
