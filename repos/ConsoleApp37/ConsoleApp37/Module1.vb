Imports System.IO
Imports System.Console4

Module Module1
    Public Class tree
        Private treename As String
        Private heightgrowth As Integer
        Private maxheight As Integer
        Private maxwidth As Integer
        Private evergreen As String

        Public Sub New(ByVal treename As String, ByVal heightgrowth As Integer, ByVal maxheight As Integer, ByVal maxwidth As Integer, ByVal evergreen As String)
            Me.treename = treename
            Me.heightgrowth = heightgrowth
            Me.maxheight = maxheight
            Me.maxwidth = maxwidth
            Me.evergreen = evergreen
        End Sub

        Public Function gettreename() As String
            Return treename
        End Function
        Public Function getgrowth() As Integer
            Return heightgrowth
        End Function
        Public Function getmaxheight() As Integer
            Return maxheight
        End Function
        Public Function getmaxwidth() As Integer
            Return maxwidth
        End Function
        Public Function getevergreen() As String
            Return evergreen
        End Function
    End Class

    Function readdata() As tree()
        Dim treeobjects(8) As tree
        Dim textfile As String = "C:\tree.txt"
        Try
            Dim filereader As New System.IO.StreamReader(textfile)
            Dim treedata(8) As String
            Dim treesplit() As String
            For count = 0 To 8
                treedata(count) = filereader.ReadLine()
            Next count
            filereader.Close()
            For x = 0 To 8
                treesplit = treedata(x).Split(",")
                treeobjects(x) = New tree(treesplit(0), Integer.Parse(treesplit(1)), Integer.Parse(treesplit(2)), Integer.Parse(treesplit(3)), treesplit(4).Trim())
            Next x
        Catch ex As Exception
            WriteLine("Invalid file or data format.")
        End Try
        Return treeobjects
    End Function

    Sub printtrees(item As tree)
        Dim final As String = "does not lose its leaves"
        If (item.getevergreen().ToLower() = "no") Then
            final = "loses its leaves each year"
        End If
        WriteLine(item.gettreename() & " has a maximum height of " & item.getmaxheight() & " cm, a maximum width of " & item.getmaxwidth() & " cm, and grows " & item.getgrowth() & " cm a year. It " & final & ".")
    End Sub

    Sub choosetrees(trees() As tree)
        Console.WriteLine("Do you want a tree that loses its leaves (enter lose), or keeps its leaves (enter keep):")
        Dim Evergreen As String = Console.ReadLine()
        Dim keep As String = If(Evergreen.ToLower() = "keep", "yes", "no")

        Dim MaxHeight As Integer
        Console.WriteLine("What is the maximum tree height in cm:")
        While Not Integer.TryParse(Console.ReadLine(), MaxHeight)
            Console.WriteLine("Please enter a valid number for maximum height:")
        End While

        Dim MaxWidth As Integer
        Console.WriteLine("What is the maximum tree width in cm:")
        While Not Integer.TryParse(Console.ReadLine(), MaxWidth)
            Console.WriteLine("Please enter a valid number for maximum width:")
        End While

        Dim Options As New List(Of tree)
        For Each tree In trees
            If tree IsNot Nothing AndAlso tree.getmaxheight() <= MaxHeight AndAlso tree.getmaxwidth() <= MaxWidth AndAlso tree.getevergreen().ToLower() = keep Then
                Options.Add(tree)
                printtrees(tree)
            End If
        Next

        If Options.Count = 0 Then
            Console.WriteLine("No suitable trees found.")
            Return
        End If

        Dim Selected As tree = Nothing
        While Selected Is Nothing
            Console.WriteLine("Enter the name of the tree you want:")
            Dim Choice As String = Console.ReadLine()
            For Each tree In Options
                If tree.gettreename().ToLower() = Choice.ToLower() Then
                    Selected = tree
                    Exit For
                End If
            Next
            If Selected Is Nothing Then
                Console.WriteLine("Tree not found. Try again.")
            End If
        End While

        Console.WriteLine("Enter the starting height of the tree in cm:")
        Dim StartHeight As Integer
        While Not Integer.TryParse(Console.ReadLine(), StartHeight)
            Console.WriteLine("Please enter a valid number for the starting height:")
        End While

        Dim Years As Single = (Selected.getmaxheight() - StartHeight) / Selected.getgrowth()
        Console.WriteLine("Your tree will reach full height in approximately " & Years.ToString("F2") & " years.")
    End Sub

    Sub Main()
        Dim treeobjects() As tree = readdata()
        choosetrees(treeobjects)
        ReadLine()
    End Sub
End Module

