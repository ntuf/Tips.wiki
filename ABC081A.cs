using System;
class Program{
    static void Main(string[] args){
        string input = Console.ReadLine();
        int output = 0;
        for (int i=0;i<input.Length;i++){
            output += int.Parse(input.Substring(i,1));
        }
        Console.WriteLine(output);
    }
}
