using System;

class Program
{
    static void Main()
    {
        // 1. Define the name (using the example from the prompt)
        string name = "Jere Lamberg";

        // 2. Create the integer variable 'order' as requested
        int order = 3;

        // 3. Create the complete string using the variables
        // We combine the name, the text " the ", the order variable, and the suffix "rd"
        string completeName = name + " the " + order + "rd";

        // Alternative method using String Interpolation (cleaner syntax):
        // string completeName = $"{name} the {order}rd";

        // 4. Print the complete string
        Console.WriteLine(completeName);
    }
}