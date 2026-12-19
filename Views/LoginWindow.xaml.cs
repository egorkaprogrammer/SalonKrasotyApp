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
using Microsoft.EntityFrameworkCore;
using SalonKrasotyApp.ModelLitera;

namespace SalonKrasotyApp
{
    public partial class LoginWindow : Window
    {
        int[] order = new int[4];      // текущий порядок фрагментов
        int selected = -1;             // выбранный фрагмент
        Image[] imgs; Border[] borders;
        static Random rnd = new Random();

        public LoginWindow()
        {
            InitializeComponent();
            imgs = new[] { CapImg0, CapImg1, CapImg2, CapImg3 };
            borders = new[] { CapBorder0, CapBorder1, CapBorder2, CapBorder3 };
            Shuffle();
        }

        // --- капча ---
        bool IsCaptchaSolved() => order[0] == 1 && order[1] == 2 && order[2] == 3 && order[3] == 4;

        void Shuffle()
        {
            do
            {
                order = new[] { 1, 2, 3, 4 };
                for (int i = 3; i > 0; i--) { int j = rnd.Next(i + 1); (order[i], order[j]) = (order[j], order[i]); }
            } while (IsCaptchaSolved());   // никогда не даём правильный порядок
            selected = -1;
            Draw();
        }

        void Draw()
        {
            for (int i = 0; i < 4; i++)
            {
                imgs[i].Source = new BitmapImage(new Uri($"pack://application:,,,/Resources/captcha/{order[i]}.png"));
                borders[i].BorderBrush = i == selected ? Brushes.Red : Brushes.Transparent;
            }
        }

        void Cap_Click(object sender, MouseButtonEventArgs e)
        {
            int i = int.Parse(((Border)sender).Tag.ToString());
            if (selected == -1) selected = i;
            else { (order[selected], order[i]) = (order[i], order[selected]); selected = -1; }
            Draw();
        }

        // --- правила входа (строгий порядок) ---
        void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim(), pass = PassBox.Password;
            if (login == "" || pass == "")
            { Msg("Поля «Логин» и «Пароль» обязательны для заполнения", MessageBoxImage.Warning); return; }

            try
            {
                User u = Program.Litera.Users.Include(x => x.Role).FirstOrDefault(x => x.Login == login);

                if (u != null && u.IsBlocked)
                { Msg("Вы заблокированы. Обратитесь к администратору", MessageBoxImage.Error); return; }

                if (!IsCaptchaSolved())
                { Fail(u, "Изображение собрано неверно. Попробуйте ещё раз"); return; }

                if (u == null || u.Password != pass)
                { Fail(u, "Вы ввели неверный логин или пароль. Пожалуйста, проверьте ещё раз введённые данные"); return; }

                if (u.Role.RoleName == "Пользователь" && u.LastLogin.HasValue && u.LastLogin.Value < DateTime.Now.AddMonths(-1))
                {
                    u.IsBlocked = true; Program.Litera.SaveChanges();
                    Msg("Вы заблокированы. Обратитесь к администратору", MessageBoxImage.Error); return;
                }

                u.FailedAttempts = 0; u.LastLogin = DateTime.Now; Program.Litera.SaveChanges();
                Msg("Вы успешно авторизовались", MessageBoxImage.Information);
                Window w = u.Role.RoleName == "Администратор" ? new AdminWindow(u) : new UserWindow(u);
                w.Show(); Close();
            }
            catch (Exception ex)
            { Msg("Ошибка подключения к базе данных: " + ex.Message, MessageBoxImage.Error); }
        }

        // неудачная попытка: +1 счётчик, на 3-й — блокировка; капча перемешивается
        void Fail(User u, string text)
        {
            bool blocked = false;
            if (u != null)
            {
                u.FailedAttempts++;
                if (u.FailedAttempts >= 3) { u.IsBlocked = true; blocked = true; }
                Program.Litera.SaveChanges();
            }
            Shuffle();
            Msg(blocked ? "Вы заблокированы. Обратитесь к администратору" : text,
                blocked ? MessageBoxImage.Error : MessageBoxImage.Warning);
        }

        void Msg(string t, MessageBoxImage img) => MessageBox.Show(t, "Вход в систему", MessageBoxButton.OK, img);
    }
}