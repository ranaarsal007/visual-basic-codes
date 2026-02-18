Imports System.Data.SqlTypes

Module Module1

    Sub Main()
        Dim num1, num2, product As Double
        Console.WriteLine("please enter the first number ")
        num1 = Convert.ToDouble(Console.ReadLine())
        Console.WriteLine("please enter the second number ")
        num2 = Convert.ToDouble(Console.ReadLine())
        product = num1 * num2
        Console.WriteLine("the product of {0} and {1} is: {2:f2}", num1, num2, product)
        Console.WriteLine("press any key to exit")
        Console.ReadKey()
    End Sub

End Module
