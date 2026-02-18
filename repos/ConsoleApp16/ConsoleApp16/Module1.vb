Imports System.Console
Module Module1

    Sub Main()
        Dim age As Integer
        WriteLine("enter your age")
        age = ReadLine()
        If age <= 18 Then
            WriteLine("you are underage to drive")
        ElseIf age >= 18 Then
            WriteLine("you are old enough to drive")
        End If
        ReadLine()

    End Sub

End Module
