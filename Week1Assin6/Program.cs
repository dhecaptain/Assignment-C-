using System;

class Program
{
    static void Main()
    {
        // Variables from previous exercises
        string name = "Jere Lamberg";
        int order = 23; // Try changing this to 1, 2, 3, 11, 12, 13, 21, 22, 101, etc.

        string suffix = "th"; // Default suffix is 'th'

        // STEP 1: Check for the special "teens" cases (11, 12, 13)
        // We use % 100 to look at the last two digits.
        if (order % 100 == 11 || order % 100 == 12 || order % 100 == 13)
        {
            suffix = "th";
        }
        else
        {
            // STEP 2: If not a teen, check the last digit using % 10
            int lastDigit = order % 10;

            if (lastDigit == 1)
            {
                suffix = "st";
            }
            else if (lastDigit == 2)
            {
                suffix = "nd";
            }
            else if (lastDigit == 3)
            {
                suffix = "rd";
            }
            // else it remains "th"
        }

        // Create the complete string
        string completeName = name + " the " + order + suffix;

        // Print the result
        Console.WriteLine(completeName);
    }
}