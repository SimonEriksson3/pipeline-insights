using Dapper;
using pipeline_insights.Models;

namespace pipeline_insights.Data.Repositories
{
    public class ProjectRepository
    {
        public async Task<IEnumerable<Project>> GetProjects()
        {
            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            const string sql = "SELECT * FROM Projects";

            var projects = await connection.QueryAsync<Project>(sql);

            return projects;
        }
    }
}
