using System;
using System.IO;
using System.Net;
using Todo.Core.Models;

namespace Todo.Web
{
    public static class Router
    {
        public static void Handle(HttpListenerContext context)
        {
            string method = context.Request.HttpMethod;
            string path = context.Request.Url.AbsolutePath;

            if (method == "GET" && path == "/")
            {
                string html = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "index.html"), System.Text.Encoding.UTF8);
                Http.Send(context, 200, html, "text/html");
                return;
            }

            if (method == "POST" && path == "/register")
            {
                AuthRequest req = Http.ReadJson<AuthRequest>(context);
                App.Auth.Register(req.Login, req.Password);
                Http.SendJson(context, 201, new { ok = true });
                return;
            }

            if (method == "POST" && path == "/login")
            {
                AuthRequest req = Http.ReadJson<AuthRequest>(context);
                User user = App.Auth.Login(req.Login, req.Password);
                string token = Guid.NewGuid().ToString();
                TokenStore.Tokens[token] = user.Id;
                Http.SendJson(context, 200, new { token = token });
                return;
            }

            if (path == "/todos" || path.StartsWith("/todos/"))
            {
                int userId = GetUserId(context);
                if (userId == 0)
                {
                    Http.SendError(context, 401, "Нужна авторизация");
                    return;
                }

                if (method == "GET" && path == "/todos")
                {
                    Http.SendJson(context, 200, App.Todos.GetAll(userId));
                    return;
                }

                if (method == "POST" && path == "/todos")
                {
                    TodoRequest req = Http.ReadJson<TodoRequest>(context);
                    int newId = App.Todos.Add(userId, req.Title, req.Description);
                    Http.SendJson(context, 201, new { id = newId });
                    return;
                }

                if (path.StartsWith("/todos/"))
                {
                    int id;
                    if (!int.TryParse(path.Substring(7), out id))
                    {
                        Http.SendError(context, 400, "Неверный id");
                        return;
                    }

                    if (method == "PUT")
                    {
                        TodoRequest req = Http.ReadJson<TodoRequest>(context);
                        App.Todos.Update(userId, id, req.Title, req.Description, req.IsDone);
                        Http.SendJson(context, 200, new { ok = true });
                        return;
                    }

                    if (method == "DELETE")
                    {
                        App.Todos.Delete(userId, id);
                        Http.SendJson(context, 200, new { ok = true });
                        return;
                    }
                }
            }

            Http.SendError(context, 404, "Not found");
        }

        // Возвращает id пользователя по токену из заголовка или 0
        private static int GetUserId(HttpListenerContext context)
        {
            string header = context.Request.Headers["Authorization"];
            if (header == null || !header.StartsWith("Bearer "))
                return 0;

            string token = header.Substring(7);
            if (TokenStore.Tokens.ContainsKey(token))
                return TokenStore.Tokens[token];
            return 0;
        }
    }
}