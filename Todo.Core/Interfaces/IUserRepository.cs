using Todo.Core.Models;

namespace Todo.Core.Interfaces
{
    public interface IUserRepository
    {
        // Добавляет пользователя и возвращает его id
        int Add(User user);

        // Возвращает пользователя или null, если такого логина нет
        User GetByLogin(string login);
    }
}
