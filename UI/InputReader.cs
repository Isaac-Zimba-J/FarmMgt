namespace FarmMgt.UI;

/// <summary>Reads validated input from the console, asking again until it is usable.</summary>
public class InputReader
{
    public string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            // ReadLine returns null when the console is closed, for example with Ctrl+Z.
            string text = (Console.ReadLine() ?? throw new EndOfStreamException()).Trim();
            if (text != "")
            {
                return text;
            }
            Console.WriteLine("Please type something.");
        }
    }

    public int ReadInt(string prompt)
    {
        while (true)
        {
            string text = ReadText(prompt);
            if (int.TryParse(text, out int number))
            {
                return number;
            }
            Console.WriteLine($"'{text}' is not a valid whole number.");
        }
    }

    public int ReadChoice(string prompt, int min, int max)
    {
        while (true)
        {
            int choice = ReadInt(prompt);
            if (choice >= min && choice <= max)
            {
                return choice;
            }
            Console.WriteLine($"Please choose a number from {min} to {max}.");
        }
    }
}
