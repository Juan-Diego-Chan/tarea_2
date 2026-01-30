using System;

public class NumberEvaluator
{
    // Function to find the smallest of three integers
    public static int FindMinimum(int a, int b, int c)
    {
        return Math.Min(a, Math.Min(b, c));
    }

    // Function to check if a number is prime
    public static bool IsPrime(int number)
    {
        if (number <= 1)
        {
            return false;
        }
        for (int i = 2; i * i <= number; i++)
        {
            if (number % i == 0)
            {
                return false;
            }
        }
        return true;
    }

    public static void Main(string[] args)
    {
        int num1 = 29;
        int num2 = 11;
        int num3 = 47;

        // Find the smallest number
        int smallestNumber = FindMinimum(num1, num2, num3);

        Console.WriteLine($"The numbers are: {num1}, {num2}, {num3}");
        Console.WriteLine($"The smallest number is: {smallestNumber}");

        // Check if the smallest number is prime
        if (IsPrime(smallestNumber))
        {
            Console.WriteLine($"{smallestNumber} is a prime number.");
        }
        else
        {
            Console.WriteLine($"{smallestNumber} is not a prime number.");
        }
    }
}