using System;
using System.Collections.Generic;
using System.Text;

namespace pipeline_insights.UI
{
    public static class MainMenu
    {
        public static void RunLoop()
        {
            while (true)
            {
                Console.WriteLine("=======================================================");
                Console.WriteLine("                   PIPELINE INSIGHTS                   ");
                Console.WriteLine("=======================================================\n");
                Console.WriteLine("Please select an option:\n");

                var menuItems = new (string Key, string Title, string Desc)[]
                {
                ("1", "Projects",    "Manage projects"),
                ("2", "Pipelines",   "Manage pipelines and steps"),
                ("3", "Users",       "Manage users and user projects"),
                ("4", "Run History", "See run history"),
                ("5", "Statistics",  "See statistics"),
                ("6", "Exit",        "Close the application")
                };

                foreach (var item in menuItems)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.Write($"[{item.Key}] ");

                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(item.Title.PadRight(14));

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($"- {item.Desc}");
                }
                Console.ResetColor();
                Console.WriteLine("\n\nSelect an option:");
                int choice = GetMenuSelection(menuItems.Count());
                Console.WriteLine($"You selected option {choice}.");
            }
        }

        public static int GetMenuSelection(int maxValue)
        {
            Console.Write("\n> ");
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int selection))
            {
                if (selection >= 1 && selection <= maxValue)
                {
                    return selection;
                }
                else
                {
                    Console.WriteLine($"Invalid input. Please enter a number between 1 and {maxValue}.");
                    return GetMenuSelection(maxValue);
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                return GetMenuSelection(maxValue);
            }
        }
    }
}
