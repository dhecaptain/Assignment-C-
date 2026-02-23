using System;

class Program
{
    static void Main()
    {
        // 1. Ask the user for their birth year
        Console.WriteLine("What is your birthyear?");
        
        // 2. Read the input and convert it to an integer
        // We use int.Parse to turn the text input into a number
        int birthYear = int.Parse(Console.ReadLine());
        
        // 3. Calculate the age
        // We get the current year from the system clock
        int currentYear = DateTime.Now.Year;
        int age = currentYear - birthYear;
        
        // 4. Check if the user is within working age (18 to 65 inclusive)
        if (age >= 18 && age <= 65)
        {
            Console.WriteLine("You are within working age");
        }
        else
        {
            Console.WriteLine("You are not within working age");
        }
    }
}