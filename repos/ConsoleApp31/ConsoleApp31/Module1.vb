Imports System.Console
Module Module1

    Sub Main()
        Dim stopwatch As Stopwatch = Stopwatch.StartNew()
        For i As Integer = 1 To 10000
            WriteLine(i)
        Next
        stopwatch.Stop()
        WriteLine("time taken:" & stopwatch.Elapsed.Seconds & "s")
        ReadLine()
    End Sub

End Module
