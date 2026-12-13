using MySqlConnector;
using pipeline_insights.Data.Repositories;
using pipeline_insights.Models;

namespace pipeline_insights.UI
{
    public class UsersMenu
    {
        private static readonly MenuHelper mh = new MenuHelper();
        private static readonly UsersRepository repository = new UsersRepository();
        private static readonly ProjectRepository projectRepository = new ProjectRepository();

        public static async Task RunLoop()
        {
            while (true)
            {
                var menuItems = new (string Key, string Title, string Desc)[]
                {
                    ("1", "View Users",    "Display all users"),
                    ("2", "View User Projects",   "See projects assigned to users"),
                    ("3", "Search Users", "Search users by keyword"),
                    ("4", "Create User",   "Add a new user"),
                    ("5", "Update User",   "Edit an existing user"),
                    ("6", "Delete User",   "Remove a user"),
                    ("7", "Manage User Projects", "View and manage user projects"),
                    ("8", "Back",          "Return to the main menu")
                };
                mh.DisplayMenu("Users", menuItems);
                int choice = mh.GetMenuSelection(menuItems.Length);
                bool skipPause = false;
                mh.ClearConsole();
                switch (choice)
                {
                    case 1:
                        var users = await mh.LoadData(repository.GetUsers);
                        mh.PrintTable("Users", users);
                        break;
                    case 2:
                        await mh.Paginate(repository.GetUserProjects, "User Projects");
                        skipPause = true;
                        break;
                    case 3:
                        await SearchUsers();
                        break;
                    case 4:
                        await CreateUser();
                        break;
                    case 5:
                        await UpdateUser();
                        break;
                    case 6:
                        await DeleteUser();
                        break;
                    case 7:
                        await ManageUserProjects();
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

        private static async Task ManageUserProjects()
        {
            var targetUser = await mh.SelectItem(
                repository.GetUsers,
                "Users",
                "Enter the ID of the user whose projects you want to manage",
                u => u.UserId
            );

            if (targetUser == null)
            {
                Console.WriteLine("User not found.");
                return;
            }
            mh.ClearConsole(); 
            while (true)
            {
                var menuItems = new (string Key, string Title, string Desc)[]
                {
                    ("1", "View Assigned Projects",    "See projects assigned to users"),
                    ("2", "Assign Project",   "Assign a project to a user"),
                    ("3", "Remove Project", "Remove a project from a user"),
                    ("4", "Back",          "Return to user menu")
                };
                mh.DisplayMenu($"Manage Projects for {targetUser.Username}", menuItems);
                int choice = mh.GetMenuSelection(menuItems.Length);
                bool skipPause = false;
                mh.ClearConsole();

                switch (choice)
                {
                    case 1:
                        var projects = await repository.GetProjectsFromUser(targetUser);
                        if (!projects.Any())
                        {
                            Console.WriteLine($"User '{targetUser.Username}' has no assigned projects.");
                        }
                        else
                        {
                            mh.PrintTable($"Projects for user {targetUser.Username}", projects);
                        }
                        break;
                    case 2:
                        await AssignProjectToUser(targetUser);
                        break;
                    case 3:
                        await RemoveProjectFromUser(targetUser);
                        break;
                    case 4:
                        return;
                }

                if (!skipPause)
                {
                    Console.WriteLine("Press any key to continue..");
                    Console.ReadKey();
                }
                mh.ClearConsole();
            }
        }

        private static async Task RemoveProjectFromUser(User targetUser)
        {
            var assignedProjects = await repository.GetProjectsFromUser(targetUser);

            if (!assignedProjects.Any())
            {
                Console.WriteLine($"User '{targetUser.Username}' has no assigned projects.");
                return;
            }

            var targetProject = await mh.SelectItem(
                () => Task.FromResult(assignedProjects),
                "Assigned Projects",
                "Enter the ID of the project you want to remove from this user",
                p => p.ProjectId
            );

            if (targetProject == null)
            {
                Console.WriteLine("Project not found.");
                return;
            }

            if (mh.GetConfirmation(
                $"Do you want to remove project '{targetProject.Name}' from user '{targetUser.Username}'?"))
            {
                try
                {
                    int affectedRows = await repository.DeleteUserProject(
                        targetUser,
                        targetProject
                    );

                    if (affectedRows > 0)
                    {
                        Console.WriteLine(
                            $"Project '{targetProject.Name}' successfully removed from user '{targetUser.Username}'."
                        );
                    }
                    else
                    {
                        Console.WriteLine("Failed to remove the project.");
                    }
                }
                catch (MySqlException ex)
                {
                    mh.PrintError($"Error removing project: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Project removal canceled.");
            }
        }

        private static async Task AssignProjectToUser(User targetUser)
        {
            var targetProject = await mh.SelectItem(
                projectRepository.GetProjects,
                "Projects",
                "Enter the ID of the project you want to assign to this user",
                p => p.ProjectId
                );

            if (targetProject == null)
            {
                Console.WriteLine("Project not found.");
                return;
            }

            try
            {
                bool alreadyAssigned = await repository
                    .UserProjectExists(targetUser, targetProject);

                if (alreadyAssigned)
                {
                    Console.WriteLine(
                        $"User '{targetUser.Username}' is already assigned to project '{targetProject.Name}'."
                    );
                    return;
                }

                if (mh.GetConfirmation(
                    $"Do you want to assign project '{targetProject.Name}' to user '{targetUser.Username}'?"))
                {
                    int affectedRows = await repository.AddUserProject(
                        targetUser,
                        targetProject
                    );

                    if (affectedRows > 0)
                    {
                        Console.WriteLine(
                            $"Project '{targetProject.Name}' successfully assigned to user '{targetUser.Username}'."
                        );
                    }
                    else
                    {
                        Console.WriteLine("Failed to assign the project.");
                    }
                }
                else
                {
                    Console.WriteLine("Project assignment canceled.");
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                mh.PrintError("This user is already assigned to that project.");
            }
            catch (MySqlException ex)
            {
                mh.PrintError($"Error assigning project: {ex.Message}");
            }
        }

        private static async Task SearchUsers()
        {
            string keyword = mh.GetStringInput("Enter a keyword to search for (matches anywhere in the name)");

            var results = await mh.LoadData(
                () => repository.SearchUsers(keyword)
                );

            mh.PrintTable($"Search Results For '{keyword}'", results);
        }

        private static async Task DeleteUser()
        {
            var targetUser = await mh.SelectItem(
                repository.GetUsers,
                "Users",
                "Enter the ID of the user you want to delete",
                u => u.UserId
            );

            if (targetUser == null)
            {
                Console.WriteLine("User not found.");
                return;
            }

            if (mh.GetConfirmation($"Are you sure you want to delete user '{targetUser.Username}'?"))
            {
                try
                {
                    int affectedRows = await repository.DeleteUser(targetUser);

                    if (affectedRows > 0)
                    {
                        Console.WriteLine($"User '{targetUser.Username}' has been deleted successfully.");
                    }
                    else
                    {
                        Console.WriteLine("No user was deleted.");
                    }
                }
                catch (MySqlException ex) when (ex.Number == 1451)
                {
                    mh.PrintError($"Cannot delete user '{targetUser.Username}' because the user is still referenced by other records.");
                }
                catch (MySqlException ex)
                {
                    mh.PrintError($"Error deleting user: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("User deletion canceled.");
            }
        }

        private static async Task UpdateUser()
        {
            var targetUser = await mh.SelectItem(
                repository.GetUsers,
                "Users",
                "Enter the ID of the user you want to update",
                u => u.UserId
            );

            if (targetUser == null)
            {
                Console.WriteLine("User not found.");
                return;
            }

            string newUsername = mh.GetStringInput(
                $"Enter new username for '{targetUser.Username}' (leave blank to keep current)",
                true
            );

            Console.Write($"Current email address: ");
            mh.WriteColored(targetUser.Email, ConsoleColor.Green);
            string newEmail = mh.GetEmailInput(
                $"Enter new email for '{targetUser.Username}' (leave blank to keep current)",
                true
            );
            

            bool hasChanges = false;

            if (!string.IsNullOrWhiteSpace(newUsername) &&
                newUsername != targetUser.Username)
            {
                string oldUsername = targetUser.Username;
                targetUser.Username = newUsername;
                Console.WriteLine($"Username: {oldUsername} -> {targetUser.Username}");
                hasChanges = true;
            }

            if (!string.IsNullOrWhiteSpace(newEmail) &&
                newEmail != targetUser.Email)
            {
                string oldEmail = targetUser.Email;
                targetUser.Email = newEmail;
                Console.WriteLine($"Email: {oldEmail} -> {targetUser.Email}");
                hasChanges = true;
            }

            if (!hasChanges)
            {
                Console.WriteLine("No changes were made to the user.");
                return;
            }

            if (mh.GetConfirmation("Are you sure you want to update this user?"))
            {
                try
                {
                    int affectedRows = await repository.UpdateUser(targetUser);

                    if (affectedRows > 0)
                    {
                        Console.WriteLine($"User '{targetUser.Username}' updated successfully.");
                    }
                    else
                    {
                        Console.WriteLine("No changes were made to the user.");
                    }
                }
                catch (MySqlException ex) when (ex.Number == 1062)
                {
                    mh.PrintError("That username or email address is already in use.");
                }
                catch (MySqlException ex)
                {
                    mh.PrintError($"Error updating user: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("User update canceled.");
            }
        }

        private static async Task CreateUser()
        {
            string username = mh.GetStringInput("Enter username");
            string email = mh.GetEmailInput("Enter email");

            User user = new User
            {
                Username = username,
                Email = email
            };

            if (!mh.GetConfirmation($"Are you sure you want to add user '{username}' with email address '{email}'?")) return;

            try
            {
                int affectedRows = await repository.AddUser(user);

                if (affectedRows > 0)
                {
                    Console.WriteLine($"User '{username}' created successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to create the user.");
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                Console.WriteLine("A user with that username or email already exists.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error creating user: {ex.Message}");
            }
        }

    }
}
