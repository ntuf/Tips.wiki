using System;
using System.Collections.Generic;
using System.Linq;
class pgm{
    static void Main(string[] args){
        int n = int.Parse(Console.ReadLine());
        int count = 0;
        List<int> list = new List<int>();
        for (int i=0;i<n;i++){
            list.Add(int.Parse(Console.ReadLine()));
        }
        int e = 0;
        while(list.Count>0)
        {
            int value = list.Min();
            if(e < value){
                e = value;
                count += 1; 
            }
            list.RemoveAt(list.IndexOf(list.Min()));
        }
        Console.WriteLine(count);
    }
}