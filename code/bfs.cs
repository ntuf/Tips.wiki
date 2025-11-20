using System;
using System.Collections.Generic;
class Program{
    static List<int>[] graph;
    static bool[] visited;
    static void Main(){
        graph = new List<int>[5];
        for(int i=0;i<graph.Length;i++){
            graph[i] = new List<int>();
        }
        visited =  new bool[5];
        Set(0,1);
        Set(1,3);
        BFS(0);
    }
    static void BFS(int start){
        var queue = new Queue<int>();
        queue.Enqueue(start);
        while(queue.Count>0){
            int node = queue.Dequeue();
            if(visited[node])continue;
            visited[node] = true;
            Console.WriteLine($"visited:{node}");
            foreach(var neighbor in graph[node]){
                if(!visited[neighbor]) queue.Enqueue(neighbor);
            }
        }
    }
    static void Set(int a, int b){
        graph[a].Add(b);
        graph[b].Add(a);
    }
}