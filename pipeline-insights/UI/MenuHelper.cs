using System.Globalization;
using System.Net.Mail;

namespace pipeline_insights.UI
{
    public class MenuHelper
    {
        public void DisplayMenu(string title, (string Key, string Title, string Desc)[] menuItems)
        {
            Console.WriteLine("=================================================================");
            int padding = (65 - title.Length) / 2;
            title = title.ToUpper();
            WriteLineColored($"{new string(' ', padding)}{title}", ConsoleColor.DarkYellow);
            Console.WriteLine("=================================================================\n");
            Console.WriteLine("Please select an option:\n");

            foreach (var item in menuItems)
            {
                WriteColored($"[{item.Key}] ", ConsoleColor.DarkYellow);

                WriteColored(item.Title.PadRight(25), ConsoleColor.White);

                WriteLineColored($"- {item.Desc}", ConsoleColor.DarkGray);
            }
            Console.ResetColor();
        }

        public void WriteColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ResetColor();
        }

        public void WriteLineColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        public async Task<T> LoadData<T>(Func<Task<T>> loadFunction)
        {
            WriteLineColored("Loading data...", ConsoleColor.DarkGray);

            var result = await loadFunction();

            Console.ResetColor();
            Console.Clear();

            return result;
        }

        //Overloaded
        public async Task<T> LoadData<T>(Func<int, int, Task<T>> loadFunction, int page, int pageSize)
        {
            WriteLineColored("Loading data...", ConsoleColor.DarkGray);

            var result = await loadFunction(page, pageSize);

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
            WriteLineColored($"{new string(' ', padding)}{title.ToUpper()}", ConsoleColor.DarkYellow);
            Console.WriteLine(new string('=', totalWidth));
            Console.WriteLine();

            // Print column headers
            for (int i = 0; i < headers.Length; i++)
            {
                WriteColored(headers[i].PadRight(widths[i] + 3), ConsoleColor.Green);
            }

            Console.WriteLine();
            Console.WriteLine(new string('-', totalWidth));

            // Print table rows
            foreach (var row in rows)
            {
                for (int i = 0; i < row.Length; i++)
                {
                    if (i == 0)
                    {
                        WriteColored(row[i].PadRight(widths[i] + 3), ConsoleColor.Green);
                        continue;
                    }
                    WriteColored(row[i].PadRight(widths[i] + 3), ConsoleColor.White);
                }

                Console.WriteLine();
            }

            // Print bottom divider
            Console.WriteLine(new string('=', totalWidth));
        }

        public async Task Paginate(Func<int, int, Task<IEnumerable<dynamic>>> loadPage, string title, int pageSize = 10)
        {
            int currentPage = 1;

            while (true)
            {
                Console.Clear();

                var results = await LoadData(loadPage, currentPage, pageSize);

                PrintTable(title, results);

                Console.WriteLine($"Page: {currentPage}");
                Console.WriteLine();

                WriteColored("[N]", ConsoleColor.Green);
                Console.Write(" Next     ");

                WriteColored("[P]", ConsoleColor.Cyan);
                Console.Write(" Previous     ");

                WriteColored("[B]", ConsoleColor.Red);
                Console.WriteLine(" Back");

                var choice = Console.ReadKey(true).Key;

                switch (choice)
                {
                    case ConsoleKey.N:
                        var nextPage = await LoadData(loadPage, currentPage + 1, pageSize);

                        if (nextPage.Any())
                        {
                            currentPage++;
                        }
                        break;

                    case ConsoleKey.P:
                        if (currentPage > 1)
                            currentPage--;
                        break;

                    case ConsoleKey.B:
                        return;
                }
            }
        }

