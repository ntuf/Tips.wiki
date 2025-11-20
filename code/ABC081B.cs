using System;
using System.Linq;
class Program{
    static void Main(string[] args){
        int n = int.Parse(Console.ReadLine());
        string[] stra = Console.ReadLine().Split(" ");
        int[] arraya = new int[stra.Length];
        for (int i=0;i<stra.Length;i++){
            arraya[i] = int.Parse(stra[i]);
        }
 
        for (int i=0;i<n;i++){
            int num = arraya[i];
            int amari;
            int count = 0;
            while(true){
                amari = num%2;
                if (amari==0){
                    num = num/2;
                    count++;
                }else{
                    break;
                }
            }
            arraya[i] = count;
        }
        Console.WriteLine(arraya.Min());
    }
}