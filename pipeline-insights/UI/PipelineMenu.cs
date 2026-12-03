using System;
using System.Collections.Generic;
using System.Text;

namespace pipeline_insights.UI
{
    public class PipelineMenu
    {
        static MenuHelper mh = new MenuHelper();

        public static void RunLoop()
        {
            while (true)
            {
                var menuItems = new (string Key, string Title, string Desc)[]
                {
                    ("1", "View Pipelines",  "Display all pipelines"),
                    ("2", "Create Pipeline", "Add a new pipeline"),
                    ("3", "Update Pipeline", "Edit an existing pipeline"),
                    ("4", "Delete Pipeline", "Remove a pipeline"),
                    ("5", "Manage Steps",    "View and manage pipeline steps"),
                    ("6", "Back",            "Return to the main menu")
                };
                mh.DisplayMenu("Pipelines", menuItems);
                int choice = mh.GetMenuSelection(menuItems.Length);
                Console.Clear();
                switch (choice)
                {
                    case 1:

                        break;
                    case 6:
                        return; //Breaks loop and returns to MainMenu
                }
            }
        }
    }
}
