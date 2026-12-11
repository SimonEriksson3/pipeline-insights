using Dapper;
using pipeline_insights.Models;

namespace pipeline_insights.Data.Repositories
{
    public class RunHistoryRepository
    {
        public async Task<IEnumerable<dynamic>> GetRunHistory(int page, int pageSize)
        {
            const string sql = @"
                SELECT rh.run_id AS RunId, 
                p.name AS PipelineName, 
                rh.result AS Result, 
                rh.date AS Date, 
                rh.run_time AS RunTime 
                FROM RunHistory rh 
                INNER JOIN Pipelines p 
                ON rh.pipeline_id = p.pipeline_id
                ORDER BY rh.date DESC, rh.run_id DESC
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

        public async Task<IEnumerable<RunHistory>> GetRunHistoryForSelection()
        {
            const string sql = @"
                SELECT
                rh.run_id AS RunId,
                rh.pipeline_id AS PipelineId,
                rh.result AS Result,
                rh.date AS Date,
                rh.run_time AS RunTime
                FROM RunHistory rh
                ORDER BY rh.date DESC, rh.run_id DESC;";
            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            return await connection.QueryAsync<RunHistory>(sql);
        }

        public async Task<IEnumerable<dynamic>> GetStepResults(int runId) {
            const string sql = @"
                SELECT p.step_order,
                p.step_name,
                r.status,
                r.run_time
                FROM PipelineSteps AS p
                INNER JOIN ResultForSteps AS r 
                ON r.step_id = p.step_id 
                WHERE r.run_id = @RunId
                ORDER BY p.step_order;";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            return await connection.QueryAsync(sql, new { RunId = runId });
        }

        public async Task<IEnumerable<dynamic>> GetRunInformation(int runId)
        {
            const string sql = @"
                SELECT rh.run_id AS RunId,
                rh.result AS Result,
                rh.pipeline_id AS PipelineId,
                pi.name AS PipelineName,
                pr.name AS ProjectName,
                rh.date AS Date,
                rh.run_time AS TotalRunTime 
                FROM RunHistory AS rh 
                INNER JOIN Pipelines AS pi 
                ON rh.pipeline_id = pi.pipeline_id 
                INNER JOIN Projects AS pr
                ON pi.project_id = pr.project_id 
                WHERE rh.run_id = @RunId";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            return await connection.QueryAsync(sql, new { RunId = runId });
        }

        public async Task<IEnumerable<dynamic>> GetRunHistoryByPipeline(
    int pipelineId, int page, int pageSize)
        {
            const string sql = @"
                SELECT rh.run_id AS RunId,
                rh.result AS Result,
                rh.pipeline_id AS PipelineId,
                pi.name AS PipelineName,
                pr.name AS ProjectName,
                rh.date AS Date,
                rh.run_time AS TotalRunTime 
                FROM RunHistory AS rh 
                INNER JOIN Pipelines AS pi 
                ON rh.pipeline_id = pi.pipeline_id 
                INNER JOIN Projects AS pr
                ON pi.project_id = pr.project_id 
                WHERE rh.pipeline_id = @PipelineId
                ORDER BY rh.date DESC, rh.run_id DESC
                LIMIT @PageSize OFFSET @Offset";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            int offset = (page - 1) * pageSize;

            return await connection.QueryAsync(sql, new { PipelineId = pipelineId, PageSize = pageSize, Offset = offset });
        }
        public async Task<IEnumerable<dynamic>> GetRunHistoryByResult(
    string result, int page, int pageSize)
        {
            const string sql = @"
                SELECT rh.run_id AS RunId,
                rh.result AS Result,
                rh.pipeline_id AS PipelineId,
                pi.name AS PipelineName,
                pr.name AS ProjectName,
                rh.date AS Date,
                rh.run_time AS TotalRunTime 
                FROM RunHistory AS rh 
                INNER JOIN Pipelines AS pi 
                ON rh.pipeline_id = pi.pipeline_id 
                INNER JOIN Projects AS pr
                ON pi.project_id = pr.project_id 
                WHERE rh.result = @Result
                ORDER BY rh.date DESC, rh.run_id DESC
                LIMIT @PageSize OFFSET @Offset";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            int offset = (page - 1) * pageSize;

            return await connection.QueryAsync(sql, new { Result = result, PageSize = pageSize, Offset = offset });
        }
        public async Task<IEnumerable<dynamic>> GetRunHistoryByDate(
    DateTime date, int page, int pageSize)
        {
            const string sql = @"
                SELECT rh.run_id AS RunId,
                rh.result AS Result,
                rh.pipeline_id AS PipelineId,
                pi.name AS PipelineName,
                pr.name AS ProjectName,
                rh.date AS Date,
                rh.run_time AS TotalRunTime 
                FROM RunHistory AS rh 
                INNER JOIN Pipelines AS pi 
                ON rh.pipeline_id = pi.pipeline_id 
                INNER JOIN Projects AS pr
                ON pi.project_id = pr.project_id 
                WHERE rh.date BETWEEN @Date AND
                CONCAT(@Date, ' 23:59:59')
                ORDER BY rh.date DESC, rh.run_id DESC
                LIMIT @PageSize OFFSET @Offset";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            int offset = (page - 1) * pageSize;

            return await connection.QueryAsync(sql, new { Date = date.ToString("yyyy-MM-dd"), PageSize = pageSize, Offset = offset });
        }
    }
}
