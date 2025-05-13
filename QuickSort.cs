using System;

class Program
{
    static void QuickSort(int[] arr, int left, int right)
    {
        if (left >= right) return;
        int pivot = arr[(left + right) / 2];
        int i = left, j = right;
        while (i <= j)
        {
            while (arr[i] < pivot) i++;
            while (arr[j] > pivot) j--;
            if (i <= j)
            {
                (arr[i], arr[j]) = (arr[j], arr[i]);
                i++; j--;
            }
        }
        QuickSort(arr, left, j);
        QuickSort(arr, i, right);
    }

    static void Main()
    {
        int[] arr = { 5, 2, 9, 1, 5, 6 };
        QuickSort(arr, 0, arr.Length - 1);
        Console.WriteLine(string.Join(" ", arr));
    }
}