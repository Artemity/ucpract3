using Microsoft.EntityFrameworkCore;
using Pract3.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Pract3
{
    /// <summary>
    /// Логика взаимодействия для AutorizationWindow.xaml
    /// </summary>
    public partial class AutorizationWindow : Window
    {
        DispatcherTimer timer;
        int countLogin = 0;

        public AutorizationWindow()
        {
            InitializeComponent();
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(10);
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            panelAutoriation.IsEnabled = true;
            timer.Stop();
        }

        private void Window_Activated(object sender, EventArgs e)
        {
            tbLogin.Focus();
            Data.Login = false;
        }

        private void GetCaptcha()
        {
            string masChar = "QWERTYUIOPASDFGHJKLZXCVBNMqwertyuiopasdfghjklzxcvbnm1234567890";
            string captcha = "";

            Random rnd = new Random();
            for (int i = 0; i < 4; i++)
            {
                captcha = captcha + masChar[rnd.Next(0, masChar.Length)];
            }
            lbCaptcha.Content = captcha;
            lbCaptcha.LayoutTransform = new RotateTransform(rnd.Next(-5, 5));
            line.X1 = 10;
            line.Y1 = rnd.Next(10, 20);
            line.X2 = 90;
            line.Y2 = rnd.Next(10, 20);
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            using (TradeZad3Context _db = new TradeZad3Context())
            {
                var user = _db.Users.Where(user => user.UserLogin == tbLogin.Text && user.UserPassword == tbPassword.Text);
                if (user.Count() == 1)
                {
                    Data.Login = true;
                    Data.UserSurname = user.First().UserSurname;
                    Data.UserName = user.First().UserName;
                    Data.UserPatronymic = user.First().UserPatronymic;

                    _db.Roles.Load();
                    Data.Right = user.First().UserRoleNavigation.RoleName;
                    Close();
                }
                else
                {
                    countLogin++;
                    panelAutoriation.IsEnabled = false;
                    timer.Start();

                    if (countLogin >= 1)
                    {
                        GetCaptcha();

                        lbCaptcha.Visibility = Visibility.Visible;
                        tbCaptcha.Visibility = Visibility.Visible;

                        tbCaptcha.Focus();
                    }

                    MessageBox.Show("Введенных логина и пароля в базе не найдено, попробуйте сначала");
                }
            }
        }

        private void btnEnterGuist_Click(object sender, RoutedEventArgs e)
        {
            Data.Login = true;
            Data.UserSurname = "Гость";
            Data.UserName = "";
            Data.UserPatronymic = "";
            Data.Right = "Клиент";
            Close();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Data.Login = false;
            Close();
        }
    }
}
