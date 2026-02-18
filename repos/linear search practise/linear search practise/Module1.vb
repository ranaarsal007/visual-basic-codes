Imports System.Console
Module Module1
    Dim movies(10) As String
    Dim searchitem As String
    Dim found As Boolean
    Dim movie As String
    Sub main()
        Try
            found = False
            movies(1) = "Alladin"
            movies(2) = " back to the future"
            movies(3) = "dhoom"
            movies(4) = "laila majnu"
            movies(5) = "mogambo"
            movies(6) = "jawan"
            movies(7) = "scream"
            movies(8) = "darde disco"
            movies(9) = " chammak challo"
            movies(10) = "cheeni"
            WriteLine(" what item are you searching for ")
            searchitem = ReadLine()
            For i = 1 To 10
                If searchitem = movies(i) Then
                    found = True
                    movie = movies(i)
                End If
            Next
            If found = True Then
                WriteLine(movie & " was found")
            Else
                WriteLine("movie not found")
            End If
        Catch ex As IndexOutOfRangeException
            WriteLine("An error occurred: Array index out of range.")
        Catch ex As Exception
            WriteLine("An unexpected error occurred: " & ex.Message)
        Finally
            WriteLine("End of search process.")
        End Try
        ReadLine()
    End Sub

End Module
