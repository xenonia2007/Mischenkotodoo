using Todo.Core.Services;
using Todo.Data;

namespace Todo.Web
{
    public static class App
    {
        public static AuthService Auth = new AuthService(new MySqlUserRepository());
        public static TodoService Todos = new TodoService(new MySqlTodoRepository());
    }
}