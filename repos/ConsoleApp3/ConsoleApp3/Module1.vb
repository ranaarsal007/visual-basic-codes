Module Module1

    Sub Main()
        Dim random As New Random()
        Dim number As Integer
        Do
            number = random.Next(1, 7)
            Console.WriteLine("generated:" & number)
        Loop Until number = 6
        Console.ReadLine()
    End Sub

End Module
