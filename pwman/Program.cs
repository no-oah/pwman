using System.CommandLine;
using pwman.Services;

class CLI
{
    public static void Main(string[] args)
    {
        RootCommand root = new RootCommand("create, store and get passwords");

        Command createPW = new Command("create", "Open creation menu for password entry");
        
        createPW.SetAction(result =>
        {
            Console.WriteLine("Entering password creation...");
            EntryCreator();
        });
        root.Add(createPW);
        
        Command settings = new Command("settings", "Open settings menu");
        
        settings.SetAction(result =>
        {
            Console.WriteLine("Entering settings...");
        });
        root.Add(settings);
        
        root.Parse(args).Invoke(); // might not be right
    }

    public static void EntryCreator()
    {
        Console.WriteLine("Enter platform that the entry uses:"); // I don't like the sound of this.
        string? platform = Console.ReadLine();
        
        if (platform == null) platform = "Not specified";
        
        Console.WriteLine("User, phone or mail");
        
    }

    public static void Settings()
    {
        
    }
}