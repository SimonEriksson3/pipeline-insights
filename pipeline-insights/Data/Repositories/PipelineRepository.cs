
using Dapper;
using pipeline_insights.Models;

namespace pipeline_insights.Data.Repositories
{
    public class PipelineRepository
    {
        public async Task<IEnumerable<Pipeline>> GetPipelines()
        {
            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            const string sql = @"
                SELECT p.pipeline_id AS PipelineID, 
                p.name AS Name, 
                p.project_id AS ProjectID, 
                pr.name AS ProjectName
                FROM Pipelines AS p
                LEFT JOIN Projects AS pr ON p.project_id = pr.project_id";

            var pipelines = await connection.QueryAsync<Pipeline>(sql);

            return pipelines;
        }

        public async Task<IEnumerable<dynamic>> GetDetails(int page, int pageSize)
        {

            /*const string sql = @"SELECT p.pipeline_id AS PipelineID,
                                 p.project_id AS ProjectID,
                                 p.name AS PipelineName,
                                 pr.name AS ProjectName,
                                 s.step_id AS StepID,
                                 s.step_name AS StepName,
                                 s.step_order AS StepOrder
                                 FROM Pipelines p
                                 LEFT JOIN PipelineSteps s
                                 ON p.pipeline_id = s.pipeline_id
                                 LEFT JOIN Projects pr
                                 ON p.project_id = pr.project_id
                                 ORDER BY p.pipeline_id, s.step_order
                                 LIMIT @PageSize OFFSET @Offset";*/
            const string sql = @"
                SELECT * 
                FROM PipelineDetails
                ORDER BY PipelineID, StepOrder
                LIMIT @PageSize OFFSET @Offset";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            int offset = (page - 1) * pageSize;

            var results = await connection.QueryAsync(sql,
                new { PageSize = pageSize,
                    Offset = offset 
                });

            return results;
        }

        public async Task<int> GetPipelineDetailsCount()
        {
            const string sql = @"
                SELECT COUNT(*) 
                FROM Pipelines p
                LEFT JOIN PipelineSteps s
                ON p.pipeline_id = s.pipeline_id 
                LEFT JOIN Projects pr
                ON p.project_id = pr.project_id";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            return await connection.ExecuteScalarAsync<int>(sql);
        }

        public async Task<IEnumerable<Pipeline>> SearchPipelines(string keyword)
        {
            const string sql = @"
                SELECT p.pipeline_id, p.name, p.project_id, pr.name AS ProjectName 
                FROM Pipelines AS p
                LEFT JOIN Projects AS pr ON pr.project_id = p.project_id
                WHERE p.name LIKE CONCAT('%', @Keyword, '%')
                ORDER BY p.name;";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            return await connection.QueryAsync<Pipeline>(
                sql,
                new { Keyword = keyword }
            );
        }

        public async Task<int> UpdatePipeline(Pipeline pipeline)
        {
            const string sql = @"
                UPDATE Pipelines AS p
                SET p.name = @Name, p.project_id = @ProjectId
                WHERE p.pipeline_id = @PipelineId;";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            int affectedRows = await connection.ExecuteAsync(sql, pipeline);
            return affectedRows;
        }

        public async Task<int> AddPipeline(Pipeline pipeline)
        {
            const string sql = @"
                INSERT INTO Pipelines (project_id, name)
                VALUES(@ProjectId, @Name);";
            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            int affectedRows = await connection.ExecuteAsync(sql, pipeline);
            return affectedRows;
        }

        public async Task<int> DeletePipeline(Pipeline pipeline)
        {
            const string sql = @"
                DELETE FROM Pipelines AS p
                WHERE p.pipeline_id = @PipelineId;";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            int affectedRows = await connection.ExecuteAsync(sql, pipeline);
            return affectedRows;
        }

        public async Task<IEnumerable<PipelineStep>> GetStepsForPipeline(Pipeline pipeline)
        {
            const string sql = @"
                SELECT s.step_id AS StepID, 
                s.pipeline_id AS PipelineID, 
                s.step_name AS StepName, 
                s.step_order AS StepOrder
                FROM PipelineSteps AS s
                WHERE s.pipeline_id = @PipelineId
                ORDER BY s.step_order;";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            var steps = await connection.QueryAsync<PipelineStep>(sql, pipeline);

            return steps;
        }

        public async Task<int> DeleteStep(PipelineStep step)
        {
            const string sql = @"
                DELETE FROM PipelineSteps AS p 
                WHERE p.pipeline_id = @PipelineId
                AND p.step_id = @StepId";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            int affectedRows = await connection.ExecuteAsync(sql, step);

            return affectedRows;
        }

        public async Task<int> UpdateStep(PipelineStep step)
        {
            const string sql = @"
               Update PipelineSteps AS s
               SET s.step_name = @StepName, s.step_order = @StepOrder
               WHERE s.step_id = @StepId;";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            int affectedRows = await connection.ExecuteAsync(sql, step);

            return affectedRows;
        }

        public async Task<int> AddSteps(PipelineStep step)
        {
            const string sql = @"
                INSERT INTO PipelineSteps (pipeline_id, step_name, step_order)
                VALUES(@PipelineId, @StepName, @StepOrder);";

            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();
            
            int affectedRows = await connection.ExecuteAsync(sql, step);

            return affectedRows;
        }

        public async Task<bool> SwapStepOrder(PipelineStep firstStep, PipelineStep secondStep)
        {
            await using var connection = DatabaseConnection.Connect();
            await connection.OpenAsync();

            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                const string tempOrderSql = @"
                    SELECT 
                    COALESCE(MAX(step_order), 0) + 1
                    FROM PipelineSteps
                    WHERE pipeline_id = @PipelineId;";

                int tempOrder = await connection.ExecuteScalarAsync<int>(tempOrderSql, new { firstStep.PipelineId }, transaction);

                const string updateSql = @"
                    UPDATE PipelineSteps
                    SET step_order = @StepOrder
                    WHERE pipeline_id = @PipelineId
                    AND step_id = @StepId;";

                //Flytta första steget till temporär position
                int affectedRows = await connection.ExecuteAsync(updateSql, new
                {
                    StepOrder = tempOrder,
                    firstStep.PipelineId,
                    firstStep.StepId
                }, transaction);

                if (affectedRows != 1)
                {
                    throw new InvalidOperationException("Step update failed.");
                }

                //Flytta andra steget till första stegets original position
                affectedRows = await connection.ExecuteAsync(updateSql, new
                {
                    StepOrder = firstStep.StepOrder,
                    secondStep.PipelineId,
                    secondStep.StepId
                }, transaction);

                if (affectedRows != 1)
                {
                    throw new InvalidOperationException("Step update failed.");
                }

                //Flytta första stegets till andra stegets original position
                affectedRows = await connection.ExecuteAsync(updateSql, new
                {
                    StepOrder = secondStep.StepOrder,
                    firstStep.PipelineId,
                    firstStep.StepId
                }, transaction);

                if (affectedRows != 1)
                {
                    throw new InvalidOperationException("Step update failed.");
                }

                await transaction.CommitAsync();
                return true;
            } catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
