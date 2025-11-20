using System;

class prg{

    static void Main(){
        int[] arr = {4,6,9,10,12,45};
        int target = int.Parse(Console.ReadLine());
        if(Array.BinarySearch(arr,target)<0){
            Console.WriteLine("見つかりませんでした");
        }else{
            Console.WriteLine("見つかりました");
        }
    }
}