using pipeline_insights.UI;

namespace pipeline_insights
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            MenuHelper mh = new MenuHelper();
            mh.ClearConsole();
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
            await MainMenu.RunLoop();
        }
    }
}
