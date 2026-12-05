
namespace pipeline_insights.Models
{
    public class Pipeline
    { 
        public Pipeline(int pipelineId, int projectId, string name)
        {
            PipelineId = pipelineId;
            ProjectId = projectId;
            Name = name;
        }

        public Pipeline()
        {

        }
        public int PipelineId { get; set; }
        public int ProjectId { get; set; }
        public string Name { get; set; }
    }
}
