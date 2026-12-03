using System;
using System.Collections.Generic;
using System.Text;

namespace pipeline_insights.UI
{
    public class UsersMenu
    {
        static MenuHelper mh = new MenuHelper();

        public static void RunLoop()
        {
            while (true)
            {
                var menuItems = new (string Key, string Title, string Desc)[]
                {
                    ("1", "View Users",    "Display all users"),
                    ("2", "Create User",   "Add a new user"),
                    ("3", "Update User",   "Edit an existing user"),
                    ("4", "Delete User",   "Remove a user"),
                    ("5", "Manage Projects", "View and manage user projects"),
                    ("6", "Back",          "Return to the main menu")
                };
                mh.DisplayMenu("Users", menuItems);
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
