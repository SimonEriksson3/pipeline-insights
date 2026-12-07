namespace pipeline_insights.UI
{
    public class UsersMenu
    {
        static MenuHelper mh = new MenuHelper();

        public static async Task RunLoop()
        {
            while (true)
            {
                var menuItems = new (string Key, string Title, string Desc)[]
                {
                    ("1", "View Users",    "Display all users"),
                    ("2", "View User Projects",   "See projects assigned to users"),
                    ("3", "Create User",   "Add a new user"),
                    ("4", "Update User",   "Edit an existing user"),
                    ("5", "Delete User",   "Remove a user"),
                    ("6", "Manage Projects", "View and manage user projects"),
                    ("7", "Back",          "Return to the main menu")
                };
                mh.DisplayMenu("Users", menuItems);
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
