Imports System.Console
Module Module1

    Sub Main()
        Dim hoursworked, hourlyrate, grosspay As Double
        WriteLine("enter the number of hours worked this week:")
        hoursworked = ReadLine()
        If hoursworked < 0 Or hoursworked > 60 Then
            Console.WriteLine("Error: The number of hours worked must be between 0 and 60.")
            Return
        End If
        Console.Write("Enter your hourly rate of pay: ")
        hourlyrate = Convert.ToDouble(Console.ReadLine())
        If hoursworked > 40 Then
            Dim overtimeHours As Double = hoursworked - 40
            grosspay = (40 * hourlyrate) + (overtimeHours * hourlyrate * 1.5)
        Else
            grosspay = hoursworked * hourlyrate
        End If
        WriteLine("Gross pay: " & grosspay.ToString("C2"))
        ReadLine()
    End Sub

End Module
