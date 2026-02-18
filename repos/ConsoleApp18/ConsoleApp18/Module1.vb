Module Module1

    Sub Main()
        Dim num1 As Double
        Dim num2 As Double
        Dim num3 As Double

        Console.Write("Enter the first number: ")
        num1 = Convert.ToDouble(Console.ReadLine())

        Console.Write("Enter the second number: ")
        num2 = Convert.ToDouble(Console.ReadLine())

        Console.Write("Enter the third number: ")
        num3 = Convert.ToDouble(Console.ReadLine())

        If num1 >= num2 And num1 >= num3 Then
            Console.WriteLine("The largest number is: " & num1)
        ElseIf num2 >= num1 And num2 >= num3 Then
            Console.WriteLine("The largest number is: " & num2)
        Else
            Console.WriteLine("The largest number is: " & num3)
        End If

        Console.ReadLine()
    End Sub

End Module
