using System;
using System.Reflection;
using ReadingClub.Database.CommandArgs;
using DbUp;
using DbUp.Engine;

namespace ReadingClub.Database
{
    public class DatabaseOperations
    {
        private readonly string _connectionString;

        public DatabaseOperations(string connectionString) => _connectionString = connectionString;

        public DatabaseUpgradeResult CleanAndDeploy(Options options)
        {
            var clean = DeployChanges.To
                .SqlDatabase(_connectionString)
                .WithScript(new SqlScript("clean", "DROP TABLE dbo.SchemaVersions"))
                .WithTransactionPerScript()
                .LogToConsole()
                .Build();
            clean.PerformUpgrade();

            return Deploy(options);
        }

        public DatabaseUpgradeResult Deploy(Options options)
        {
            EnsureDatabase.For.SqlDatabase(options.ConnectionString);

            var upgrader = DeployChanges.To
                .SqlDatabase(_connectionString)
                .WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly())
                .WithExecutionTimeout(TimeSpan.FromMinutes(5))
                .WithTransactionPerScript()
                .LogToConsole()
                .Build();

            return upgrader.PerformUpgrade();
        }
    }
}
