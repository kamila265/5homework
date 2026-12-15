using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("ДЗ 6.2");
        var a = new LinkedList<LinkedList<int>>();
        a.AddLast(new LinkedList<int>(new[] { 1, 2 }));
        a.AddLast(new LinkedList<int>(new[] { 3, 4 }));

        var b = new LinkedList<LinkedList<int>>();
        b.AddLast(new LinkedList<int>(new[] { 5, 6 }));
        b.AddLast(new LinkedList<int>(new[] { 7, 8 }));

        var result = Multiply(a, b);
        Print(result);
    }

    static LinkedList<LinkedList<int>> Multiply(LinkedList<LinkedList<int>> a, LinkedList<LinkedList<int>> b)
    {
        int n = a.Count;
        var res = new LinkedList<LinkedList<int>>();
        var rowA = a.First;

        for (int i = 0; i < n; i++)
        {
            var newRow = new LinkedList<int>();
            var colBIndex = 0;
            for (int j = 0; j < n; j++)
            {
                int sum = 0;
                var rowB = b.First;
                var colIndex = j;
                while (rowB != null)
                {
                    var node = rowB.Value.First;
                    for (int k = 0; k < colIndex; k++) node = node.Next;
                    var nodeA = rowA.Value.First;
                    for (int k = 0; k < colBIndex; k++) nodeA = nodeA.Next;
                    sum += nodeA.Value * node.Value;
                    rowB = rowB.Next;
                }
                newRow.AddLast(sum);
            }
            res.AddLast(newRow);
            rowA = rowA.Next;
        }
        return res;
    }

    static void Print(LinkedList<LinkedList<int>> matrix)
    {
        foreach (var row in matrix)
        {
            foreach (var val in row) Console.Write(val + "\t");
            Console.WriteLine();
        }
    }
}