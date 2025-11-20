using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // 入力の1行目を読み取り、N: 点の数, L: 円周の長さ を取得
        var firstLine = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int N = firstLine[0]; // 点の数（1番〜N番）
        int L = firstLine[1]; // 円周の長さ（位置は 0 〜 L-1）
        // 2行目：各点の間の距離（d[0] は点1→点2の距離）を読み取る
        var d = Console.ReadLine().Split().Select(int.Parse).ToArray();
        // 正三角形を作るには、円周Lが3の倍数でなければならない
        if (L % 3 != 0)
        {
            Console.WriteLine(0); // 無理なら0を出力して終了
            return;
        }
        // 正三角形の1辺の長さ（Lを3等分した距離）
        int step = L / 3;
        
        // 各点の位置（mod L で表す）を格納する配列
        long[] pos = new long[N];
        pos[0] = 0; 
        for (int i = 0; i < N-1; i++)
            pos[i+1] = (pos[i] + d[i]) % L;

        // 各位置に何個点があるかを数える辞書（同じ位置に複数点が存在する可能性あり）
        // key  は位置、valueはカウント
        var count = new Dictionary<long, int>();
        foreach (var p in pos)
        {
            if (!count.ContainsKey(p)) count[p] = 0;
            count[p]++;
        }

        long ans = 0; // 正三角形を作れる組の数

        // 現在の位置から三角形ができる次の点までの間だけを見ることで重複を防ぐ
        for (int i = 0; i < step; i++)
        {
            //現在の点で、三角形がいくつ できるかを計算する
            long one = (count.ContainsKey(i)) ? count[i] : 0;
            long two = (count.ContainsKey(i+step)) ? count[i + step] : 0;
            long three = (count.ContainsKey(i + step + step)) ? count[i + step + step] : 0;
            ans += one * two * three;
        }
        
        // 結果を出力（条件を満たす正三角形の個数）
        Console.WriteLine(ans);
    }
}
