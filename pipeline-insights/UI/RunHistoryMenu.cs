using pipeline_insights.Data.Repositories;
using pipeline_insights.Models;

namespace pipeline_insights.UI
{
    public class RunHistoryMenu
    {
        private static readonly MenuHelper mh = new MenuHelper();
        private static readonly RunHistoryRepository repository = new RunHistoryRepository();
        private static readonly PipelineRepository pipelineRepository = new PipelineRepository();

        public static async Task RunLoop()
        {
            while (true)
            {
                var menuItems = new (string Key, string Title, string Desc)[]
                {
                    ("1", "View History",    "Display all pipeline runs"),
                    ("2", "View Run Details", "See pipeline and step results"),
                    ("3", "Filter History",  "Filter runs by pipeline, result or date"),
                    ("4", "Back",            "Return to the main menu")
                };
                mh.DisplayMenu("Run History", menuItems);
                int choice = mh.GetMenuSelection(menuItems.Length);
                bool skipPause = false;
                mh.ClearConsole();
                switch (choice)
                {
                    case 1:
                        await mh.Paginate(
                            repository.GetRunHistory,
                            "Run History",
                            pageSize: 20
                            );
                        skipPause = true;
                        break;
                    case 2:
                        var selectedRun = await mh.SelectItem(
                            () => repository.GetRunHistoryForSelection(),
                            "Select Run",
                            "Select a Run ID",
                            r => r.RunId
                            );

                        if (selectedRun == null)
                            break;

                        int runId = selectedRun.RunId;

                        mh.ClearConsole();
                        var runInfo = await mh.LoadData(() => repository.GetRunInformation(runId));
                        var stepResults = await mh.LoadData(() => repository.GetStepResults(runId));
                        PrintRunInformation(runInfo);
                        PrintStepResults(stepResults);
                        break;
                    case 3:
                        await FilterHistoryMenu();
                        skipPause = true;
                        break;
                    case 4:
                        return; //Breaks loop and returns to MainMenu
                }
                if (!skipPause)
                {
                    Console.WriteLine("Press any key to continue..");
                    Console.ReadKey();
                }

                mh.ClearConsole();
            }
        }

        public static async Task FilterHistoryMenu()
        {
            while (true)
            {
                var menuItems = new (string Key, string Title, string Desc)[]
                {
            ("1", "Filter by Pipeline", "Show runs for a specific pipeline"),
            ("2", "Filter by Result", "Show runs by execution result"),
            ("3", "Filter by Date", "Show runs from a specific date"),
            ("4", "Back", "Return to Run History")
                };

                mh.DisplayMenu("Filter Run History", menuItems);

                int choice = mh.GetMenuSelection(menuItems.Length);
                mh.ClearConsole();

                switch (choice)
                {
                    case 1:
                        await FilterByPipeline();
                        break;

                    case 2:
                        await FilterByResult();
                        break;

                    case 3:
                        await FilterByDate();
                        break;

                    case 4:
                        return;
                }
                mh.ClearConsole();
            }
        }

        private static async Task FilterByPipeline()
        {
            var selectedPipeline = await mh.SelectItem(
                () => pipelineRepository.GetPipelines(),
                "Pipelines",
                "Select a Pipeline ID",
                p => p.PipelineId
            );

            if (selectedPipeline == null)
                return;

            await mh.Paginate(
                (page, pageSize) => repository.GetRunHistoryByPipeline(
                    selectedPipeline.PipelineId, page, pageSize
                ),
                $"Run History - {selectedPipeline.Name}",
                pageSize: 10
            );
        }

        private static async Task FilterByResult()
        {
            var results = new (string Key, string Title, string Desc)[]
            {
        ("1", "SUCCESS", "Show successful runs"),
        ("2", "FAILED", "Show failed runs"),
            };

            mh.DisplayMenu("Filter by Result", results);

            int choice = mh.GetMenuSelection(results.Length);

            string selectedResult = choice switch
            {
                1 => "SUCCESS",
                2 => "FAILED",
                _ => ""
            };

            if (string.IsNullOrEmpty(selectedResult))
                return;

            mh.ClearConsole();

            await mh.Paginate(
                (page, pageSize) => repository.GetRunHistoryByResult(
                    selectedResult, page, pageSize
                ),
                $"Run History - {selectedResult}",
                pageSize: 20
            );
        }

