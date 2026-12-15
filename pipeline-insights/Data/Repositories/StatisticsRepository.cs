using Dapper;

namespace pipeline_insights.Data.Repositories
{
    public class StatisticsRepository
    {

        public async Task<IEnumerable<dynamic>> QueryAsync(string sql)
        {
            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            return await connection.QueryAsync(sql);
        }
        public async Task<IEnumerable<dynamic>> GetProjectStats()
        {
            const string sql = @"
                SELECT p.project_id AS ProjectId,
                p.name AS Name,
                p.status AS Status,
                COUNT(pi.pipeline_id) AS TotalPipelinesCount
                FROM Projects AS p
                LEFT JOIN Pipelines AS pi ON pi.project_id = p.project_id 
                GROUP BY p.project_id;";

            return await QueryAsync(sql);
        }

        public async Task<IEnumerable<dynamic>> GetPipelineStats()
        {
            const string sql = @"
                SELECT pi.pipeline_id AS PipelineId, 
                pi.name AS PipelineName, 
                p.name AS ProjectName,
                COUNT(DISTINCT ps.step_id) AS TotalStepsCount,
                COUNT(DISTINCT rh.run_id) AS TotalRuns
                FROM Pipelines AS pi
                JOIN Projects AS p ON pi.project_id = p.project_id 
                LEFT JOIN PipelineSteps AS ps ON ps.pipeline_id = pi.pipeline_id 
                LEFT JOIN RunHistory AS rh ON pi.pipeline_id = rh.pipeline_id 
                GROUP BY pi.pipeline_id 
                ORDER BY pi.pipeline_id DESC";
            //SELECT COUNT(pi.pipeline_id) FROM Pipelines AS pi
            return await QueryAsync(sql);
        }

        public async Task<int> GetTotalCount(string type)
        {
            string tableName = type.ToLowerInvariant() switch
            {
                "pipelines" => "Pipelines",
                "projects" => "Projects",
                "users" => "Users",
                "steps" => "PipelineSteps",
                _ => throw new ArgumentException("Invalid table type.")
            };

            string sql = $"SELECT COUNT(*) FROM {tableName}";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            return await connection.ExecuteScalarAsync<int>(sql);
        }

        public async Task<IEnumerable<dynamic>> GetRunStats()
        {
            const string sql = @"
                SELECT COUNT(rh.run_id) AS TotalRuns, 
                COUNT(CASE WHEN rh.result = ""SUCCESS"" THEN 1 END) AS SuccessfulRuns,
                COUNT(CASE WHEN rh.result = ""FAILED"" THEN 1 END) AS FailedRuns,
                CONCAT(ROUND(AVG(rh.run_time), 1), 's') AS AverageRunTime,
                CONCAT(MIN(rh.run_time), 's') AS FastestRun,
                CONCAT(MAX(rh.run_time), 's') AS SlowestRun
                FROM RunHistory AS rh
            ";

            return await QueryAsync(sql);
        }

        public async Task<IEnumerable<dynamic>> GetStepExecutionStats()
        {
            const string sql = @"
                SELECT 
                ps.step_id AS StepId,
                ps.step_name AS StepName,
                p.name AS PipelineName,
                COUNT(rfs.result_id) AS Total,
                COUNT(CASE WHEN rfs.status = 'SUCCESS' THEN 1 END) AS Successful,
                COUNT(CASE WHEN rfs.status = 'FAILED' THEN 1 END) AS Failed,
                COUNT(CASE WHEN rfs.status = 'SKIPPED' THEN 1 END) AS Skipped
                FROM PipelineSteps AS ps
                JOIN Pipelines AS p
                ON p.pipeline_id = ps.pipeline_id
                LEFT JOIN ResultForSteps AS rfs
                ON rfs.step_id = ps.step_id
                GROUP BY ps.step_id;";

            return await QueryAsync(sql);
        }

        public async Task<IEnumerable<dynamic>> GetStepRuntimeStats()
        {
            const string sql = @"
                SELECT 
                ps.step_id AS StepId,
                ps.step_name AS StepName,
                p.name AS PipelineName,
                CONCAT(ROUND(AVG(rfs.run_time), 1), 's') AS Average,
                CONCAT(ROUND(MIN(rfs.run_time), 1), 's') AS Fastest,
                CONCAT(ROUND(MAX(rfs.run_time), 1), 's') AS Slowest
                FROM PipelineSteps AS ps
                JOIN Pipelines AS p
                ON p.pipeline_id = ps.pipeline_id
                LEFT JOIN ResultForSteps AS rfs
                ON rfs.step_id = ps.step_id
                GROUP BY ps.step_id;";

            return await QueryAsync(sql);
        }

        public async Task<IEnumerable<dynamic>> GetStepStats()
        {
            const string sql = @"
                SELECT ps.step_id AS StepId,
                ps.step_name AS StepName,
                p.name AS PipelineName, 
                COUNT(rfs.result_id) AS Total,
                COUNT(CASE WHEN rfs.status = 'SUCCESS' THEN 1 END) AS Successful,
                COUNT(CASE WHEN rfs.status = 'FAILED' THEN 1 END) AS Failed,
                COUNT(CASE WHEN rfs.status = 'SKIPPED' THEN 1 END) AS Skipped,
                ROUND(AVG(rfs.run_time), 1) AS Average,
                ROUND(MIN(rfs.run_time), 1) AS Fastest,
                ROUND(MAX(rfs.run_time), 1) AS Slowest
                FROM PipelineSteps AS ps 
                JOIN Pipelines AS p ON p.pipeline_id = ps.pipeline_id 
                LEFT JOIN ResultForSteps AS rfs ON rfs.step_id = ps.step_id
                GROUP BY ps.step_id 
            ";

            return await QueryAsync(sql);
        }
    }
}