namespace pipeline_insights.UI
{
    public static class MainMenu
    {
        static MenuHelper mh = new MenuHelper();

        public static async Task RunLoop()
        {
            while (true)
            {
                var menuItems = new (string Key, string Title, string Desc)[]
                {
                ("1", "Projects",    "Manage projects"),
                ("2", "Pipelines",   "Manage pipelines and steps"),
                ("3", "Users",       "Manage users and user projects"),
                ("4", "Run History", "See run history"),
                ("5", "Statistics",  "See statistics"),
                ("6", "Exit",        "Close the application")
                };

                mh.DisplayMenu("Pipeline Insights", menuItems);
                int choice = mh.GetMenuSelection(menuItems.Length);
                mh.ClearConsole();
                switch (choice)
                {
                    case 1:
                        await ProjectMenu.RunLoop();
                        break;
                    case 2:
                        await PipelineMenu.RunLoop();
                        break;
                    case 3:
                        await UsersMenu.RunLoop();
                        break;
                    case 4:
                        await RunHistoryMenu.RunLoop();
                        break;
                    case 5:
                        await StatisticsMenu.RunLoop();
                        break;
                    case 6:
                        return;
                }
            }
        }
    }
}

