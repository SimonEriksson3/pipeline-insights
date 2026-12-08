
namespace pipeline_insights.Models
{
    public class User
    {
        public User(int userId, string username, string email)
        {
            UserId = userId;
                Username = username;
            Email = email;
        }

        public User()
        {

        }
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
    }
}
