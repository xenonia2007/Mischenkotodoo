using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using Todo.Core;

namespace Todo.Web
{
    public static class Http
    {
        private static JsonSerializerOptions options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public static void Send(HttpListenerContext context, int status, string text, string contentType)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            context.Response.StatusCode = status;
            context.Response.ContentType = contentType + "; charset=utf-8";
            context.Response.ContentLength64 = bytes.Length;
            context.Response.OutputStream.Write(bytes, 0, bytes.Length);
            context.Response.OutputStream.Close();
        }

        public static void SendJson(HttpListenerContext context, int status, object data)
        {
            string json = JsonSerializer.Serialize(data, options);
            Send(context, status, json, "application/json");
        }

        public static void SendError(HttpListenerContext context, int status, string message)
        {
            SendJson(context, status, new { error = message });
        }

        public static T ReadJson<T>(HttpListenerContext context) where T : class
        {
            StreamReader reader = new StreamReader(context.Request.InputStream, Encoding.UTF8);
            string body = reader.ReadToEnd();
            if (string.IsNullOrWhiteSpace(body))
                throw new AppException("Пустое тело запроса");

            T result = null;
            try
            {
                result = JsonSerializer.Deserialize<T>(body, options);
            }
            catch (JsonException)
            {
                throw new AppException("Неверный формат JSON");
            }

            if (result == null)
                throw new AppException("Неверный формат JSON");
            return result;
        }
    }
}