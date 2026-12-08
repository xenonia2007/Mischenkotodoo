using System.Collections.Generic;
using Todo.Core.Interfaces;
using Todo.Core.Models;

namespace Todo.Core.Services
{
    public class TodoService
    {
        private ITodoRepository todos;

        public TodoService(ITodoRepository todos)
        {
            this.todos = todos;
        }

        public List<TodoItem> GetAll(int userId)
        {
            return todos.GetByUserId(userId);
        }

        public int Add(int userId, string title, string description)
        {
            CheckTitle(title);
            TodoItem item = new TodoItem();
            item.UserId = userId;
            item.Title = title.Trim();
            item.Description = description;
            return todos.Add(item);
        }

        public void Update(int userId, int id, string title, string description, bool isDone)
        {
            CheckTitle(title);
            TodoItem item = GetOwn(userId, id);
            item.Title = title.Trim();
            item.Description = description;
            item.IsDone = isDone;
            todos.Update(item);
        }

        public void Delete(int userId, int id)
        {
            GetOwn(userId, id);
            todos.Delete(id);
        }

        // Задача должна существовать и принадлежать этому пользователю
        private TodoItem GetOwn(int userId, int id)
        {
            TodoItem item = todos.GetById(id);
            if (item == null || item.UserId != userId)
                throw new AppException("Задача не найдена");
            return item;
        }

        private void CheckTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new AppException("Заголовок не может быть пустым");
            if (title.Length > 200)
                throw new AppException("Заголовок слишком длинный (максимум 200)");
        }
    }
}