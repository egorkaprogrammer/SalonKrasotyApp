using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Linq;
using SalonKrasotyApp.ModelLitera;

namespace SalonKrasotyApp
{
    public partial class UserEditWindow : Window
    {
        public User User { get; set; }   // null = добавление

        public UserEditWindow() { InitializeComponent(); Loaded += OnLoaded; }

        void OnLoaded(object sender, RoutedEventArgs e)
        {
            RoleBox.ItemsSource = Program.Litera.Roles.OrderBy(r => r.RoleName).ToList();
            if (User != null)
            {
                LoginBox.Text = User.Login; PassBox.Text = User.Password; FioBox.Text = User.FullName;
                RoleBox.SelectedItem = User.Role; BlockCheck.IsChecked = User.IsBlocked;
            }
        }

        void Save_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim(), pass = PassBox.Text, fio = FioBox.Text.Trim();
            var role = RoleBox.SelectedItem as Role;
            if (login == "" || pass == "" || fio == "" || role == null)
            { MessageBox.Show("Заполните все обязательные поля", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            int id = User?.UserID ?? 0;
            if (Program.Litera.Users.Any(u => u.Login == login && u.UserID != id))
            { MessageBox.Show("Пользователь с таким логином уже существует", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            try
            {
                bool isNew = User == null;
                if (isNew) User = new User();
                User.Login = login; User.Password = pass; User.FullName = fio;
                User.RoleID = role.RoleID; User.IsBlocked = BlockCheck.IsChecked == true;
                if (isNew) Program.Litera.Users.Add(User);
                Program.Litera.SaveChanges();
                MessageBox.Show("Данные пользователя сохранены", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex) { MessageBox.Show("Ошибка БД: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        void Cancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; }
    }
}