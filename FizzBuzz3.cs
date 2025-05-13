using System;
class Program {
    static void Main(string[] args){
        for (int i=0;i<=100;i++){
            Console.WriteLine(FizzBuzz(i));
        }
            
    }
    static String FizzBuzz(int i){
        if (i%3==0 && i%5==0){
            return "FizzBuzz";
        }
        if (i%3==0){
            return "Fizz";
        }
        if (i%5==0){
            return "Buzz";
        }
        return i.ToString();
    }
}