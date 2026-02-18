Imports System.CodeDom
Imports System.Console

Module Module1
    Dim newnode



    Class node
        Private leftpointer As Integer
        Private data As Integer
        Private rightpointer As Integer
        Sub New(pdata)
            leftpointer = -1
            rightpointer = -1
            data = pdata
        End Sub
        Function getleft()
            Return leftpointer
        End Function
        Function getright()
            Return rightpointer
        End Function
        Function getdata()
            Return data
        End Function
        Sub setleft(newleftptr)
            leftpointer = newleftptr
        End Sub
        Sub setright(newrightptr)
            rightpointer = newrightptr
        End Sub
        Sub setdata(newdata)
            data = newdata
        End Sub
    End Class
    Class treeclass
        Private tree(20) As node
        Private firstnode As Integer
        Private numbernodes As Integer
        Sub New()
            firstnode = -1
            numbernodes = 0
            For i = 0 To 19
                tree(i) = New node(-1)
            Next i
        End Sub
        Sub insertnode(newnode)
            Dim accessnode, previous As Integer
            Dim direction As String
            If numbernodes = 0 Then
                tree(numbernodes) = newnode
                numbernodes = numbernodes + 1
                firstnode = 0
            Else
                tree(numbernodes) = newnode
                accessnode = firstnode
                direction = " "
                While accessnode <> -1
                    previous = accessnode
                    If newnode.getdata() < tree(accessnode).getdata() Then
                        accessnode = tree(accessnode).getleft()
                        direction = "left"
                    ElseIf newnode.getdata() > tree(accessnode).getdata() Then
                        accessnode = tree(accessnode).getright
                        direction = "right"

                    End If
                End While
                If direction = "left" Then
                    tree(previous).setleft(numbernodes)
                Else
                    tree(previous).setright(numbernodes)
                End If
                numbernodes += 1
            End If
        End Sub
        Sub outputtree()
            If numbernodes = 0 Then
                WriteLine("no nodes")
            Else
                For i = 0 To numbernodes - 1
                    WriteLine(tree(i).getleft() & " " & tree(i).getdata() & " " & tree(i).getright())
                Next
            End If
        End Sub
    End Class
    Sub Main()
        Dim thetree As treeclass = New treeclass()
        thetree.insertnode(newnode(10))
        thetree.insertnode(newnode(11))
        thetree.insertnode(newnode(5))
        thetree.insertnode(newnode(1))
        thetree.insertnode(newnode(20))
        thetree.insertnode(newnode(7))
        thetree.insertnode(newnode(15))
        thetree.outputtree()



    End Sub

End Module
