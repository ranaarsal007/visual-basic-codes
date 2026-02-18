Module MarathonTimeTracker
    Sub Main()

        Console.WriteLine("Enter race time (hours, minutes, seconds):")
        Console.Write("Hours: ")
        Dim hours As Integer = Convert.ToInt32(Console.ReadLine())
        Console.Write("Minutes: ")
        Dim minutes As Integer = Convert.ToInt32(Console.ReadLine())
        Console.Write("Seconds: ")
        Dim seconds As Integer = Convert.ToInt32(Console.ReadLine())
        Dim raceTimeInSeconds As Integer = (hours * 3600) + (minutes * 60) + seconds
        Console.WriteLine("Race time in seconds: " & raceTimeInSeconds)
        Console.Write("Enter current personal best time (in seconds): ")
        Dim personalBestTime As Integer = Convert.ToInt32(Console.ReadLine())
        Dim message As String
        If raceTimeInSeconds < personalBestTime Then
            message = "New personal best time"
        ElseIf raceTimeInSeconds = personalBestTime Then
            message = "Equals personal best time"
        Else
            message = "Personal best time is unchanged"
        End If
        Console.WriteLine(message)
    End Sub
End Module

