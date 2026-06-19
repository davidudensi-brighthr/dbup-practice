using System;
using System.Linq;
using CommandLine;
using ReadingClub.Database.CommandArgs;
using DbUp.Engine;

namespace ReadingClub.Database
{
    public class Program
    {
        public static int Main(string[] args)
        {
            DatabaseUpgradeResult result = null;

            Parser.Default
                .ParseArguments<CleanDatabaseOption, UpgradeDatabaseOption>(args)
                .WithParsed<CleanDatabaseOption>(o =>
                {
                    Console.WriteLine($"Clean Deploy Starting On {o.ServerName} - {o.DatabaseName}...");
                    var dbOps = new DatabaseOperations(o.ConnectionString);
                    result = dbOps.CleanAndDeploy(o);
                })
                .WithParsed<UpgradeDatabaseOption>(o =>
                {
                    Console.WriteLine($"Deploy Starting On {o.ServerName} - {o.DatabaseName}...");
                    var dbOps = new DatabaseOperations(o.ConnectionString);
                    result = dbOps.Deploy(o);
                })
                .WithNotParsed(errs =>
                {
                    var errors = errs.ToList();
                    if(errors.Any(x => x.Tag.Equals(ErrorType.HelpVerbRequestedError) || x.Tag.Equals(ErrorType.HelpRequestedError)))
                    {
                        return;
                    }

                    foreach (var error in errors)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Error: {error.Tag}");
                        Console.ResetColor();
                    }
                });

            if (result == null)
            {
                return 0;
            }
            
            if (!result.Successful)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(result.Error);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Success!");
            }

            Console.ResetColor();
#if DEBUG
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
#endif
            return result.Successful ? 0 : -1;
        }
    }
}
