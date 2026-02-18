Imports System.Runtime.Remoting.Channels

Module Module1

    Sub Main()
        Dim length, width, depth, volume As Double
        Console.WriteLine("enter the length of pool")
        length = Console.ReadLine()
        Console.WriteLine("enter the width of pool")
        width = Console.ReadLine()
        Console.WriteLine("enter the depth of pool")
        depth = Console.ReadLine()
        volume = length * width * depth
        Console.WriteLine("the volume of the pool is " & volume)
        Console.ReadLine()






    End Sub

End Module
