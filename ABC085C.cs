using System;
using System.Linq;
class pgm{
    static void Main(string[] args){
        int[] input = Console.ReadLine().Split(" ").Select(int.Parse).ToArray();
        for(int i=input[0];i>=0;i--){
            for(int j=input[0]-i;j>=0;j--){
                int k = input[0]-(i+j);
                if((i*10000)+(j*5000)+(k*1000)==input[1]){
                    Console.WriteLine(i + " " + j + " " + k);
                    return;
                }            
            }
        }
        Console.WriteLine("-1 -1 -1");
    }
}