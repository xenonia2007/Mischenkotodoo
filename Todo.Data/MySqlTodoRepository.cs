using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Todo.Core.Interfaces;
using Todo.Core.Models;

namespace Todo.Data
{
    public class MySqlTodoRepository : ITodoRepository
    {
        public int Add(TodoItem item)
        {
            using (MySqlConnection connection = Database.CreateConnection())
            {
                connection.Open();
                string sql = "INSERT INTO todos (user_id, title, description, is_done) VALUES (@userId, @title, @description, @isDone)";
                MySqlCommand command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@userId", item.UserId);
                command.Parameters.AddWithValue("@title", item.Title);
                command.Parameters.AddWithValue("@description", (object)item.Description ?? DBNull.Value);
                command.Parameters.AddWithValue("@isDone", item.IsDone);
                command.ExecuteNonQuery();
                return (int)command.LastInsertedId;
            }
        }

        public List<TodoItem> GetByUserId(int userId)
        {
            List<TodoItem> list = new List<TodoItem>();
            using (MySqlConnection connection = Database.CreateConnection())
            {
                connection.Open();
                string sql = "SELECT id, user_id, title, description, is_done, created_at FROM todos WHERE user_id = @userId ORDER BY id";
                MySqlCommand command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@userId", userId);
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(ReadItem(reader));
                    }
                }
            }
            return list;
        }

        public TodoItem GetById(int id)
        {
            using (MySqlConnection connection = Database.CreateConnection())
            {
                connection.Open();
                string sql = "SELECT id, user_id, title, description, is_done, created_at FROM todos WHERE id = @id";
                MySqlCommand command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", id);
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return ReadItem(reader);
                    }
                }
            }
            return null;
        }

        public void Update(TodoItem item)
        {
            using (MySqlConnection connection = Database.CreateConnection())
            {
                connection.Open();
                string sql = "UPDATE todos SET title = @title, description = @description, is_done = @isDone WHERE id = @id";
                MySqlCommand command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@title", item.Title);
                command.Parameters.AddWithValue("@description", (object)item.Description ?? DBNull.Value);
                command.Parameters.AddWithValue("@isDone", item.IsDone);
                command.Parameters.AddWithValue("@id", item.Id);
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (MySqlConnection connection = Database.CreateConnection())
            {
                connection.Open();
                string sql = "DELETE FROM todos WHERE id = @id";
                MySqlCommand command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }

        private TodoItem ReadItem(MySqlDataReader reader)
        {
            TodoItem item = new TodoItem();
            item.Id = reader.GetInt32("id");
            item.UserId = reader.GetInt32("user_id");
            item.Title = reader.GetString("title");
            if (!reader.IsDBNull(reader.GetOrdinal("description")))
            {
                item.Description = reader.GetString("description");
            }
            item.IsDone = reader.GetBoolean("is_done");
            item.CreatedAt = reader.GetDateTime("created_at");
            return item;
        }
    }
}