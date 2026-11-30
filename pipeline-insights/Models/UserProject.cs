
namespace pipeline_insights.Models
{
    public class UserProject
    {
        public UserProject(int userId, int projectId)
        {
            UserId = userId;
            ProjectId = projectId;
        }

        public int UserId { get; set; }
        public int ProjectId { get; set; }
    }
}
