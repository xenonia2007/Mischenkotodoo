using System.Collections.Generic;

namespace Todo.Web
{
    public static class TokenStore
    {
        // токен -> id пользователя
        public static Dictionary<string, int> Tokens = new Dictionary<string, int>();
    }
}
