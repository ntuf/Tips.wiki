using System;
class Program
{
    static int[] values = { 2, 5, 6, 8 };
    static void Main()
    {
        int target = int.Parse(Console.ReadLine());
        if (BinarySearch(target))
        {
            Console.WriteLine("存在しました");
        }
        else
        {
            Console.WriteLine("存在しませんでした");
        }
    }
    static bool BinarySearch(int target)
    {
        int l = 0;
        int r = values.Length;
        while (l <= r)
        {
            int mid = l + (r - l) / 2;
            if (values[mid] == target)
            {
                return true;
            }
            else if (values[mid] > target)
            {
                r = l - 1;
            }
            else if (values[mid] < target)
            {
                 l = r + 1;
            }
        }
        return false;
    }
}