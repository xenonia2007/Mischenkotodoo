namespace Todo.Web
{
    public class AuthRequest
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }

    public class TodoRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsDone { get; set; }
    }
}