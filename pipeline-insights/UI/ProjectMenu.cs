
using MySqlConnector;
using pipeline_insights.Data.Repositories;
using pipeline_insights.Models;

namespace pipeline_insights.UI
{
    public static class ProjectMenu
    {
        private static readonly MenuHelper mh = new MenuHelper();
        private static readonly ProjectRepository repository = new ProjectRepository();

        public static async Task RunLoop()
        {

            while (true)
            {
                var menuItems = new (string Key, string Title, string Desc)[]
                {
                    ("1", "View Projects",   "Display all projects"),
                    ("2", "View Project Details", "See projects and its pipelines"),
                    ("3", "Create Project",  "Add a new project"),
                    ("4", "Update Project",  "Edit an existing project"),
                    ("5", "Delete Project",  "Remove a project"),
                    ("6", "Back",            "Return to the main menu")
                };
                mh.DisplayMenu("Projects", menuItems);
                int choice = mh.GetMenuSelection(menuItems.Length);
                Console.Clear();
                switch (choice)
                {
                    case 1:
                        var projects = await mh.LoadData(repository.GetProjects);
                        mh.PrintTable("Projects", projects);
                        break;
                    case 2:
                        var projectDetails = await mh.LoadData(repository.GetDetails);
                        mh.PrintTable("Project Details", projectDetails);
                        break;
                    case 3:
                        await CreateProject();
                        break;
                    case 4:
                        await UpdateProject();
                        break;
                    case 5:
                        await DeleteProject();
                        break;
                    case 6:
                        return; //Breaks loop and returns to MainMenu
                }
                Console.WriteLine("Press any key to continue..");
                Console.ReadKey();
                Console.Clear();
            }
        }

        private static async Task CreateProject()
        {
            Project project = new Project
            {
                Name = mh.GetStringInput("Enter the name of the new project"),
                Status = mh.GetProjectStatusInput("Enter the status of the new project")
            };
            if (mh.GetConfirmation("Are you sure you want to create this project?"))
            {
                try
                {
                    int affectedRows = await repository.AddProject(project);
                    if (affectedRows > 0)
                    {
                        Console.WriteLine("Project created successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Failed to create project.");
                    }
                }
                catch (MySqlException ex)
                {
                    mh.PrintError($"Error creating project: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Project creation canceled.");
            }
        }

        private static async Task UpdateProject()
        {
            var projects = await mh.LoadData(repository.GetProjects);

            if (!projects.Any())
            {
                Console.WriteLine("No projects available.");
                return;
            }

            mh.PrintTable("Projects", projects);
            var validIds = projects.Select(p => p.ProjectId);
            int projectId = mh.GetIdSelection("Enter the ID of the project you want to update", validIds);
            var projectToUpdate = projects.FirstOrDefault(p => p.ProjectId == projectId);
            if (projectToUpdate == null)
            {
                Console.WriteLine($"No project found with ID {projectId}.");
                return;
            }
            string newName = mh.GetStringInput($"Enter new name for project '{projectToUpdate.Name}' (leave blank to keep current)", true);
            string newStatus = mh.GetProjectStatusInput($"Enter new status for project '{projectToUpdate.Status}' (leave blank to keep current)");
            if (!string.IsNullOrWhiteSpace(newName))
                projectToUpdate.Name = newName;
            if (!string.IsNullOrWhiteSpace(newStatus))
                projectToUpdate.Status = newStatus;
            if (mh.GetConfirmation("Are you sure you want to update this project?"))
            {
                try
                {
                    int affectedRows = await repository.UpdateProject(projectToUpdate);

                    if (affectedRows > 0)
                    {
                        Console.WriteLine($"Project '{projectToUpdate.Name}' has been updated.");
                    }
                    else
                    {
                        Console.WriteLine("No changes were made to the project.");
                    }
                }
                catch (MySqlException ex)
                {
                    mh.PrintError($"Error updating project: {ex.Message}");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Project update canceled.");
            }
        }

        private static async Task DeleteProject()
        {
            var projects = await mh.LoadData(repository.GetProjects);

            if (!projects.Any())
            {
                Console.WriteLine("No projects available.");
                return;
            }

            mh.PrintTable("Projects", projects);
            var validIds = projects.Select(p => p.ProjectId);
            int projectId = mh.GetIdSelection("Enter the ID of the project you want to delete", validIds);
            var projectToDelete = projects.FirstOrDefault(p => p.ProjectId == projectId);
            if (projectToDelete == null)
            {
                Console.WriteLine($"No project found with ID {projectId}.");
                return;
            }
            if (mh.GetConfirmation("Are you sure you want to delete this project?"))
            {
                try
                {
                    int affectedRows = await repository.DeleteProject(projectToDelete);
                    if (affectedRows > 0)
                    {
                        Console.WriteLine($"Project '{projectToDelete.Name}' has been deleted.");
                    }
                    else
                    {
                        Console.WriteLine("No project was deleted.");
                    }
                } catch (MySqlException ex) when (ex.Number == 1451)
                {
                    mh.PrintError($"Project '{projectToDelete.Name} (ID: {projectToDelete.ProjectId})' cannot be deleted because it has pipelines associated with it.");
                }
                catch (MySqlException ex)
                {
                    mh.PrintError($"Error deleting project: {ex.Message}");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Project deletion canceled.");
            }
        }
    }
}
