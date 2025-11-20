using System;
using System.Collections.Generic;
class Program{
    static List<int>[] graph;
    static bool[] visited;
    static void Main(){
        graph = new List<int>[6];
        for(int i=0;i<graph.Length;i++){
            graph[i] = new List<int>();
        }
        visited = new bool[6];
        Set(0,2);
        Set(3,4);
        Set(4,5);
        DFS(int.Parse(Console.ReadLine()));
    }
    static void Set(int a, int b){
        graph[a].Add(b);
        graph[b].Add(a);
    }
    static void DFS(int node){
        if(visited[node]) return;
        visited[node] = true;
        Console.WriteLine($"visited:{node}");
        foreach(var neighbor in graph[node]){
            DFS(neighbor);
        }
    }
}