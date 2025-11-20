using System;
using System.Linq;
class Program
{
    static void Main()
    {
        int m = int.Parse(Console.ReadLine());
        int[] a = Console.ReadLine().Split(" ").Select(int.Parse).Distinct().OrderBy(x => x).ToArray();
        Console.WriteLine(a.Length);
        for (int i = 0; i < a.Length; i++)
        {
            if (i != 0)
            {
                Console.Write(" ");
            }
            Console.Write(a[i]);
        }
        ;
        Console.WriteLine("");
    }
}