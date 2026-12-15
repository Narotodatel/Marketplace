using Marketplace.Helpers;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Marketplace.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        private int _failedAttempts = 0;
        private string _currentCaptcha = string.Empty;
        private DispatcherTimer _lockTimer;
        private int _secondsRemaining = 0;

        public AuthPage()
        {
            InitializeComponent();
        }

        private void GenerateNewCaptcha()
        {
            _currentCaptcha = CaptchaHelper.GenerateCaptcha(CaptchaCanvas, 5);
            TxtCaptcha.Clear();
        }

        private void BtnRefreshCaptcha_Click(object sender, RoutedEventArgs e)
        {
            GenerateNewCaptcha();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string password = PwdPassword.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageHelper.ShowWarning("Заполните поля «Логин» и «Пароль».");
                return;
            }

            if (CaptchaPanel.Visibility == Visibility.Visible)
            {
                if (!CaptchaHelper.VerifyCaptcha(_currentCaptcha, TxtCaptcha.Text))
                {
                    MessageHelper.ShowError("Неверно введены символы с картинки (капча).");
                    RegisterFailedAttempt();
                    return;
                }
            }

            var user = AuthHelper.Authenticate(login, password);
            if (user == null)
            {
                MessageHelper.ShowError("Неверный логин или пароль.");
                RegisterFailedAttempt();
                return;
            }

            Core.CurrentUser = user;
            Core.IsGuest = false;
            _failedAttempts = 0;

            if (user.Roles.RoleName == "Администратор")
            {
                NavigationService?.Navigate(new AdminPage());
            }
            else if (user.Roles.RoleName == "Продавец")
            {
                NavigationService?.Navigate(new SellerPage());
            }
            else
            {
                NavigationService?.Navigate(new CatalogPage());
            }
        }

        private void RegisterFailedAttempt()
        {
            _failedAttempts++;

            if (CaptchaPanel.Visibility != Visibility.Visible)
            {
                CaptchaPanel.Visibility = Visibility.Visible;
            }
            GenerateNewCaptcha();

            if (_failedAttempts % 3 == 0)
            {
                StartLockout(10);
            }
        }

        private void StartLockout(int seconds)
        {
            _secondsRemaining = seconds;
            BtnLogin.IsEnabled = false;
            TxtLockTimer.Visibility = Visibility.Visible;
            TxtLockTimer.Text = $"Вход заблокирован на {_secondsRemaining} сек.";

            _lockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _lockTimer.Tick += (s, args) =>
            {
                _secondsRemaining--;
                if (_secondsRemaining > 0)
                {
                    TxtLockTimer.Text = $"Вход заблокирован на {_secondsRemaining} сек.";
                }
                else
                {
                    _lockTimer.Stop();
                    BtnLogin.IsEnabled = true;
                    TxtLockTimer.Visibility = Visibility.Collapsed;
                }
            };
            _lockTimer.Start();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RegPage());
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            Core.IsGuest = true;
            NavigationService?.Navigate(new CatalogPage());
        }
    }
}
