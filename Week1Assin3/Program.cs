using System;

class Program
{
    static void Main()
    {
        // --- Required Variables ---
        
        // String for text
        string name = "Alice Johnson";
        string hometown = "Chicago";
        string favoriteColor = "Blue";

        // Integer for whole numbers
        int age = 28;

        // Boolean for true/false values
        bool likesRockMusic = true;


        // --- Optional Extra Variables (Different Types) ---

        // Double for decimal numbers
        double height = 1.68; 

        // Char for a single character
        char middleInitial = 'M';


        // --- Printing the Information ---
        
        Console.WriteLine("----- Person Profile -----");
        
        // You can print by combining text and variables with +
        Console.WriteLine("Name: " + name);
        
        // Or use String Interpolation with $ and { } (easier to read)
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"Hometown: {hometown}");
        Console.WriteLine($"Favorite Color: {favoriteColor}");
        Console.WriteLine($"Likes Rock Music: {likesRockMusic}");
        
        // Printing the extra variables
        Console.WriteLine($"Height: {height} meters");
        Console.WriteLine($"Middle Initial: {middleInitial}");
    }
}