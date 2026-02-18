Imports System.Console
Module Module1
    Dim arraydata() As Integer = {10, 5, 6, 7, 1, 12, 13, 15, 21, 8}
    Function linearsearch(x As Integer) As Boolean
        For Each value In arraydata
            If value = x Then
                Return True
            End If
        Next
        Return False
    End Function
    Sub Main()
        WriteLine("array data: " & String.Join(", ", arraydata))
        ReadLine()
        WriteLine("enter a number to search: ")
        Dim x As Integer = ReadLine()
        If linearsearch(x) Then
            WriteLine("number found in the array")
        Else
            WriteLine("number not found in the array")
        End If
        readline()

    End Sub

End Module
