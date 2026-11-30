
namespace pipeline_insights.Models
{
    public class User
    {
        public User(int userId, string username, string email)
        {
            UserId = userId;
            Name = username;
            Email = email;
        }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
