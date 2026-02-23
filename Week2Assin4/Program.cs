using System;

class Program
{
    static void Main()
    {
        // Ask the user for a character
        Console.Write("Enter a character: ");
        char character = char.Parse(Console.ReadLine());
        
        // Convert to lowercase to handle both uppercase and lowercase
        char lowerChar = char.ToLower(character);
        
        // Check if the character is a vowel
        if (lowerChar == 'a' || lowerChar == 'e' || lowerChar == 'i' || 
            lowerChar == 'o' || lowerChar == 'u')
        {
            Console.WriteLine($"{character} is a vowel.");
        }
        else
        {
            Console.WriteLine($"{character} is a consonant.");
        }
    }
}