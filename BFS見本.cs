using System;
using System.Collections.Generic;

class Program
{
    static List<int>[] graph;
    static bool[] visited;
    static void BFS(int start){
        var queue = new Queue<int>();
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            int node = queue.Dequeue();
            if (visited[node]) continue;
            visited[node] = true;
            Console.WriteLine($"visited: {node}");
            foreach (var neighbor in graph[node])
            {
                if (!visited[neighbor])
                    queue.Enqueue(neighbor);
            }
        }
    }
    static void Set(int a,int b){
        graph[a].Add(b);
        graph[b].Add(a);
    }
    static void Main(){
        int n = 4;
        graph = new List<int>[n];
        visited = new bool[n];
        for (int i = 0; i < n; i++)
            graph[i] = new List<int>();
        Set(0,1);
        Set(1,2);
        Set(2,3);
        BFS(0);  
    }
}
