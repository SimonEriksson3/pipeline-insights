using System;
using System.Collections.Generic;
using System.Text;

namespace pipeline_insights.UI
{
    public class StatisticsMenu
    {
        static MenuHelper mh = new MenuHelper();

        public static void RunLoop()
        {
            while (true)
            {
                var menuItems = new (string Key, string Title, string Desc)[]
                {
                    ("1", "Project Stats",  "View project statistics"),
                    ("2", "Pipeline Stats", "View pipeline statistics"),
                    ("3", "Run Stats",      "View execution statistics"),
                    ("4", "Step Stats",     "View step performance statistics"),
                    ("5", "Back",           "Return to the main menu")
                };
                mh.DisplayMenu("Statistics", menuItems);
                int choice = mh.GetMenuSelection(menuItems.Length);
                Console.Clear();
                switch (choice)
                {
                    case 1:

                        break;
                    case 5:
                        return; //Breaks loop and returns to MainMenu
                }
            }
        }
    }
}
