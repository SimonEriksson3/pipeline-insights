
namespace pipeline_insights.UI
{
    public static class ProjectMenu
    {
        static MenuHelper mh = new MenuHelper();

        public static void RunLoop()
        {
            while (true)
            {
                var menuItems = new (string Key, string Title, string Desc)[]
                {
                    ("1", "View Projects",   "Display all projects"),
                    ("2", "Create Project",  "Add a new project"),
                    ("3", "Update Project",  "Edit an existing project"),
                    ("4", "Delete Project",  "Remove a project"),
                    ("5", "Back",            "Return to the main menu")
                };
                mh.DisplayMenu("Projects", menuItems);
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
