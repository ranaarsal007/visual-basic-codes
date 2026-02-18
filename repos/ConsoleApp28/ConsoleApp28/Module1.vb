Imports System.Console
Imports System.Diagnostics
Module Module1
    Sub Main()
        Dim stopwatch As New Stopwatch()
        stopwatch.Start()
        For i As Integer = 1 To 10000
            If i Mod 2 = 0 Then
                WriteLine()

            End If
        Next
        stopwatch.Stop()
        WriteLine("excution time:" & stopwatch.Elapsed.TotalSeconds & "s")
        ReadLine()
    End Sub

End Module
