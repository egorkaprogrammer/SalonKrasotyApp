using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using SalonKrasotyApp.ModelLitera;
using SalonKrasotyApp.Views;

namespace SalonKrasotyApp
{
    public partial class AdminWindow : Window
    {
        public AdminWindow(User admin) { InitializeComponent(); Refresh(); }

        void Refresh()
        {
            try { UsersGrid.ItemsSource = Program.Litera.Users.Include(u => u.Role).OrderBy(u => u.Login).ToList(); }
            catch (Exception ex) { MessageBox.Show("Ошибка БД: " + ex.Message); }
        }

        void Add_Click(object sender, RoutedEventArgs e)
        {
            var w = new UserEditWindow { Owner = this, User = null };
            if (w.ShowDialog() == true) Refresh();
        }

        void Edit_Click(object sender, RoutedEventArgs e)
        {
            var u = UsersGrid.SelectedItem as User;
            if (u == null) { MessageBox.Show("Выберите пользователя в списке", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            var w = new UserEditWindow { Owner = this, User = u };
            if (w.ShowDialog() == true) Refresh();
        }

        void Unblock_Click(object sender, RoutedEventArgs e)
        {
            var u = UsersGrid.SelectedItem as User;
            if (u == null) { MessageBox.Show("Выберите пользователя в списке", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            try
            {
                u.IsBlocked = false; u.FailedAttempts = 0; u.LastLogin = DateTime.Now;
                Program.Litera.SaveChanges();
                MessageBox.Show("Блокировка снята", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                Refresh();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка БД: " + ex.Message); }
        }

        void Catalog_Click(object sender, RoutedEventArgs e)
        {
            var m = new StartMenu { ReturnTo = this };
            m.Show(); Hide();
        }

        void Exit_Click(object sender, RoutedEventArgs e) { new LoginWindow().Show(); Close(); }
    }
}