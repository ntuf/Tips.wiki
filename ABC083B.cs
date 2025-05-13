using System;
class Pgm{
    static void Main(string[] args){
        string[] input = Console.ReadLine().Split(" ");
        int n = int.Parse(input[0]);
        int a = int.Parse(input[1]);
        int b = int.Parse(input[2]);
        int sum = 0;
        for (int i=1;i<=n;i++){
            string str = i.ToString();
            int ketasum = 0;
            for (int j=0;j<str.Length;j++){
                ketasum += int.Parse(str.Substring(j,1));
            }
            if (a<=ketasum && ketasum<=b){
                sum += i;
            }
        }
        Console.WriteLine(sum);
    }
}