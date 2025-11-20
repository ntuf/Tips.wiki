using System;
using System.Collections.Generic;
using System.Linq;
class Program{
    static char[] t;    
    static char[] a;
    static void Main()
    {
        bool value = false;
        int n = int.Parse(Console.ReadLine());
        t = Console.ReadLine().ToCharArray();
        a = Console.ReadLine().ToCharArray();
        for (int i = 0; i < n - 1; i++)
        {
            if (t[i] == a[i]) value = true;
        }
        if (value) {
            Console.WriteLine("Yes");
        } else {
            Console.WriteLine("No");
        }
    }
}