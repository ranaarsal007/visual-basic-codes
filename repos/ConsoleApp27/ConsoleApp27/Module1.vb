Module Module1

    Sub Main()

        Dim stopwatch As Stopwatch = Stopwatch.StartNew()

        For i As Integer = 1 To 1000000
            Console.WriteLine(i)
        Next

        stopwatch.Stop()
        Console.WriteLine("Time taken: " & stopwatch.Elapsed.TotalMilliseconds & " ms")
        Console.ReadLine()
    End Sub

End Module
