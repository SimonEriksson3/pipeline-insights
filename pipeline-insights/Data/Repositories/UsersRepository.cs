using pipeline_insights.Models;
using Dapper;

namespace pipeline_insights.Data.Repositories
{
    public class UsersRepository
    {
        public async Task<IEnumerable<User>> GetUsers()
        {
            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            const string sql = @"
            SELECT u.user_id AS UserId, u.username AS Username, u.email AS Email
            FROM Users AS u";
            var users = await connection.QueryAsync<User>(sql);
            return users;
        }

        public async Task<IEnumerable<dynamic>> GetUserProjects(int page, int pageSize)
        {
            const string sql = @"
                SELECT u.user_id AS UserId, 
                u.username AS Username, 
                u.email AS Email, 
                p.project_id AS ProjectId, 
                p.name AS ProjectName, 
                p.status AS Status 
                FROM Users AS u
                LEFT JOIN UserProjects AS up 
                ON up.user_id = u.user_id 
                LEFT JOIN Projects AS p 
                ON p.project_id = up.project_id
                ORDER BY u.user_id, p.project_id
                LIMIT @PageSize OFFSET @Offset";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            int offset = (page - 1) * pageSize;

            var results = await connection.QueryAsync(sql,
                new
                {
                    PageSize = pageSize,
                    Offset = offset
                });

            return results;
        }

        public async Task<IEnumerable<User>> SearchUsers(string keyword)
        {
            const string sql = @"
                SELECT u.user_id, u.username, u.email
                FROM Users AS u
                WHERE u.username LIKE CONCAT('%', @Keyword, '%')
                OR u.email LIKE CONCAT('%', @Keyword, '%')
                ORDER BY u.username;";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            return await connection.QueryAsync<User>(
                sql,
                new { Keyword = keyword }
            );
        }

        public async Task<int> DeleteUser(User user)
        {
            const string sql = @"
                DELETE FROM Users AS s 
                WHERE s.user_id = @UserId;";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            int affectedRows = await connection.ExecuteAsync(sql, new {UserId = user.UserId});
            return affectedRows;
        }

        public async Task<int> UpdateUser(User user)
        {
            const string sql = @"
                UPDATE Users AS s 
                SET s.email = @Email, 
                s.username = @Username 
                WHERE s.user_id = @UserId";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            int affectedRows = await connection.ExecuteAsync(sql, new
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email
            });
            return affectedRows;
        }

        public async Task<int> AddUser(User user)
        {
            const string sql = @"
                INSERT INTO 
                Users (username, email) 
                VALUES (@Username, @Email);";
            
            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            int affectedRows = await connection.ExecuteAsync(sql, new { 
                Username = user.Username, 
                Email = user.Email});

            return affectedRows;
        }

        public async Task<int> AddUserProject(User user, Project project)
        {
            const string sql = @"
                INSERT INTO 
                UserProjects (user_id, project_id) 
                VALUES (@UserId, @ProjectId);";
            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            int affectedRows = await connection.ExecuteAsync(sql, new { UserId = user.UserId, ProjectId = project.ProjectId });

            return affectedRows;
        }

        public async Task<int> DeleteUserProject(User user, Project project)
        {
            const string sql = @"
                DELETE FROM 
                UserProjects AS u 
                WHERE u.user_id = @UserId 
                AND u.project_id = @ProjectId;";
            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            int affectedRows = await connection.ExecuteAsync(sql, new { UserId = user.UserId, ProjectId = project.ProjectId });

            return affectedRows;
        }

        public async Task<IEnumerable<Project>> GetProjectsFromUser(User user)
        {
            const string sql = @"
                SELECT p.project_id, p.name, p.status
                FROM Projects AS p
                INNER JOIN UserProjects AS up ON up.project_id = p.project_id
                INNER JOIN Users AS u ON up.user_id = u.user_id 
                WHERE u.user_id = @UserId";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            var results = await connection.QueryAsync<Project>(sql, new { UserId = user.UserId });

            return results;
        }

        public async Task<bool> UserProjectExists(User user, Project project)
        {
            const string sql = @"
                SELECT COUNT(*) 
                FROM UserProjects 
                WHERE user_id = @UserId 
                AND project_id = @ProjectId;";
            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            int count = await connection.ExecuteScalarAsync<int>(sql, new { UserId = user.UserId, ProjectId = project.ProjectId });
            return count > 0;
        }
    }
}
