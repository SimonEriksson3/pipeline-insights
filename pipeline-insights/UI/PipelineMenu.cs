using MySqlConnector;
using pipeline_insights.Data.Repositories;
using pipeline_insights.Models;

namespace pipeline_insights.UI
{
    public class PipelineMenu
    {
        private static readonly MenuHelper mh = new MenuHelper();
        private static readonly PipelineRepository repository = new PipelineRepository();
        private static readonly ProjectRepository projectRepository = new ProjectRepository();

        public static async Task RunLoop()
        {
            while (true)
            {
                var menuItems = new (string Key, string Title, string Desc)[]
                {
                    ("1", "View Pipelines",  "Display all pipelines"),
                    ("2", "View Pipeline Details","See pipeline and its steps"),
                    ("3", "Search Pipelines", "Search pipelines by keyword"),
                    ("4", "Create Pipeline", "Add a new pipeline"),
                    ("5", "Update Pipeline", "Edit an existing pipeline"),
                    ("6", "Delete Pipeline", "Remove a pipeline"),
                    ("7", "Manage Steps",    "View and manage pipeline steps"),
                    ("8", "Back",            "Return to the main menu")
                };
                mh.DisplayMenu("Pipelines", menuItems);
                int choice = mh.GetMenuSelection(menuItems.Length);
                bool skipPause = false;
                mh.ClearConsole();
                switch (choice)
                {
                    case 1:
                        var pipelines = await mh.LoadData(repository.GetPipelines);
                        mh.PrintTable("Pipelines", pipelines);
                        break;
                    case 2:
                        await PaginatePipelineDetails(repository.GetDetails, repository.GetPipelineDetailsCount, "Pipeline Details", 10);
                        skipPause = true;
                        break;
                    case 3:
                        await SearchPipelines();
                        break;
                    case 4:
                        await CreatePipeline();
                        break;
                    case 5:
                        await UpdatePipeline();
                        break;
                    case 6:
                        await DeletePipeline();
                        break;
                    case 7:
                        await ManageSteps();
                        skipPause = true;
                        break;
                    case 8:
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

        private static async Task SearchPipelines()
        {
            string keyword = mh.GetStringInput("Enter a keyword to search for (matches anywhere in the name)");

            var results = await mh.LoadData(
                () => repository.SearchPipelines(keyword)
                );

            mh.PrintTable($"Search Results For '{keyword}'", results);
        }

        private static async Task CreatePipeline()
        {
            var targetProject = await mh.SelectItem(
                projectRepository.GetProjects,
                "Projects",
                "Enter the ID of the project you want to associate with the new pipeline",
                p => p.ProjectId
                );

            if (targetProject == null)
            {
                Console.WriteLine("Project not found.");
                return;
            }
            string pipelineName = mh.GetStringInput("Enter the name of the new pipeline");

            Pipeline pipeline = new Pipeline
            {
                Name = pipelineName,
                ProjectId = targetProject.ProjectId
            };

            try
            {
                int affectedRows = await repository.AddPipeline(pipeline);

                if (affectedRows > 0)
                {
                    Console.WriteLine($"Pipeline '{pipelineName}' for project '{targetProject.Name}' created successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to create the pipeline.");
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error creating pipeline: {ex.Message}");
            }
        }

        private static async Task UpdatePipeline()
        {
            var targetPipeline = await mh.SelectItem(
                repository.GetPipelines,
                "Pipelines",
                "Enter the ID of the pipeline you want to update",
                p => p.PipelineId
                );

            if (targetPipeline == null)
            {
                Console.WriteLine("Pipeline not found.");
                return;
            }
            
            bool changeAssociatedProject = mh.GetConfirmation("Do you want to change the associated project?");
            Project? targetProject = null;
            if (changeAssociatedProject)
            {
                targetProject = await mh.SelectItem(
                projectRepository.GetProjects,
                "Projects",
                "Enter the ID of the project you want this pipeline to be associated with",
                p => p.ProjectId
                );

                if (targetProject == null)
                {
                    Console.WriteLine("Project not found.");
                    return;
                }
            }

            string newName = mh.GetStringInput($"Enter new name for pipeline '{targetPipeline.Name}' (leave blank to keep current)", true);

            if (!string.IsNullOrWhiteSpace(newName))
            {
                string oldName = targetPipeline.Name;
                targetPipeline.Name = newName;
                Console.WriteLine($"Name: {oldName} -> {targetPipeline.Name}");
            }
            if (targetProject != null)
            {
                targetPipeline.ProjectId = targetProject.ProjectId;
                Console.WriteLine($"Associated project: {targetProject.Name} (ID: {targetProject.ProjectId})");
            }
            
            if (!string.IsNullOrWhiteSpace(newName) || targetProject != null)
            {
                if (mh.GetConfirmation("Are you sure you want to update this pipeline?"))
                {
                    try
                    {
                        int affectedRows = await repository.UpdatePipeline(targetPipeline);

                        if (affectedRows > 0)
                        {
                            Console.WriteLine($"Pipeline {targetPipeline.Name} updated successfully.");
                        }
                        else
                        {
                            Console.WriteLine("No changes were made to the pipeline.");
                        }
                    } catch (MySqlException ex)
                    {
                        mh.PrintError($"Error updating pipeline: {ex.Message}");
                    }
                } else
                {
                    Console.WriteLine("Pipeline update canceled.");
                }
            }
        }

        private static async Task DeletePipeline()
        {
            var targetPipeline = await mh.SelectItem(
                repository.GetPipelines,
                "Pipelines",
                "Enter the ID of the pipeline you want to delete",
                p => p.PipelineId
                );

            if (targetPipeline == null)
            {
                Console.WriteLine("Pipeline not found.");
                return;
            }

            if (mh.GetConfirmation("Are you sure you want to delete this pipeline?"))
            {
                try
                {
                    int affectedRows = await repository.DeletePipeline(targetPipeline);
                    if (affectedRows > 0)
                    {
                        Console.WriteLine($"Pipeline '{targetPipeline.Name}' has been deleted successfully.");
                    }
                    else
                    {
                        Console.WriteLine("No project was deleted.");
                    }
                } catch (MySqlException ex) when (ex.Number == 1451) // Foreign key constraint violation
                {
                    mh.PrintError($"Cannot delete pipeline '{targetPipeline.Name}' because it has associated run history.");
                }
                catch (MySqlException ex)
                {
                    mh.PrintError($"Error deleting pipeline: {ex.Message}");
                }
            } else
            {
                Console.WriteLine("Pipeline deletion canceled.");
            }
        }

        private static async Task ManageSteps()
        {
            var targetPipeline = await mh.SelectItem(
                repository.GetPipelines,
                "Pipelines",
                "Enter the ID of the pipeline you want to manage steps for",
                p => p.PipelineId
                );

            if (targetPipeline == null)
            {
                Console.WriteLine("Pipeline not found.");
                return;
            }

            await StepsMenu(targetPipeline);
        }

        private static async Task StepsMenu(Pipeline pipeline)
        {
            var menuItems = new (string key, string title, string desc)[]
            {
                ("1", "View steps", "See current steps associated with this pipeline" ),
                ("2", "Add steps", "Add new steps for this pipeline"),
                ("3", "Update step", "Update current associated steps"),
                ("4", "Delete step", "Delete a specific step"),
                ("5", "Change step order", "Change the order of the associated steps"),
                ("6", "Back", "Go back to pipeline menu")
            };
            while (true)
            {
                mh.ClearConsole();
                mh.DisplayMenu($"Manage steps for pipeline '{pipeline.Name}'", menuItems);

                int choice = mh.GetMenuSelection(menuItems.Length);

                switch (choice)
                {
                    case 1:
                        
                        PrintPipelineAndTarget(pipeline);
                        PrintSteps(await repository.GetStepsForPipeline(pipeline));
                        break;
                    case 2:
                        await AddStep(pipeline);
                        break;
                    case 3:
                        await UpdateStep(pipeline);
                        break;
                    case 4:
                        await DeleteStep(pipeline);
                        break;
                    case 5:
                        await ChangeStepOrder(pipeline);
                        break;
                    case 6:
                        return;
                }
                Console.WriteLine("Press any key to continue..");
                Console.ReadKey();
            }
        }

        private static async Task ChangeStepOrder(Pipeline pipeline)
        {
            var steps = await repository.GetStepsForPipeline(pipeline);
            if (!steps.Any())
            {
                Console.WriteLine("No steps found for this pipeline.");
                return;
            }
            var targetStep = await mh.SelectItem(
                () => Task.FromResult(steps),
                "Steps",
                "Enter the step order you want to edit",
                s => s.StepOrder
            );
            if (targetStep == null)
            {
                Console.WriteLine("Step not found.");
                return;
            }
            int oldOrder = targetStep.StepOrder;

            int newOrder = mh.GetIntInput($"Enter new order for step '{targetStep.StepName}' (current order: {targetStep.StepOrder})", true);

            if (newOrder == -1 || newOrder == oldOrder)
                return;

            if (!mh.GetConfirmation("Confirm step order change?"))
                return;

            var conflictingStep = steps.FirstOrDefault(s => s.StepOrder == newOrder);

            try
            {
                if (conflictingStep != null)
                {
                    if (mh.GetConfirmation(
                        $"Step '{conflictingStep.StepName}' already uses order {newOrder}. Do you want to swap step orders?"))
                    {
                        bool success = await repository.SwapStepOrder(targetStep, conflictingStep);

                        Console.WriteLine(success
                            ? "Step orders swapped successfully."
                            : "Something went wrong.");
                    }
                    else
                    {
                        Console.WriteLine("Step order was not changed.");
                    }
                }
                else
                {
                    targetStep.StepOrder = newOrder;

                    int affectedRows = await repository.UpdateStep(targetStep);

                    Console.WriteLine(affectedRows > 0
                        ? "Step order updated successfully."
                        : "Failed to update step order.");
                }
            }
            catch (MySqlException ex)
            {
                mh.PrintError($"Error updating step order: {ex.Message}");
            }
        }

        private static async Task DeleteStep(Pipeline pipeline)
        {
            var steps = await repository.GetStepsForPipeline(pipeline);
            if (!steps.Any())
            {
                Console.WriteLine("No steps to delete.");
                return;
            }
            var targetStep = await mh.SelectItem(
                () => Task.FromResult(steps),
                "Steps",
                "Enter the step order you want to delete",
                s => s.StepOrder
            );
            if (targetStep == null)
            {
                Console.WriteLine("Step not found.");
                return;
            }
            if (mh.GetConfirmation($"Are you sure you want to delete step '{targetStep.StepName}'?"))
            {
                try
                {
                    int affectedRows = await repository.DeleteStep(targetStep);
                    if (affectedRows > 0)
                    {
                        Console.WriteLine($"Step '{targetStep.StepName}' deleted successfully.");
                    }
                    else
                    {
                        Console.WriteLine("No step was deleted.");
                    }
                }
                catch (MySqlException ex)
                {
                    mh.PrintError($"Error deleting step: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Step deletion canceled.");
            }
        }

        private static async Task UpdateStep(Pipeline pipeline)
        {
            var steps = await repository.GetStepsForPipeline(pipeline);
            if (!steps.Any())
            {
                Console.WriteLine("No steps to update.");
                return;
            }
            var targetStep = await mh.SelectItem(
                () => Task.FromResult(steps),
                "Steps",
                "Enter the order of the step you want to update",
                s => s.StepOrder
            );
            if (targetStep == null)
            {
                Console.WriteLine("Step not found.");
                return;
            }
            string newName = mh.GetStringInput($"Enter new name for step '{targetStep.StepName}' (leave blank to keep current)", true);
            string oldName = targetStep.StepName;
            if (!string.IsNullOrWhiteSpace(newName))
            {
                targetStep.StepName = newName;
                Console.WriteLine($"Name: {oldName} -> {targetStep.StepName}");
            }
            if (!string.IsNullOrWhiteSpace(newName))
            {
                if (mh.GetConfirmation("Are you sure you want to update this step?"))
                {
                    try
                    {
                        int affectedRows = await repository.UpdateStep(targetStep);
                        if (affectedRows > 0)
                        {
                            Console.WriteLine($"Step '{oldName}' updated successfully.");
                        }
                        else
                        {
                            Console.WriteLine("No changes were made to the step.");
                        }
                    }
                    catch (MySqlException ex)
                    {
                        mh.PrintError($"Error updating step: {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine("Step update canceled.");
                }
            }
        }

        private static async Task AddStep(Pipeline pipeline)
        {
            string stepName = mh.GetStringInput("Enter step name");
            int stepOrder = mh.GetIntInput("Enter step order (leave blank for next available order)", true);
            if (stepOrder == -1) // User left blank
            {
                var existingSteps = await repository.GetStepsForPipeline(pipeline);
                stepOrder = existingSteps.Any() ? existingSteps.Max(s => s.StepOrder) + 1 : 1;
            }
            PipelineStep step = new PipelineStep
            {
                StepName = stepName,
                PipelineId = pipeline.PipelineId,
                StepOrder = stepOrder,
            };
            try
            {
                int affectedRows = await repository.AddSteps(step);

                if (affectedRows > 0)
                {
                    Console.WriteLine($"Successfully added step to {pipeline.Name}");
                }
            } catch (MySqlException ex) when (ex.Number == 1062)
            {
                mh.PrintError($"Step order {stepOrder} is already in use. Please choose a different order.");
            }
            catch (MySqlException ex)
            {
                mh.PrintError($"Error adding step: {ex.Message}");
            }
        }

        private static void PrintPipelineAndTarget(Pipeline pipeline)
        {
            /*Console.WriteLine($"Target pipeline: {pipeline.Name} (ID: {pipeline.PipelineId})");
                        Console.WriteLine($"Associated project: {pipeline.ProjectName} (ID: {pipeline.ProjectId})");*/
            mh.WriteColored("Target pipeline: ", ConsoleColor.White);
            mh.WriteColored(pipeline.Name, ConsoleColor.DarkYellow);
            Console.Write(" (ID: ");
            mh.WriteColored(pipeline.PipelineId.ToString(), ConsoleColor.DarkYellow);
            Console.WriteLine(")");

            mh.WriteColored("Associated project: ", ConsoleColor.White);
            mh.WriteColored(pipeline.ProjectName ?? "Unknown", ConsoleColor.DarkYellow);
            Console.Write(" (ID: ");
            mh.WriteColored(pipeline.ProjectId.ToString(), ConsoleColor.DarkYellow);
            Console.WriteLine(")");
        }

        private static void PrintSteps(IEnumerable<PipelineStep> steps)
        {
            if (!steps.Any())
            {
                Console.WriteLine("\nNo steps assigned to this pipeline.");
                return;
            }

            mh.WriteLineColored("\nCurrent steps:", ConsoleColor.White);

            foreach (var step in steps.OrderBy(s => s.StepOrder))
            {
                Console.WriteLine(
                    $"{step.StepOrder}. {step.StepName}");
            }
        }

        public static async Task PaginatePipelineDetails(
    Func<int, int, Task<IEnumerable<dynamic>>> getPage,
    Func<Task<int>> getCount,
    string title,
    int pageSize = 3)
        {
            mh.WriteLineColored("Loading data...", ConsoleColor.DarkGray);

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
                mh.ClearConsole();    

                var pipelineDetails = await getPage(currentPage, pageSize);

                PrintPipelineDetails(pipelineDetails);

                Console.WriteLine($"\nPage {currentPage} of {totalPages}");

                mh.WriteColored("[N]", ConsoleColor.Green);
                Console.Write(" Next     ");

                mh.WriteColored("[P]", ConsoleColor.Cyan);
                Console.Write(" Previous     ");

                mh.WriteColored("[B]", ConsoleColor.Red);
                Console.WriteLine(" Back");

                // Läs in val tills användaren faktiskt byter sida eller lämnar menyn
                while (true)
                {
                    ConsoleKey key = Console.ReadKey(true).Key;

                    switch (key)
                    {
                        case ConsoleKey.N:
                            if (currentPage < totalPages)
                            {
                                currentPage++;
                                break;
                            }
                            continue;
                        case ConsoleKey.P:
                            if (currentPage > 1)
                            {
                                currentPage--;
                                break;
                            }
                            continue;
                        case ConsoleKey.B:
                            mh.ClearConsole();
                            return;

                        default:
                            continue;
                    }

                    break;
                }
            }
        }


        public static void PrintPipelineDetails(IEnumerable<dynamic> pipelines)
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
                    mh.WriteColored(row.PipelineName, ConsoleColor.DarkYellow);
                    Console.Write($" (ID: {pipelineId}) \n");
                    Console.WriteLine($"Project: {row.ProjectName} (ID: {row.ProjectID})");
                    Console.WriteLine("Steps:");
                }

                // A LEFT JOIN returns NULL when a pipeline has no steps
                if (row.StepID != null)
                {
                    mh.WriteLineColored(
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
    }
}
