using System;
class Program{
    static void Main(string[] args){
        string[] input = Console.ReadLine().Split(" ");
        if ( (int.Parse(input[0]) * int.Parse(input[1])) %2==0){
            Console.WriteLine("Even");
        }else{
            Console.WriteLine("Odd");
        }
    }
}