using System;

class Proram
{
    static void Main()
    {
        Console.WriteLine("Enter a number");
        int num = int.Parse(Console.ReadLine()!);
        bool isPrime = true;

        for(int i=2; i < num; i++)
        {
            if(num % i == 0)
            {
                isPrime = false;
            }
        }
        if(num <= 1)
        {
            isPrime=false;
        }
        if (isPrime)
            Console.WriteLine("Prime");
        else
            Console.WriteLine("Not Prime");
    }
}