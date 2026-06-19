using CommandLine;

namespace ReadingClub.Database.CommandArgs
{
    [Verb("deploy", HelpText = "Deploy any changes since last deployment")]
    public class UpgradeDatabaseOption : Options
    {
        public bool Clean => false;
    }
}
