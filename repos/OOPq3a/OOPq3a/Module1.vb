Imports System.Runtime.CompilerServices

Module Module1
    Class IslandClass
        Private Grid(9, 29) As Char
        Public Sub New()
            Const Sand = "."
            For i = 0 To 9
                For j = 0 To 29
                    Grid(i, j) = Sand
                Next
            Next
        End Sub
        Sub DisplayGrid()
            For i = 0 To 9
                For j = 0 To 29
                    Console.Write(island.GetSquare(i, j))
                Next
                Console.WriteLine()
            Next
        End Sub
        Public Sub HideTreasure()
            Const Treasure = "T"
            Dim RandomNumber As New Random
            Dim x, y As Integer
            Do
                x = RandomNumber.Next(0, 10)
                y = RandomNumber.Next(0, 30)
            Loop Until Grid(x, y) <> Treasure
            Grid(x, y) = Treasure
        End Sub
        Public Sub DigHole(x As Integer, y As Integer)
            Const Treasure = "T"
            Const Hole = "O"
            Const Foundtreasure = "X"
            If Grid(x, y) = Treasure Then
                Grid(x, y) = Foundtreasure
            Else
                Grid(x, y) = Hole
            End If
        End Sub
        Sub StartDig()
            Dim x, y As Integer
            Dim Valid = False
            Do
                Console.Write("Position down <0 to 9>? ")
                Try
                    x = CInt(Console.ReadLine())
                    If (x >= 0) And (x <= 9) Then
                        Valid = True
                    End If
                Catch
                    Valid = False
                End Try
            Loop Until Valid
            Valid = False
            Do
                Console.Write("Position across <0 to 29> ? ")
                Try
                    y = Int(Console.ReadLine())
                    If (y >= 0) And (y <= 29) Then
                        Valid = True
                    End If
                Catch
                    Valid = False
                End Try
            Loop Until Valid
            island.DigHole(x, y
End Sub
    End Class


    Sub Main()

        Dim Island As New IslandClass()
        DisplayGrid()
        For Treasure = 1 To 3
            Island.HideTreasure()
        Next
        StartDig()
        DisplayGrid()
    End Sub
End Module
