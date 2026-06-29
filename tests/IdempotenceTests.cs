using IdempotenceKata.Start;
using Xunit;

namespace IdempotenceKata.Tests;

// Objectif du kata : rendre ce test VERT sans le modifier.
// Au depart il echoue car RegisterAdmin n'est pas idempotent.
public class IdempotenceTests
{
    [Fact]
    public void Replay_does_not_duplicate()
    {
        AdminService.Db.Clear(); AdminService.Emails.Clear(); AdminService.Events.Clear();
        var s = new AdminService();
        s.RegisterAdmin("Ada", "ada@green.io");
        s.RegisterAdmin("Ada", "ada@green.io"); // rejeu

        Assert.Single(AdminService.Db);
        Assert.Single(AdminService.Emails);
        Assert.Single(AdminService.Events);
    }
}
