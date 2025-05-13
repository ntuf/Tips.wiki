using System;
class program{
    static void Main(string[] args){
        for(int i=1;i<=40;i++){
            Console.WriteLine(Nabeatsu(i));
        }
    }
    ///3の倍数と3のつく数字のときアホになる
    static string Nabeatsu(int i){
        if (i%3==0 || (i/10>=3 && i/10<4) || i%10==3){
            return i.ToString() + "🤪";
        }
        return i.ToString();
    }
}