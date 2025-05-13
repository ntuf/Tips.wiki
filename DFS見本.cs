using System;
using System.Collections.Generic;

class Program
{
    static List<int>[] graph;

    // 無向辺を追加する関数
    static void AddEdge(int a, int b)
    {
        graph[a].Add(b);
        graph[b].Add(a);  // 無向グラフなので、逆方向にも辺を追加
    }

    // DFS を実行する関数
    static void DFS(int node, bool[] visited)
    {
        if (visited[node]) return;  // すでに訪問済みならスキップ

        visited[node] = true;  // 訪問済みとしてマーク
        Console.WriteLine($"Visited: {node}");  // 訪問ノードを出力

        // 隣接ノードを探索
        foreach (var neighbor in graph[node])
        {
            DFS(neighbor, visited);
        }
    }

    static void Main()
    {
        // グラフの初期化（ノード数を後から決定）
        graph = new List<int>[4];  // 4つのノード
        for (int i = 0; i < graph.Length; i++)  // graph.Lengthでノード数を取得
            graph[i] = new List<int>();

        // 無向辺を追加
        AddEdge(0, 1);
        AddEdge(1, 2);
        AddEdge(2, 3);
        AddEdge(3, 0);

        // DFS 探索
        bool[] visited = new bool[graph.Length];  // 訪問済みノードのフラグ
        DFS(0, visited);  // ノード 0 から探索開始
    }
}
