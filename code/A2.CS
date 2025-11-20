using System;
using System.Linq;
class Prg{
    static void Main(string[] args){
        string[] strArray = Console.ReadLine().Split(" ").Select(int.Parse).ToArray();
    }    
}