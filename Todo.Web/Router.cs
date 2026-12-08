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
                Http.Send(context, 200, "Hello", "text/plain");
                return;
            }

            // ROUTES (сюда добавляем новые маршруты)

            Http.SendError(context, 404, "Not found");
        }
    }
}