using System.Globalization;

namespace pipeline_insights.UI
{
    public class MenuHelper
    {
        public void DisplayMenu(string title, (string Key, string Title, string Desc)[] menuItems)
        {
            Console.WriteLine("=================================================================");
            int padding = (65 - title.Length) / 2;
            title = title.ToUpper();
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"{new string(' ', padding)}{title}");
            Console.ResetColor();
            Console.WriteLine("=================================================================\n");
            Console.WriteLine("Please select an option:\n");

            foreach (var item in menuItems)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write($"[{item.Key}] ");

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(item.Title.PadRight(25));

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"- {item.Desc}");
            }
            Console.ResetColor();
        }

        public async Task<T> LoadData<T>(Func<Task<T>> loadFunction)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Loading data...");

            var result = await loadFunction();

            Console.ResetColor();
            Console.Clear();

            return result;
        }


        // Table printing logic courtesy of ChatGPT.
        public void PrintTable<T>(string title, IEnumerable<T> items)
        {
            const int minTableWidth = 55;

            // Convert items to a list of objects
            var data = items.Cast<object>().ToList();

            if (!data.Any())
            {
                Console.WriteLine("No data found.");
                return;
            }

            string[] headers;
            List<string[]> rows;

            // Extract headers and rows from Dapper results or regular objects
            if (data.First() is IDictionary<string, object> firstRow)
            {
                // Dapper results
                headers = firstRow.Keys.ToArray();

                rows = data.Select(item =>
                {
                    var row = (IDictionary<string, object>)item;

                    return headers.Select(header =>
                        row[header]?.ToString() ?? ""
                    ).ToArray();
                }).ToList();
            }
            else
            {
                // Regular C# objects
                var properties = typeof(T).GetProperties()
                    .Where(p => p.PropertyType == typeof(string) ||
                        !typeof(System.Collections.IEnumerable)
                            .IsAssignableFrom(p.PropertyType))
                    .ToArray();

                headers = properties.Select(p => p.Name).ToArray();

                rows = data.Select(item =>
                    properties.Select(p =>
                        p.GetValue(item)?.ToString() ?? ""
                    ).ToArray()
                ).ToList();
            }

            // Calculate column widths
            int[] widths = headers.Select((header, i) =>
                Math.Max(header.Length, rows.Max(row => row[i].Length))
            ).ToArray();

            // Calculate total table width
            int totalWidth = Math.Max(
                minTableWidth,
                widths.Sum() + widths.Length * 3
            );

            // Print title and top dividers
            int padding = Math.Max(0, (totalWidth - title.Length) / 2);

            Console.WriteLine(new string('=', totalWidth));
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"{new string(' ', padding)}{title.ToUpper()}");
            Console.ResetColor();
            Console.WriteLine(new string('=', totalWidth));
            Console.WriteLine();

            // Print column headers
            Console.ForegroundColor = ConsoleColor.Green;

            for (int i = 0; i < headers.Length; i++)
            {
                Console.Write(headers[i].PadRight(widths[i] + 3));
            }

            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine(new string('-', totalWidth));

            // Print table rows
            foreach (var row in rows)
            {
                for (int i = 0; i < row.Length; i++)
                {
                    Console.Write(row[i].PadRight(widths[i] + 3));
                }

                Console.WriteLine();
            }

            // Print bottom divider
            Console.WriteLine(new string('=', totalWidth));
        }

        public void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public string GetStringInput(string prompt, bool allowEmpty = false)
        {
            while (true)
            {
                Console.Write($"\n{prompt}: ");
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                else
                {
                    //allowEmpty = used for letting the user keep old properties when updating an item in the database
                    if (allowEmpty)
                    {
                        return "";
                    }
                    Console.WriteLine("Invalid input. Please enter a non-empty string.");
                }
            }
        }

        public bool GetConfirmation(string prompt)
        {
            while (true)
            {
                Console.Write($"\n{prompt} (y/n): ");
                string? input = Console.ReadLine()?.Trim().ToLower();
                if (input == "y" || input == "yes")
                {
                    return true;
                }
                else if (input == "n" || input == "no")
                {
                    return false;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter 'y' or 'n'.");
                }
            }
        }

        public string GetProjectStatusInput(string prompt)
        {
            while (true)
            {
                Console.Write($"\n{prompt} (Active/Completed/On Hold): ");
                string? input = Console.ReadLine()?.Trim().ToLower();
                if (input == "active" || input == "completed" || input == "on hold")
                {
                    return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(input);
                }
                else if (string.IsNullOrWhiteSpace(input))
                {
                    return "";
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter 'Active', 'Completed' or 'On Hold'.");
                }
            }
        }

        public int GetIdSelection(string prompt, IEnumerable<int> validIds)
        {
            while (true)
            {
                Console.Write($"\n{prompt}: ");

                if (int.TryParse(Console.ReadLine(), out int id) &&
                    validIds.Contains(id))
                {
                    return id;
                }

                Console.WriteLine("Invalid ID. Please select an existing ID.");
            }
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
