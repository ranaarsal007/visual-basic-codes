Imports System.Console
Imports System.Net.Security
Module Module1
    Function Isprime(number As Integer) As Boolean
        If number <= 1 Then Return False
        For i As Integer = 2 To Math.Sqrt(number)
            If number Mod i = 0 Then Return False

        Next
        Return True
    End Function
    Sub Main()
        Dim count As Integer = 0
        While True
            Write("enter a integer value : ")
            Dim input As Integer = ReadLine()
            If input < 0 Then Exit While
            If Isprime(input) Then
                count += 1
            End If
        End While
        WriteLine("the number  of isprime values entereed are : " & count)
        ReadLine()
    End Sub

End Module
