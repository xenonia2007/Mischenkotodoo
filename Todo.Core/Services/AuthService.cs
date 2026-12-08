using System;
using System.Security.Cryptography;
using System.Text;
using Todo.Core.Interfaces;
using Todo.Core.Models;

namespace Todo.Core.Services
{
    public class AuthService
    {
        private IUserRepository users;

        public AuthService(IUserRepository users)
        {
            this.users = users;
        }

        public void Register(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login))
                throw new AppException("Логин не может быть пустым");
            if (string.IsNullOrEmpty(password) || password.Length < 3)
                throw new AppException("Пароль должен быть минимум 3 символа");

            login = login.Trim();
            if (users.GetByLogin(login) != null)
                throw new AppException("Такой логин уже занят");

            User user = new User();
            user.Login = login;
            user.Password = Hash(password);
            users.Add(user);
        }

        public User Login(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
                throw new AppException("Введите логин и пароль");

            User user = users.GetByLogin(login.Trim());
            if (user == null || user.Password != Hash(password))
                throw new AppException("Неверный логин или пароль");

            return user;
        }

        public static string Hash(string password)
        {
            SHA256 sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}