using DotNetEnv;
using MySqlConnector;

namespace pipeline_insights.Data
{
    public static class DatabaseConnection
    {
        static DatabaseConnection()
        {
            Env.Load();
        }

        public static MySqlConnection Connect()
        {
            var builder = new MySqlConnectionStringBuilder
            {
                Server = Environment.GetEnvironmentVariable("DB_HOST"),
                Port = uint.Parse(Environment.GetEnvironmentVariable("DB_PORT")!),
                UserID = Environment.GetEnvironmentVariable("DB_USER"),
                Password = Environment.GetEnvironmentVariable("DB_PASSWORD"),
                Database = Environment.GetEnvironmentVariable("DB_NAME")
            };

            return new MySqlConnection(builder.ConnectionString);
        }
    }
}
