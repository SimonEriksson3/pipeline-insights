
namespace pipeline_insights.Models
{
    public class Pipeline
    { 
        public Pipeline(int pipelineId, int projectId, string name)
        {
            PipelineId = pipelineId;
            Name = name;
            ProjectId = projectId;
        }

        public Pipeline()
        {

        }
        public int PipelineId { get; set; }
        public string Name { get; set; }
        public int ProjectId { get; set; }
        public string? ProjectName { get; set; }
    }
}
