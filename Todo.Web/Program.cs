using System;
using System.Net;
using Todo.Core;
using Todo.Web;

HttpListener listener = new HttpListener();
listener.Prefixes.Add("http://localhost:8080/");
listener.Start();
Console.WriteLine("Сервер запущен: http://localhost:8080/");

while (true)
{
    HttpListenerContext context = listener.GetContext();
    try
    {
        Router.Handle(context);
    }
    catch (AppException ex)
    {
        Http.SendError(context, 400, ex.Message);
    }
    catch (Exception ex)
    {
        Http.SendError(context, 500, ex.Message);
    }
}