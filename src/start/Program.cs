namespace IdempotenceKata.Start;

// ETAPE 1 : code de depart embrouille, 3 actions melangees, peu de logs,
// PAS idempotent : relance = admin duplique + 2e email + 2e event.
public class AdminService
{
    public static readonly List<string> Db = new();
    public static readonly List<string> Emails = new();
    public static readonly List<string> Events = new();

    public string RegisterAdmin(string name, string email)
    {
        // 1) persistance  2) email  3) event -> tout au meme endroit
        Db.Add(name + "|" + email);
        Emails.Add("Bienvenue " + name + " <" + email + ">");
        Events.Add("AdminCreated:" + email);
        return "ok";
    }
}

public static class Program
{
    public static void Main()
    {
        var s = new AdminService();
        s.RegisterAdmin("Ada", "ada@green.io");
        s.RegisterAdmin("Ada", "ada@green.io"); // rejeu -> doublon !
        Console.WriteLine($"Admins={AdminService.Db.Count} Emails={AdminService.Emails.Count} Events={AdminService.Events.Count}");
    }
}
