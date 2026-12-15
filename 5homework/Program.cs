using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 4");
        var graph = new Dictionary<int, List<int>>
        {
            { 1, new List<int>{ 2, 3 } },
            { 2, new List<int>{ 4 } },
            { 3, new List<int>{ 4, 5 } },
            { 4, new List<int>{ 6 } },
            { 5, new List<int>{ 6 } },
            { 6, new List<int>() }
        };

        var path = BfsShortestPath(graph, 1, 6);
        Console.WriteLine("Кратчайший путь: " + string.Join(" -> ", path));
    }

    static List<int> BfsShortestPath(Dictionary<int, List<int>> graph, int start, int end)
    {
        var queue = new Queue<int>();
        var parent = new Dictionary<int, int>();
        queue.Enqueue(start);
        parent[start] = -1;

        while (queue.Count > 0)
        {
            int node = queue.Dequeue();
            if (node == end) break;

            foreach (var neighbor in graph[node])
            {
                if (!parent.ContainsKey(neighbor))
                {
                    parent[neighbor] = node;
                    queue.Enqueue(neighbor);
                }
            }
        }

        if (!parent.ContainsKey(end)) return new List<int>();

        var path = new List<int>();
        for (int at = end; at != -1; at = parent[at]) path.Add(at);
        path.Reverse();
        return path;
    }
}