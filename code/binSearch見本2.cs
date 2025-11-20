using System;

class Program
{
    static int BinarySearch(int[] array, int target)
    {
        int left = 0;
        int right = array.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (array[mid] == target)
                return mid; // ターゲットが見つかった場合のインデックス

            if (array[mid] < target)
                left = mid + 1; // 右半分を探索
            else
                right = mid - 1; // 左半分を探索
        }

        return -1; // 見つからなかった場合
    }

    static void Main()
    {
        int[] sortedArray = { 1,3,6,8,9 };
        int target = 4;

        int result = BinarySearch(sortedArray, target);

        if (result != -1)
            Console.WriteLine($"値 {target} はインデックス {result} にあります。");
        else
            Console.WriteLine($"値 {target} は見つかりませんでした。");
    }
}
