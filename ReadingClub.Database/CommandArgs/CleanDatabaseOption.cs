using CommandLine;

namespace ReadingClub.Database.CommandArgs
{
    [Verb("clean-deploy", HelpText = "Completely wipe the DB and run all scripts")]
    public class CleanDatabaseOption : Options
    {
        public bool Clean => true;
    }
}
