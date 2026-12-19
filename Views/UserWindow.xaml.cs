using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using SalonKrasotyApp.ModelLitera;
using SalonKrasotyApp.Views;

namespace SalonKrasotyApp
{
    public partial class UserWindow : Window
    {
        public UserWindow(User u)
        {
            InitializeComponent();
            Greeting.Text = $"Здравствуйте, {u.FullName}!\nРоль: {u.Role.RoleName}";
        }
        void Catalog_Click(object sender, RoutedEventArgs e) { var m = new StartMenu { ReturnTo = this }; m.Show(); Hide(); }
        void Exit_Click(object sender, RoutedEventArgs e) { new LoginWindow().Show(); Close(); }
    }
}