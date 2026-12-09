using System;
using System.Windows;
using System.Windows.Controls;
using Todo.Core;
using Todo.Core.Models;

namespace Todo.Desktop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            UserText.Text = "Пользователь: " + Session.CurrentUser.Login;
            LoadTodos();
        }

        private void LoadTodos()
        {
            TodoList.ItemsSource = null;
            TodoList.ItemsSource = Session.Todos.GetAll(Session.CurrentUser.Id);
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Session.Todos.Add(Session.CurrentUser.Id, TitleBox.Text, DescBox.Text);
                TitleBox.Text = "";
                DescBox.Text = "";
                LoadTodos();
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void TodoList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TodoItem item = TodoList.SelectedItem as TodoItem;
            if (item == null)
                return;

            TitleBox.Text = item.Title;
            DescBox.Text = item.Description;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            TodoItem item = TodoList.SelectedItem as TodoItem;
            if (item == null)
            {
                MessageBox.Show("Выберите задачу в списке");
                return;
            }

            try
            {
                Session.Todos.Update(Session.CurrentUser.Id, item.Id, TitleBox.Text, DescBox.Text, item.IsDone);
                LoadTodos();
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Done_Click(object sender, RoutedEventArgs e)
        {
            CheckBox box = (CheckBox)sender;
            TodoItem item = (TodoItem)box.DataContext;

            try
            {
                Session.Todos.Update(Session.CurrentUser.Id, item.Id, item.Title, item.Description, box.IsChecked == true);
                LoadTodos();
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            TodoItem item = TodoList.SelectedItem as TodoItem;
            if (item == null)
            {
                MessageBox.Show("Выберите задачу в списке");
                return;
            }

            try
            {
                Session.Todos.Delete(Session.CurrentUser.Id, item.Id);
                TitleBox.Text = "";
                DescBox.Text = "";
                LoadTodos();
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Session.CurrentUser = null;
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}