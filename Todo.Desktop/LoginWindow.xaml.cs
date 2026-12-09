using System;
using System.Windows;
using Todo.Core;

namespace Todo.Desktop
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Session.CurrentUser = Session.Auth.Login(LoginBox.Text, PasswordBox.Password);
                MainWindow main = new MainWindow();
                main.Show();
                this.Close();
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка подключения к базе данных");
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Session.Auth.Register(LoginBox.Text, PasswordBox.Password);
                MessageBox.Show("Регистрация успешна, теперь войдите");
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка подключения к базе данных");
            }
        }
    }
}