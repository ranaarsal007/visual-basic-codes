Module Module1

    Sub Main()
        Dim rand As New Random()

        For i As Integer = 1 To 6

            Dim randomNumber As Integer = rand.Next(5, 11)
            Console.WriteLine(randomNumber)
        Next
        Console.ReadLine()
    End Sub

End Module
