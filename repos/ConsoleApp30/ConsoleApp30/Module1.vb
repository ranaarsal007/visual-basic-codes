Imports System.Console
Module Module1

    Sub Main()
        Dim num1, num2, product As Double
        WriteLine("please enter the first number ")
        num1 = Convert.ToDouble(Console.ReadLine())
        WriteLine("please enter the second number ")
        num2 = Convert.ToDouble(Console.ReadLine())
        product = num1 * num2
        WriteLine("the product of {0} and {1} is: {2:f2}", num1, num2, product)
        WriteLine("press any key to exit")
        ReadKey()
    End Sub

End Module
