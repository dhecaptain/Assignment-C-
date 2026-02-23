using System;

class Program
{
    static void Main()
    {
        // Ask the user for their age
        Console.WriteLine("What is your age?");
        
        // Read and parse the input
        int age = int.Parse(Console.ReadLine());
        
        // Check if the user is an adult (18 or older)
        if (age >= 18)
        {
            Console.WriteLine("You are an adult");
        }
        else
        {
            Console.WriteLine("You are not an adult");
        }
    }
}