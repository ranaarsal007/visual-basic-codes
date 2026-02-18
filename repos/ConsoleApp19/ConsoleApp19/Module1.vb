Module Module1

    Sub Main()
        Dim monthNames() As String = {"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"}
        Dim monthNumber As Integer

        Console.Write("Enter a number between 1 and 12: ")
        monthNumber = Convert.ToInt32(Console.ReadLine())

        For i As Integer = 1 To 12
            If monthNumber = i Then
                Console.WriteLine("The month is: " & monthNames(i - 1))
                Exit For
            End If
        Next

        If monthNumber < 1 Or monthNumber > 12 Then
            Console.WriteLine("Error: Please enter a valid number between 1 and 12.")
        End If

        Console.ReadLine()
    End Sub

End Module
