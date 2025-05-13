using System;
class pgm{
    static void Main(string[] args){
        string s = Console.ReadLine();
        s = s.Replace("eraser", "");
        if(judge(s)){ return; }
        s = s.Replace("erase", "");
        if(judge(s)){ return; }
        s = s.Replace("dreamer", "");
        if(judge(s)){ return; }        
        s = s.Replace("dream", "");
        if(judge(s)){ return; }
        Console.WriteLine("NO");
    }
    static bool judge(string s){
        if(s == ""){
            Console.WriteLine("YES");
            return true;
        }else{
            return false;
        }
    }
}