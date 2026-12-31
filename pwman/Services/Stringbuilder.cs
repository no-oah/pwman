using System.Text;

namespace pwman.Services;

public class Service
{
    public static string BuildString()
    {
        var line = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Enter) break;

            if (key.Key == ConsoleKey.Backspace)
            {
                if (0 < line.Length)
                {
                    line.Length--;
                }
            }
            
            else if (!char.IsControl(key.KeyChar))
            {
                line.Append(key.KeyChar);
            }
        }
        
        Console.WriteLine();
        
        return line.ToString();
    }
}