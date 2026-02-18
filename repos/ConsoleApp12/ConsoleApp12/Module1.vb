Imports System.Data.SqlClient

Module Module1

    Sub Main()
        Dim totalmarks, rawscore, percentage As Double
        Console.WriteLine("what are the total marks")
        totalmarks = Console.ReadLine()
        Console.WriteLine("what is the rawscore")
        rawscore = Console.ReadLine()
        percentage = (rawscore / totalmarks) * 100
        Console.WriteLine("percentage is: " & percentage & "%")
        Console.ReadLine()

    End Sub

End Module
