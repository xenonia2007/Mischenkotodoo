using MySql.Data.MySqlClient;

namespace Todo.Data
{
    public static class Database
    {
        // 
        private static string connectionString =
            "Server=localhost;Port=3306;Database=todo_db;Uid=root;Pwd=123456;";

        public static MySqlConnection CreateConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}