using Marketplace.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace Marketplace
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static MainWindow Instance { get; private set; }

        public MainWindow()
        {
            InitializeComponent();
            Instance = this;
            MainFrame.Navigate(new Pages.AuthPage());
        }

        public void UpdateUserHeader()
        {
            if (Core.CurrentUser != null)
            {
                UserInfoText.Text = $"{Core.CurrentUser.FullName} ({Core.CurrentUser.Roles.RoleName})";
                BtnLogout.Visibility = Visibility.Visible;
            }
            else if (Core.IsGuest)
            {
                UserInfoText.Text = "Режим: Гость";
                BtnLogout.Visibility = Visibility.Visible;
            }
            else
            {
                UserInfoText.Text = string.Empty;
                BtnLogout.Visibility = Visibility.Collapsed;
            }
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (e.Content is Page page && !string.IsNullOrWhiteSpace(page.Title))
            {
                Title = $"Маркетплейс — {page.Title}";
                PageHeaderText.Text = $"| {page.Title}";
            }
            UpdateUserHeader();
        }

        private void BtnTheme_Click(object sender, RoutedEventArgs e)
        {
            ThemeHelper.ToggleTheme();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageHelper.Confirm("Вы действительно хотите выйти из учетной записи?"))
            {
                Core.CurrentUser = null;
                Core.IsGuest = false;
                MainFrame.Navigate(new Pages.AuthPage());
            }
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (!MessageHelper.Confirm("Вы действительно хотите выйти из приложения?"))
            {
                e.Cancel = true;
            }
        }
    }
}
