using System;
using System.Collections.Generic;
using System.Linq;
class Program
{
    static void Main()
    {
        int[] num = new int[2];
        num = Console.ReadLine().Split(" ").Select(int.Parse).ToArray();
        int x = num[0];
        int y = num[1];
        int result = (x + y) % 12;
        if (result == 0) result = 12;
        Console.WriteLine(result);
    }
}