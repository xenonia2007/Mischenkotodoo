using System;

namespace Todo.Core
{
    // Ошибка для пользователя (пустое поле, неверный пароль и т.д.)
    public class AppException : Exception
    {
        public AppException(string message) : base(message)
        {
        }
    }
}