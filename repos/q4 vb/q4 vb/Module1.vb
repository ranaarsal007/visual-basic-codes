Imports System.Console
Module Module1

    Sub Main()
        Dim Rnum(99) As Integer
        Dim count As Integer = 0
        Dim rand As New Random()
        For i As Integer = 0 To 99
            Rnum(i) = rand.Next(1, 201)
            If Rnum(i) >= 66 AndAlso Rnum(i) <= 173 Then
                count += 1
            End If
        Next

        WriteLine("number of values between 66 and 173 inclusive: " & count)
        ReadLine()
    End Sub

End Module
