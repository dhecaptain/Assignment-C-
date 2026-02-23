using System;

class Program
{
    static void Main()
    {
        // 1. Print the prompt
        Console.WriteLine("Give two values");

        // 2. Read the two values from the user
        // We use int.Parse to convert the text input into integers
        int value1 = int.Parse(Console.ReadLine());
        int value2 = int.Parse(Console.ReadLine());

        // 3. Compare the values
        if (value2 > value1)
        {
            // If the second number is bigger
            Console.WriteLine($"Second is greater with {value2}");
        }
        else if (value1 > value2)
        {
            // If the first number is bigger (handling the reverse case)
            Console.WriteLine($"First is greater with {value1}");
        }
        else
        {
            // If neither is bigger, they must be equal
            Console.WriteLine("They are equal");
        }
    }
}