        private static async Task FilterByDate()
        {
            DateTime selectedDate;

            while (true)
            {
                string input = mh.GetStringInput(
                    "Enter date (YYYY-MM-DD)"
                );

                if (DateTime.TryParseExact(
                    input,
                    "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out selectedDate))
                {
                    break;
                }

                Console.WriteLine("Invalid date. Please use YYYY-MM-DD.");
            }

            await mh.Paginate(
                (page, pageSize) => repository.GetRunHistoryByDate(
                    selectedDate, page, pageSize
                ),
                $"Run History - {selectedDate:yyyy-MM-dd}",
                pageSize: 20
            );
        }


        public static void PrintRunInformation(IEnumerable<dynamic> runInfo)
        {
            var run = runInfo.FirstOrDefault();

            if (run == null)
            {
                Console.WriteLine("No run information found.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine(new string('=', 55));
            Console.WriteLine("                    RUN DETAILS");
            Console.WriteLine(new string('=', 55));

            Console.Write($"Run ID: ");
            mh.WriteLineColored($"{run.RunId}", ConsoleColor.DarkYellow);
            Console.ResetColor();

            Console.WriteLine();
            Console.Write("Result: ");
            ConsoleColor col = (run.Result == "SUCCESS" ? ConsoleColor.Green : ConsoleColor.Red);
            mh.WriteLineColored(run.Result, col);

            Console.WriteLine();
            Console.WriteLine("Pipeline Information");
            Console.WriteLine(new string('-', 55));

            Console.WriteLine($"{"Property",-22}{"Value"}");
            Console.WriteLine(new string('-', 55));

            Console.WriteLine($"{"Pipeline",-22}{run.PipelineName}");
            Console.WriteLine($"{"Project",-22}{run.ProjectName}");
            Console.WriteLine($"{"Date",-22}{run.Date}");
            Console.WriteLine($"{"Total Run Time",-22}{run.TotalRunTime} sec");

            Console.WriteLine(new string('=', 55));
        }

        public static void PrintStepResults(IEnumerable<dynamic> stepResults)
        {
            var data = stepResults.ToList();

            if (!data.Any())
            {
                Console.WriteLine("No step results found.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Step Results");
            Console.WriteLine(new string('-', 55));

            mh.WriteLineColored(
                $"{"Order",-10}{"Step",-18}{"Status",-12}{"Runtime"}",
                ConsoleColor.Green
            );

            Console.WriteLine(new string('-', 55));

            foreach (var step in data)
            {
                Console.Write(
                    $"{step.step_order,-10}" +
                    $"{step.step_name,-18}"
                );

                mh.WriteColored(
                    $"{step.status,-12}",
                    step.status == "SUCCESS"
                    ? ConsoleColor.Green
                    : step.status == "SKIPPED"
                    ? ConsoleColor.DarkYellow
                    : ConsoleColor.Red
                    );

                Console.WriteLine($"{step.run_time} sec");
            }

            Console.WriteLine(new string('=', 55));
        }


        private static void PrintRunHistoryTable(
    string title,
    IEnumerable<dynamic> items)
        {
            const int minTableWidth = 55;

            var data = items.ToList();

            if (!data.Any())
            {
                Console.WriteLine("No data found.");
                return;
            }

            var firstRow = (IDictionary<string, object>)data.First();

            string[] headers = firstRow.Keys.ToArray();

            var rows = data.Select(item =>
            {
                var row = (IDictionary<string, object>)item;

                return headers.Select(header =>
                    row[header]?.ToString() ?? ""
                ).ToArray();

            }).ToList();

            int[] widths = headers.Select((header, i) =>
                Math.Max(header.Length, rows.Max(row => row[i].Length))
            ).ToArray();

            int totalWidth = Math.Max(
                minTableWidth,
                widths.Sum() + widths.Length * 3
            );

            int padding = Math.Max(
                0,
                (totalWidth - title.Length) / 2
            );

            Console.WriteLine(new string('=', totalWidth));

            mh.WriteLineColored(
                $"{new string(' ', padding)}{title.ToUpper()}",
                ConsoleColor.DarkYellow
            );

            Console.WriteLine(new string('=', totalWidth));
            Console.WriteLine();

            for (int i = 0; i < headers.Length; i++)
            {
                mh.WriteColored(
                    headers[i].PadRight(widths[i] + 3),
                    ConsoleColor.Green
                );
            }

            Console.WriteLine();
            Console.WriteLine(new string('-', totalWidth));

            foreach (var row in rows)
            {
                for (int i = 0; i < row.Length; i++)
                {
                    ConsoleColor color;

                    if (headers[i].Equals(
                        "RunId",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        color = ConsoleColor.Green;
                    }
                    else if (headers[i].Equals(
                        "Result",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        color = row[i].ToUpperInvariant() switch
                        {
                            "SUCCESS" => ConsoleColor.Green,
                            "FAILED" => ConsoleColor.Red,
                            _ => ConsoleColor.White
                        };
                    }
                    else
                    {
                        color = ConsoleColor.White;
                    }

                    mh.WriteColored(
                        row[i].PadRight(widths[i] + 3),
                        color
                    );
                }

                Console.WriteLine();
            }

            Console.WriteLine(new string('=', totalWidth));
        }
    }
}