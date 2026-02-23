using System;

class Program
{
    static void Main()
    {
        // 1. Declare two floating point variables x and y
        float x = 10.5f;
        float y = 20;
        
        // Define the multiplier
        float multiplier = 0.5f;

        // 2. Print the header
        Console.WriteLine("----- WEEK 1 - EXERCISE 2 -----");
        Console.WriteLine(); // Prints an empty line

        // 3. Print initial values
        // Output: x : 10.5 y : 20
        Console.WriteLine($"x : {x} y : {y}");

        // 4. Print the multiplier
        // Output: Multiplier : 0.5
        Console.WriteLine($"Multiplier : {multiplier}");

        // 5. Multiply them by 0.5 (Reduce by half)
        // We calculate the new values. 
        float newX = x * multiplier;
        float newY = y * multiplier;

        // 6. Print the final result
        // Output: Divided x : 5.25 y : 10
        Console.WriteLine($"Divided x : {newX} y : {newY}");
    }
}