using System;

class prg{
    static void Main(){
        int[] val = {2,4,6,8,12};
        int target = int.Parse(Console.ReadLine());
        if(bs(target, val)){
            Console.WriteLine("ヒットしました");
        }else{
            Console.WriteLine("該当がありませんでした");
        }
    }
    static bool bs(int target, int[] val){
        int l = 0;
        int r = val.Length;
        while(l<=r){
            int mid = l + ((r-l)/2);
            if(val[mid]==target){
                return true;
            }else if(val[mid]>target){
                r=mid-1;
            }else if(val[mid]<target){
                l=mid+1;
            }
        }
        return false;
    }
}