        public async Task PaginatePipelineDetails(
    Func<int, int, Task<IEnumerable<dynamic>>> getPage,
    Func<Task<int>> getCount,
    string title,
    int pageSize = 3)
        {
            WriteLineColored("Loading data...", ConsoleColor.DarkGray);
            int totalItems = await getCount();

            if (totalItems == 0)
            {
                Console.WriteLine("No pipelines found.");
                return;
            }

            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            int currentPage = 1;

            while (true)
            {
                Console.Clear();

                var pipelineDetails = await getPage(currentPage, pageSize);

                PrintPipelineDetails(pipelineDetails);

                Console.WriteLine($"\nPage {currentPage} of {totalPages}");

                WriteColored("[N]", ConsoleColor.Green);
                Console.Write(" Next     ");

                WriteColored("[P]", ConsoleColor.Cyan);
                Console.Write(" Previous     ");

                WriteColored("[B]", ConsoleColor.Red);
                Console.WriteLine(" Back");

                ConsoleKey key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.N:
                        if (currentPage < totalPages)
                            currentPage++;
                        break;

                    case ConsoleKey.P:
                        if (currentPage > 1)
                            currentPage--;
                        break;

                    case ConsoleKey.B:
                        return;
                }
            }
        }


        public void PrintPipelineDetails(IEnumerable<dynamic> pipelines)
        {
            var data = pipelines.ToList();

            if (!data.Any())
            {
                Console.WriteLine("No pipelines found.");
                return;
            }

            int? currentPipelineId = null;

            foreach (var row in data)
            {
                int pipelineId = (int)row.PipelineID;

                // Print pipeline information when a new pipeline is encountered
                if (currentPipelineId != pipelineId)
                {
                    if (currentPipelineId != null)
                    {
                        Console.WriteLine(new string('-', 55));
                        Console.WriteLine();
                    }
                    currentPipelineId = pipelineId;

                    //Console.WriteLine($"Pipeline: {row.PipelineName} (ID: {pipelineId})");
                    Console.Write("Pipeline: ");
                    WriteColored(row.PipelineName, ConsoleColor.DarkYellow);
                    Console.Write($" (ID: {pipelineId}) \n");
                    Console.WriteLine($"Project: {row.ProjectName} (ID: {row.ProjectID})");
                    Console.WriteLine("Steps:");
                }
                
                // A LEFT JOIN returns NULL when a pipeline has no steps
                if (row.StepID != null)
                {
                    WriteLineColored(
                        $"  {row.StepOrder}. {row.StepName} (ID: {row.StepID})",
                        ConsoleColor.DarkGray
                    );
                }
                else
                {
                    Console.WriteLine("  No steps assigned.");
                }
            }
            Console.ResetColor();
            Console.WriteLine(new string('=', 55));
        }


        public void PrintError(string message)
        {
            WriteLineColored(message, ConsoleColor.Red);
        }

        public async Task<T?> SelectItem<T>(
            Func<Task<IEnumerable<T>>> loadData,
            string title,
            string prompt,
            Func<T, int> getId)
        {
            var items = await LoadData(loadData);

            if (!items.Any())
            {
                Console.WriteLine($"No {title.ToLower()} available.");
                return default;
            }

            PrintTable(title, items);

            var validIds = items.Select(getId);
            int selectedId = GetIdSelection(prompt, validIds);

            return items.FirstOrDefault(item => getId(item) == selectedId);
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

        public string GetEmailInput(string prompt, bool allowEmpty = false)
        {
            while (true)
            {
                Console.Write($"\n{prompt}: ");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    if (allowEmpty)
                    {
                        return "";
                    }

                    PrintError("Invalid input. Please enter an email address.");
                    continue;
                }

                input = input.Trim();

                if (IsValidEmail(input))
                {
                    return input;
                }

                Console.WriteLine("Invalid email address. Please enter a valid email.");
            }
        }

        public int GetIntInput(string prompt, bool allowBlank)
        {
            while (true)
            {
                Console.Write($"\n{prompt}: ");
                string? input = Console.ReadLine();
                if (allowBlank && string.IsNullOrWhiteSpace(input))
                {
                    return -1; // Return -1 to indicate that the user wants to keep the current value
                }
                if (int.TryParse(input, out int result))
                {
                    return result;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid integer.");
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

        public bool IsValidEmail(string email)
        {
            //Tillåter t.ex test@example men skitsamma.
            try
            {
                var address = new MailAddress(email);
                return address.Address == email;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
