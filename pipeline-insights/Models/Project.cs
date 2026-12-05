
namespace pipeline_insights.Models
{
    public class Project
    {
        public Project(int projectId, string name, string status)
        {
            ProjectId = projectId;
            Name = name;
            Status = status;
        }
        
        public Project()
        {

        }

        public int ProjectId { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
        public List<Pipeline> Pipelines { get; set; } = [];
    }
}
