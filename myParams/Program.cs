using System;

class Program
{
    static void Main(string[] args)
    {

        Random r = new Random();
        Console.WriteLine("How many numbers would you like to randomly generate?");
        int size = int.Parse(Console.ReadLine());

        int[] randArray = new int[size];
        for(int i  = 0; i < size; i++)
        {
            randArray[i] = r.Next(1,10);
        }
        foreach (int i in randArray)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(i);
            Console.ForegroundColor = ConsoleColor.Gray;
        }
        Console.WriteLine($"The sum of these numbers is {Add(randArray)}");
        Console.WriteLine($"The product of these numbers is {Multiply(randArray)}");
    }
    static int Add(params int[] numbers)
    {
        int total = 0;
        foreach (int number in numbers)
        {
            total += number;
        }
        return total;
    }
    static int Multiply(params int[] numbers)
    {
        int total = 1;
        foreach (int number in numbers)
        {
            total *= number;
        }
        return total;
    }

}