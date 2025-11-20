using System;
using System.Collections.Generic;
class Program{
    static List<int>[] graph;
    static bool[] visited;
    static void DFS(int start){
        var stack = new Stack<int>();
        stack.Push(start);
        while(stack.Count>0){
            var node = stack.Pop();
            if(visited[node]) continue;
            visited[node] = true;
            Console.WriteLine($"visited:{node}");
            foreach(var neighbor in graph[node]){
                if(!visited[neighbor]) stack.Push(neighbor);
            }
        }
    }
    static void Set(int a,int b){
        graph[a].Add(b);
        graph[b].Add(a);
    }
    static void Main(){
        graph = new List<int>[4];
        for(int i=0;i<graph.Length;i++){
            graph[i] = new List<int>();
        }
        visited = new bool[graph.Length];
        Set(0,1);
        Set(1,3);
        //Set(3,2);
        DFS(int.Parse(Console.ReadLine()));
    }
}