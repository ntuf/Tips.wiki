using System;
using System.Collections.Generic;
class prg{

    static List<int>[] graph;
    static bool[] visited;

    static void AddEdge(int a,int b){
        graph[a].Add(b);
        graph[b].Add(a);
    }
    static void DFS(int node, bool[] visited){
        if(visited[node])return;
        visited[node] = true;
        Console.WriteLine($"visited: {node}");
        
        foreach(var neighbor in graph[node]){
            DFS(neighbor,visited);
        }

    }
    static void Main(){
        graph = new List<int>[4];
        for(int i=0;i<graph.Length;i++){
            graph[i] = new List<int>();
        }
        AddEdge(0,1);
        AddEdge(1,2);
        AddEdge(2,3);
        AddEdge(3,4);

        visited = new bool[graph.Length];
        DFS(0,visited);
    }
}