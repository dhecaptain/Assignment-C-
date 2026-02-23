using System;

class Program
{
    static void Main()
    {
        // 1. Ask the user for temperature in Fahrenheit
        Console.Write("Enter temperature in Fahrenheit: ");
        
        // Read the input and convert it to a number (double allows for decimals)
        double fahrenheit = double.Parse(Console.ReadLine());
        
        // 2. Convert to Celsius
        // Formula: (Fahrenheit - 32) * 5/9
        double celsius = (fahrenheit - 32) * 5.0 / 9.0;
        
        // 3. Print the conversion
        // We use :F0 to format the number with 0 decimal places to match the screenshot
        Console.WriteLine($"{fahrenheit} degree Fahrenheit is {celsius:F0} degree Celsius");
        
        // 4. Check if it is below freezing (0 degrees Celsius)
        if (celsius < 0)
        {
            Console.WriteLine("Freezing");
        }
        else
        {
            Console.WriteLine("Not freezing");
        }
    }
}