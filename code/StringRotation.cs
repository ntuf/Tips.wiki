using System;

class Program
{
    static void Main()
    {
        int T = int.Parse(Console.ReadLine());
        for (int t = 0; t < T; t++)
        {
            int n = int.Parse(Console.ReadLine());
            string s = Console.ReadLine();
            // Step 1: 削除位置を探す
            int removeIndex = n - 1;
            for (int i = 0; i < n - 1; i++)
            {
                if (s[i] > s[i + 1])
                {
                    removeIndex = i;
                    break;
                }
            }
            char removed = s[removeIndex];
            string rest = s.Remove(removeIndex, 1);
            // Step 2: 挿入位置を探す
            int insertIndex = 0;
            while (insertIndex < rest.Length && rest[insertIndex] <= removed)
                insertIndex++;
            string result = rest.Insert(insertIndex, removed.ToString());
            Console.WriteLine(result);
        }
    }
}