using EatMapBackend.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

public class TestRunner
{
    public static void Main(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<EatMapV2Context>();
        optionsBuilder.UseSqlServer("Server=.;Database=EatMapV2;Trusted_Connection=True;TrustServerCertificate=true;");

        using (var context = new EatMapV2Context(optionsBuilder.Options))
        {
            var logins = context.MemberLogins.Take(5).ToList();
            foreach (var login in logins)
            {
                Console.WriteLine($"LoginProvider: {login.LoginProvider}, ProviderKey: {login.ProviderKey}");
            }
        }
    }
}
