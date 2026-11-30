using System;
using System.Collections.Generic;
using System.Text;

namespace pipeline_insights.UI
{
    public class MenuHelper
    {
        public void DisplayMenu(string title, (string Key, string Title, string Desc)[] menuItems)
        {
            Console.WriteLine("=======================================================");
            int padding = (55 - title.Length) / 2;
            title = title.ToUpper();
            Console.WriteLine($"{new string(' ', padding)}{title}");
            Console.WriteLine("=======================================================\n");
            Console.WriteLine("Please select an option:\n");

            foreach (var item in menuItems)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write($"[{item.Key}] ");

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(item.Title.PadRight(20));

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"- {item.Desc}");
            }
            Console.ResetColor();
            Console.WriteLine("\n\nSelect an option:");
        }

        public int GetMenuSelection(int maxValue)
        {
            while (true)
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
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                }
            }
        }
    }
}
