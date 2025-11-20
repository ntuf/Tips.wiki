using System;
using System.Collections.Generic;

class prg{
    static List<int>[] graph;
    static bool[] visited;
    static void set(int a ,int b){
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
    static void Main(){
        graph = new List<int>[4];
        for(int i=0;i<graph.Length;i++){
            graph[i] = new List<int>();
        }
        visited = new bool[4];
        set(1,2);
        set(2,3);
        dfs(int.Parse(Console.ReadLine()));
    }
}