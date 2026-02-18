Imports System.Console
Module Module1

    Sub Main()
        Dim array(999) As Integer
        Dim rand As New Random()
        For i As Integer = 0 To 999
            array(i) = rand.Next(1, 1001)
        Next
        WriteLine("enter a value to find : ")
        Dim value As Integer = ReadLine()
        Dim found As Boolean = False
        For i As Integer = 0 To 999
            If array(i) = value Then
                WriteLine("value found at position " & i)
                found = True

            End If
        Next
        If Not found Then
            WriteLine("value not found in array.")

        End If
        ReadLine()
    End Sub

End Module
