using System;

class Program
{
    static void Main()
    {
        // Task 1: Create a string variable "name" and assign a first name
        string name = "John";
        
        // Task 3: Print the person's name BEFORE adding the last name
        Console.WriteLine("Name before: " + name);
        
        // Task 2: Add a last name to the variable "name" with a space
        // Method 1: Using concatenation with +
        name = name + " Smith";
        
        // Alternative methods you could use:
        // Method 2: Using += operator
        // name += " Smith";
        
        // Method 3: Using string interpolation
        // name = $"{name} Smith";
        
        // Method 4: Using String.Concat
        // name = String.Concat(name, " Smith");
        
        // Task 3: Print the person's name AFTER adding the last name
        Console.WriteLine("Name after: " + name);
    }
}