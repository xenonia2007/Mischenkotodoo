using System.Collections.Generic;
using Todo.Core.Models;

namespace Todo.Core.Interfaces
{
    public interface ITodoRepository
    {
        int Add(TodoItem item);

        // Все задачи одного пользователя
        List<TodoItem> GetByUserId(int userId);

        // Одна задача или null
        TodoItem GetById(int id);

        void Update(TodoItem item);

        void Delete(int id);
    }
}