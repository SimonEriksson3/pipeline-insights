using Dapper;
using MySqlConnector;
using pipeline_insights.Models;

namespace pipeline_insights.Data.Repositories
{
    public class ProjectRepository
    {
        public async Task<IEnumerable<Project>> GetProjects()
        {
            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            const string sql = @"SELECT p.project_id, p.name, p.status 
                FROM Projects AS p";

            var projects = await connection.QueryAsync<Project>(sql);

            return projects;
        }

        public async Task<IEnumerable<dynamic>> GetDetails(int page, int pageSize)
        {
            const string sql = @"SELECT p.project_id AS ProjectID,
                                 p.name AS ProjectName,
                                 p.status AS ProjectStatus,
                                 pi.pipeline_id AS PipelineID,
                                 pi.name AS PipelineName
                                 FROM Projects p
                                 LEFT JOIN Pipelines pi
                                 ON p.project_id = pi.project_id
                                 LIMIT @PageSize OFFSET @Offset";
            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            int offset = (page - 1) * pageSize;

            var results = await connection.QueryAsync(
                sql,
                new { PageSize = pageSize, Offset = offset }
            );

            return results;
        }

        public async Task<IEnumerable<Project>> SearchProjects(string keyword)
        {
            const string sql = @"
                SELECT p.project_id, p.name, p.status
                FROM Projects AS p
                WHERE p.name LIKE CONCAT('%', @Keyword, '%')
                ORDER BY p.name;";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            return await connection.QueryAsync<Project>(
                sql,
                new { Keyword = keyword }
            );
        }

        public async Task<int> AddProject(Project project)
        {
            const string sql = @"
                INSERT INTO Projects (name, status)
                VALUES(@Name, @Status);";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            int affectedRows = await connection.ExecuteAsync(sql, project);

            return affectedRows;
        }

        public async Task<int> UpdateProject(Project project)
        {
            const string sql = @"
                UPDATE Projects AS p
                SET p.name = @Name, p.status = @Status
                WHERE p.project_id = @ProjectId;";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            int affectedRows = await connection.ExecuteAsync(sql, project);

            return affectedRows;
        }

        public async Task<int> DeleteProject(Project project)
        {
            const string sql = @"
                DELETE FROM Projects AS p
                WHERE p.project_id = @ProjectId;";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            int affectedRows = await connection.ExecuteAsync(sql, project);

            return affectedRows;
        }
    }
}
