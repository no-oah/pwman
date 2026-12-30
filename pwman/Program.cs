using System.CommandLine;
using System.Security.Cryptography.X509Certificates;

class pwman
{
    public static void Main(string[] args)
    {
        RootCommand root = new RootCommand("create, store and get passwords");

        Command createPW = new Command("create", "Enter creation menu for password entry");
        
        createPW.SetAction(result =>
        {
            Console.WriteLine("Entering password creation...");
            EntryCreator();
        });
        root.Add(createPW);
        
        root.Parse(args).Invoke(); // might not be right
    }

    public static void EntryCreator()
    {
        
    }
    
    public static void PassHasher(string password)
    {
        
    }
}