using System;
using System.Collections.Generic;
using System.Text;

namespace pipeline_insights.UI
{
    public class RunHistoryMenu
    {
        static MenuHelper mh = new MenuHelper();

        public static void RunLoop()
        {
            while (true)
            {
                var menuItems = new (string Key, string Title, string Desc)[]
                {
                    ("1", "View History",    "Display all pipeline runs"),
                    ("2", "View Run Details", "See details of a specific run"),
                    ("3", "Filter History",  "Filter runs by pipeline, result or date"),
                    ("4", "Back",            "Return to the main menu")
                };
                mh.DisplayMenu("Run History", menuItems);
                int choice = mh.GetMenuSelection(menuItems.Length);
                Console.Clear();
                switch (choice)
                {
                    case 1:

                        break;
                    case 4:
                        return; //Breaks loop and returns to MainMenu
                }
            }
        }
    }
}
