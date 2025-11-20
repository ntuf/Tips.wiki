using System;
using System.Linq;
using System.Collections.Generic;
class pgm{
    static void Main(string[] args){
        int n = int.Parse(Console.ReadLine());
        List<int> lista = Console.ReadLine().Split(" ").Select(int.Parse).ToList();
        int alice =0 ,bob = 0;
        bool flg = true;
        while(lista.Count>0){
            int max=lista.Max();
            if (flg) {
                alice += max;
            }else{
                bob += max;
            }
            lista.RemoveAt(lista.IndexOf(lista.Max()));
            flg = flg ? false : true;
        }
        Console.WriteLine(Math.Abs(alice-bob));
    }
}