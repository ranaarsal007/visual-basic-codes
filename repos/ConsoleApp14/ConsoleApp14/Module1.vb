Module Module1

    Sub Main()
        Dim radius, height, openarea, closedarea, volume As Double
        Console.WriteLine("Enter the radius of the cylinder:")
        radius = Console.ReadLine()
        Console.WriteLine("Enter the height of the cylinder:")
        height = Console.ReadLine()
        openarea = Math.PI * 2 * radius * height
        closedarea = 2 * Math.PI * radius * (radius + height)
        volume = Math.PI * Math.Pow(radius, 2) * height
        Console.WriteLine("Area of open cylinder: " & openarea)
        Console.WriteLine("Area of closed cylinder: " & closedarea)
        Console.WriteLine("Volume of cylinder: " & volume)
        Console.ReadLine()

    End Sub

End Module
