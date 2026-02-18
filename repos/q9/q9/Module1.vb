Imports System.Console
Module Module1

    Sub Main()
        Dim result(99) As Double
        Dim total As Double = 0
        Dim zerocount As Double = 0
        Dim average As Double
        Dim rand As New Random()
        For i As Integer = 0 To 99
            result(i) = Math.Round(rand.NextDouble() * 10, 2)
            If i Mod 10 = 0 Then result(i) = 0
            total += result(i)
            If result(i) = 0 Then
                zerocount += 1
            End If
        Next
        average = total / 100
        WriteLine("The average value is: " & average)
        WriteLine("The number of zero values is: " & zerocount)
        ReadLine()

    End Sub

End Module
