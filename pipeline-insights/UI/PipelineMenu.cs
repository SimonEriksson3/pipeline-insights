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
                    ("2", "View Pipeline Details","See pipeline and its steps"),
                    ("3", "Create Pipeline", "Add a new pipeline"),
                    ("4", "Update Pipeline", "Edit an existing pipeline"),
                    ("5", "Delete Pipeline", "Remove a pipeline"),
                    ("6", "Manage Steps",    "View and manage pipeline steps"),
                    ("7", "Back",            "Return to the main menu")
                };
                mh.DisplayMenu("Pipelines", menuItems);
                int choice = mh.GetMenuSelection(menuItems.Length);
                Console.Clear();
                switch (choice)
                {
                    case 1:

                        break;
                    case 7:
                        return; //Breaks loop and returns to MainMenu
                }
            }
        }
    }
}
