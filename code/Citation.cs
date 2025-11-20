using System;
using System.Collections.Generic;
using System.Linq;
class Program
{
    static int[] values;
    static int maxValue;

    static int maxCount;
    static void Main()
    {
        int size = int.Parse(Console.ReadLine());
        values = Console.ReadLine().Split(" ").Select(int.Parse).ToArray();
        foreach (var b in values)
        {
            int count = 0;
            //Console.WriteLine($"base:{b}");
            foreach (int target in values)
            {
                //Console.WriteLine($"target:{target}");
                if (b <= target)
                {
                    count += 1;
                    //Console.WriteLine($"count:{count}");
                    //カウントが基数以上
                    //基数が今までの最大値より大きい
                    //今までの最大カウントより大きい
                    if (b <= count && maxValue < b && maxCount <= count)
                    {
                        maxValue = b;
                        maxCount = count;
                        //Console.WriteLine($"maxValue:{maxValue}");
                        //Console.WriteLine($"maxCount:{maxCount}");
                    }
                }
            }
        }
        Console.WriteLine(maxValue);
    }
}