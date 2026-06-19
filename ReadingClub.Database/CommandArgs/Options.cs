using System.Text.RegularExpressions;
using CommandLine;

namespace ReadingClub.Database.CommandArgs
{
    public abstract class Options
    {
        private const string SERVER_PATTERN = @"server=([a-zA-Z_0-9.\-]+);|data source=([a-zA-Z_0-9.\-]+);";
        private const string DATABASE_NAME_PATTERN = @"database=([a-zA-Z_0-9\-]+);|initial catalog=([a-zA-Z_0-9z\-]+);";

        [Option('c', "connection", HelpText = "Specify the database to deploy to", Default =
            @"server=(local)\sqlexpress; database=readingclub_dev; trusted_connection=true")]
        public string ConnectionString { get; set; }

        public string ServerName => GetMatch(SERVER_PATTERN);
        public string DatabaseName => GetMatch(DATABASE_NAME_PATTERN);

        private string GetMatch(string pattern)
        {
            var matches = Regex.Matches(ConnectionString, pattern);
            return matches.Count > 0 ? matches[0].Groups[0].Value : string.Empty;
        }
    }
}
