using Todo.Core.Models;
using Todo.Core.Services;
using Todo.Data;

namespace Todo.Desktop
{
    public static class Session
    {
        public static AuthService Auth = new AuthService(new MySqlUserRepository());
        public static TodoService Todos = new TodoService(new MySqlTodoRepository());
        public static User CurrentUser;
    }
}