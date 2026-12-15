using pipeline_insights.Data.Repositories;

namespace pipeline_insights.UI
{
    public class StatisticsMenu
    {
        private static readonly MenuHelper mh = new MenuHelper();
        private static readonly StatisticsRepository repository =
            new StatisticsRepository();

        public static async Task RunLoop()
        {
            while (true)
            {
                var menuItems = new (string Key, string Title, string Desc)[]
                {
                    ("1", "Project Statistics",  "View project and pipeline statistics"),
                    ("2", "Pipeline Statistics", "View pipeline execution statistics"),
                    ("3", "Run Statistics",      "View run results and performance"),
                    ("4", "Step Statistics",     "View step performance statistics"),
                    ("5", "Back",           "Return to the main menu")
                };

                mh.DisplayMenu("Statistics", menuItems);

                int choice = mh.GetMenuSelection(menuItems.Length);

                mh.ClearConsole();

                switch (choice)
                {
                    case 1:
                        await ShowProjectStats();
                        break;

                    case 2:
                        await ShowPipelineStats();
                        break;

                    case 3:
                        await ShowRunStats();
                        break;

                    case 4:
                        await ShowStepStats();
                        break;

                    case 5:
                        return;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                mh.ClearConsole();
            }
        }

        private static async Task ShowProjectStats()
        {
            var results = await mh.LoadData(
                () => repository.GetProjectStats()
            );
            int totalProjects = await repository.GetTotalCount("projects");

            mh.PrintTable($"Project Statistics: {totalProjects} projects total", results);
        }

        private static async Task ShowPipelineStats()
        {
            var results = await mh.LoadData(
                () => repository.GetPipelineStats()
            );
            int totalPipelines = await repository.GetTotalCount("pipelines");
            mh.PrintTable($"Pipeline Statistics: {totalPipelines} pipelines total", results);
        }

        private static async Task ShowRunStats()
        {
            var results = await mh.LoadData(
                () => repository.GetRunStats()
            );

            mh.PrintTable("Run Statistics", results);
        }

        private static async Task ShowStepStats()
        {
            var executionStats = await mh.LoadData(
                () => repository.GetStepExecutionStats());
            var runtimeStats = await mh.LoadData(
                () => repository.GetStepRuntimeStats());

            mh.PrintTable("Step Execution Statistics", executionStats);

            Console.WriteLine();

            mh.PrintTable("Step Runtime Statistics", runtimeStats);
        }
    }
}