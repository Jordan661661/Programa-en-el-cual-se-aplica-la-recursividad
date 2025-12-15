using System;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine());
        int result = SumRecursive(number);
        Console.WriteLine("The sum of the first " + number + " numbers is: " + result);
    }


    static int SumRecursive(int n)
    {
        if (n == 0)
            return 0;
        return n + SumRecursive(n - 1);
    }
}