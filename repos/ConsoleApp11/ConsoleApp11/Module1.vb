Module Module1

    Sub Main()
        Dim radius, area, circumference As Double
        Console.WriteLine("enter the radius")
        radius = Console.ReadLine()
        area = Math.PI * radius * radius
        circumference = 2 * Math.PI * radius
        Console.WriteLine("the area is: " & area)
        Console.WriteLine("the circumference is: " & circumference)
        Console.ReadLine()
    End Sub

End Module
