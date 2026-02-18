
Imports System.IO
Imports System.Console

Module Module1
    'Q2 a i
    Public Class tree
        Private treename As String
        Private heightgrowth As Integer
        Private maxheight As Integer
        Private maxwidth As Integer
        Private evergreen As String
        Public Sub New(ByVal treename As String, ByVal heightgrowth As Integer, ByVal maxheight As Integer, ByVal maxwidth As Integer, ByVal evergreen As String)
            Me.treename = treename
            Me.heightgrowth = heightgrowth
            Me.maxwidth = maxwidth
            Me.maxheight = maxheight
            Me.evergreen = evergreen
        End Sub
        'q2 a ii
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
    'q 2 b
    Function readdata()
        Dim treeobjects(10) As tree
        Dim textfile As String = "tree.txt"
        Try
            Dim filereader As New System.IO.StreamReader(textfile)
            Dim treedata(10) As String
            Dim treesplit() As String
            For count = 0 To 8
                treedata(count) = filereader.ReadLine()
            Next count
            filereader.Close()
            For x = 0 To 8
                treesplit = treedata(x).Split(",")
                treeobjects(x) = New tree(treesplit(0), Integer.Parse(treesplit(1)), Integer.Parse(treesplit(2)), Integer.Parse(treesplit(3)), treesplit(4))
            Next x
        Catch ex As Exception
            WriteLine("invalid file")
        End Try
        Return treeobjects
    End Function
    Sub printtrees(item)
        Dim final As String = "does not lose its leaves"
        If (item.getevergreen() = "no") Then
            final = "loses its leaves each year"
        End If
        WriteLine(item.gettreename() & "has a minimum height" & item.getmaxheight() & "a maximum width" & item.getmaxwidth() & "and grows" & item.getgrowth() & "cm a year. it" & final)
    End Sub
    Sub choosetrees(trees)
        Console.WriteLine("Do you want a tree that loses its leaves (enter lose), or keeps its leaves (enter keep)")
        Dim Evergreen As String = Console.ReadLine()
        Console.WriteLine("What is the maximum tree height in cm")
        Dim MaxHeight As Integer = Console.ReadLine()
        Console.WriteLine("What is the maximum tree width in cm")
        Dim MaxWidth As Integer = Console.ReadLine()
        Dim Options(0 To 9) As tree
        Dim keep As String
        Dim Valid As Boolean
        Dim Selected As tree
        If Evergreen.ToLower() = "keep" Or Evergreen.ToLower() = "keep leaves" Or
       Evergreen.ToLower() = "keeps its leaves" Then
            keep = "Yes"
        Else
            keep = "No"
        End If
        Dim count As Integer = 0
        For x = 0 To 8
            If trees(x).GetMaxHeight() <= MaxHeight And trees(x).GetMaxWidth() <= MaxWidth And keep = trees(x).GetEvergreen() Then
                Options(count) = trees(x)
                printtrees(trees(x))
                count = count + 1
            End If
        Next x
        If count = 0 Then
            Console.WriteLine("No suitable trees")
        End If
        Valid = False
        Dim Start As Integer
        Dim Years As Single
        Dim Choice As String
        While Valid = False
            Console.WriteLine("Enter the name of the tree you want")
            Choice = Console.ReadLine()
            For X = 0 To count - 1
                If Options(X).gettreename() = Choice Then
                    Valid = True
                    Selected = Options(X)
                    Console.WriteLine("Enter the height of the tree you would like to start with in cm")
                    Start = Console.ReadLine()
                    Years = (Selected.getmaxheight() - Start) / Selected.getgrowth()
                    Console.WriteLine("Your tree should be full height in approximately " & Years & " years")
                End If
            Next X
        End While

    End Sub

    Sub Main()
        Dim treeobjects(10) As tree
        treeobjects = readdata()
        printtrees(treeobjects(0))
        choosetrees(treeobjects)
        ReadLine()
    End Sub


End Module
