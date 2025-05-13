using System;
using System.Linq;
class pgm{
    static void Main(string[] Args){
        int n = int.Parse(Console.ReadLine());
        int[,] txy = new int[n,3];
        for(int i=0;i<n;i++){
            string[] strArray = Console.ReadLine().Split(" ");

            for(int j=0;j<strArray.Length;j++){
                txy[i,j] = int.Parse(strArray[j]);
            }
        }
        for(int i=0;i<n;i++){
            int t = txy[i,0];
            int x = txy[i,1];
            int y = txy[i,2];
        }
    }
}