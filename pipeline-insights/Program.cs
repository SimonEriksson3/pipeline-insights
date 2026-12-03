using pipeline_insights.UI;

namespace pipeline_insights
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
            await MainMenu.RunLoop();
        }
    }
}
