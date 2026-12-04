
using System;
using System.Collections.Generic;

class Program
{
    static List<int> BFS(Dictionary<int, List<int>> graph, int start, int finish)
    {
        Queue<int> queue = new Queue<int>();
        HashSet<int> visited = new HashSet<int>();
        Dictionary<int, int> parent = new Dictionary<int, int>();

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            if (current == finish)
                break;

            foreach (int neighbor in graph[current])
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    parent[neighbor] = current;
                    queue.Enqueue(neighbor);
                }
            }
        }

        if (!visited.Contains(finish))
            return new List<int>();

        List<int> path = new List<int>();
        int vertex = finish;

        while (vertex != start)
        {
            path.Add(vertex);
            vertex = parent[vertex];
        }

        path.Add(start);
        path.Reverse();

        return path;
    }

    static void Main()
    {
        Dictionary<int, List<int>> graph =
            new Dictionary<int, List<int>>()
        {
            { 1, new List<int> { 2, 3 } },
            { 2, new List<int> { 1, 4, 5 } },
            { 3, new List<int> { 1, 5 } },
            { 4, new List<int> { 2, 6 } },
            { 5, new List<int> { 2, 3, 6 } },
            { 6, new List<int> { 4, 5 } }
        };

        Console.Write("Введите начальную вершину: ");
        int start = int.Parse(Console.ReadLine());

        Console.Write("Введите конечную вершину: ");
        int finish = int.Parse(Console.ReadLine());

        List<int> path = BFS(graph, start, finish);

        if (path.Count == 0)
        {
            Console.WriteLine("Путь не найден!");
        }
        else
        {
            Console.WriteLine("Кратчайший путь:");
            Console.WriteLine(string.Join(" -> ", path));
            Console.WriteLine("Длина пути: " + (path.Count - 1));
        }
    }
}
