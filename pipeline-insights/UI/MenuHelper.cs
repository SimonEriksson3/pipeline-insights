using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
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
        }

        //Table printing logic courtesy of ChatGPT.
        public void PrintTable<T>(string title, IEnumerable<T> items)
        {
            const int tableWidth = 55;

            Console.WriteLine(new string('=', tableWidth));
            int padding = (tableWidth - title.Length) / 2;
            title = title.ToUpper();
            Console.WriteLine($"{new string(' ', padding)}{title}");

            var data = items.Cast<object>().ToList();

            if (!data.Any())
            {
                Console.WriteLine("No data found.");
                return;
            }

            var properties = typeof(T).GetProperties();
            var headers = properties.Select(p => p.Name).ToArray();

            var rows = data.Select(item =>
                properties.Select(p =>
                    p.GetValue(item)?.ToString() ?? ""
                ).ToArray()
            ).ToList();

            int[] widths = headers.Select((header, i) =>
                Math.Max(header.Length, rows.Max(row => row[i].Length))
            ).ToArray();

            int totalWidth = widths.Sum() + widths.Length * 3;

            // Anpassa tabellen till 55 tecken om det finns utrymme
            if (totalWidth < tableWidth)
            {
                widths[widths.Length - 1] += tableWidth - totalWidth;
            }

            Console.WriteLine(new string('=', tableWidth));
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            for (int i = 0; i < headers.Length; i++)
                Console.Write(headers[i].PadRight(widths[i] + 3));
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine(new string('-', tableWidth));

            foreach (var row in rows)
            {
                for (int i = 0; i < row.Length; i++)
                    Console.Write(row[i].PadRight(widths[i] + 3));

                Console.WriteLine();
            }

            Console.WriteLine(new string('=', tableWidth));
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
