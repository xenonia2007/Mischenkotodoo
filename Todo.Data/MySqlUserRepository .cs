using MySql.Data.MySqlClient;
using Todo.Core.Interfaces;
using Todo.Core.Models;

namespace Todo.Data
{
    public class MySqlUserRepository : IUserRepository
    {
        public int Add(User user)
        {
            using (MySqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                string sql = "INSERT INTO users (login, password) VALUES (@login, @password)";
                MySqlCommand command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@login", user.Login);
                command.Parameters.AddWithValue("@password", user.Password);
                command.ExecuteNonQuery();

                return (int)command.LastInsertedId;
            }
        }

        public User GetByLogin(string login)
        {
            using (MySqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                string sql = "SELECT id, login, password, created_at FROM users WHERE login = @login";
                MySqlCommand command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@login", login);

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        User user = new User();
                        user.Id = reader.GetInt32("id");
                        user.Login = reader.GetString("login");
                        user.Password = reader.GetString("password");
                        user.CreatedAt = reader.GetDateTime("created_at");
                        return user;
                    }
                }
            }

            return null;
        }
    }
}