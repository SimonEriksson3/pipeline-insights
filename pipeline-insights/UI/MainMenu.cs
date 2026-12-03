using System;
using System.Collections.Generic;
using System.Text;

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
                Console.Clear();
                switch (choice)
                {
                    case 1:
                        await ProjectMenu.RunLoop();
                        break;
                    case 2:
                        PipelineMenu.RunLoop();
                        break;
                    case 3:
                        UsersMenu.RunLoop();
                        break;
                }
            }
        }
    }
}

