
using pipeline_insights.Data.Repositories;

namespace pipeline_insights.UI
{
    public static class ProjectMenu
    {
        static MenuHelper mh = new MenuHelper();

        public static async Task RunLoop()
        {
            var repository = new ProjectRepository();
            var mh = new MenuHelper();

            while (true)
            {
                var menuItems = new (string Key, string Title, string Desc)[]
                {
                    ("1", "View Projects",   "Display all projects"),
                    ("2", "View Project Details", "See projects and its pipelines"),
                    ("3", "Create Project",  "Add a new project"),
                    ("4", "Update Project",  "Edit an existing project"),
                    ("5", "Delete Project",  "Remove a project"),
                    ("6", "Back",            "Return to the main menu")
                };
                mh.DisplayMenu("Projects", menuItems);
                int choice = mh.GetMenuSelection(menuItems.Length);
                Console.Clear();
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Loading..");
                        var projects = await repository.GetProjects();
                        mh.PrintTable("Projects", projects);
                        break;
                    case 2:
                        Console.WriteLine("Loading..");
                        var test = await repository.GetDetails();
                        mh.PrintTable("Project Details", test);
                        break;
                    case 6:
                        return; //Breaks loop and returns to MainMenu
                }
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}
