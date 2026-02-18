Module Module1

    Sub Main()
        Console.WriteLine("{0,-10} {1,-15}", "Number", "Square of Number")
        For i As Integer = 1 To 12
            Console.WriteLine("{0,-10} {1,-15}", i, i * i)
        Next
        Console.ReadLine()
    End Sub

End Module
