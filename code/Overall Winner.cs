using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        string s = Console.ReadLine();
        int t = 0;
        int a = 0;
        for (int i = 0; i < s.Length; i++)
        {
            //偶数個の場合最後は見なくてもも勝負がついている
            if (i == s.Length-1 && s.Length % 2 == 0)
            {
                break;
            }
            if (s[i] == 'T')
            {
                t++;
            }
            else
            {
                a++;
            }
        }
        if (t > a)
        {
            Console.WriteLine("T");
        }
        else
        {
            Console.WriteLine("A");
        }
    }
}