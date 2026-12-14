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

namespace Marketplace.Pages
{
    /// <summary>
    /// Логика взаимодействия для ChangePassPage.xaml
    /// </summary>
    public partial class ChangePassPage : Page
    {
        public ChangePassPage()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null) return;

            string oldPass = PwdOld.Password;
            string newPass = PwdNew.Password;
            string confirm = PwdConfirm.Password;

            if (string.IsNullOrWhiteSpace(oldPass) ||
                string.IsNullOrWhiteSpace(newPass) ||
                string.IsNullOrWhiteSpace(confirm))
            {
                MessageHelper.ShowWarning("Заполните все поля.");
                return;
            }

            if (AuthHelper.ComputeSha256Hash(oldPass) != Core.CurrentUser.PasswordHash)
            {
                MessageHelper.ShowError("Текущий пароль введен неверно.");
                return;
            }

            if (newPass.Length < 6)
            {
                MessageHelper.ShowWarning("Новый пароль должен содержать минимум 6 символов.");
                return;
            }

            if (newPass == oldPass)
            {
                MessageHelper.ShowWarning("Новый пароль должен отличаться от старого.");
                return;
            }

            if (newPass != confirm)
            {
                MessageHelper.ShowWarning("Новые пароли не совпадают.");
                return;
            }

            Core.CurrentUser.PasswordHash = AuthHelper.ComputeSha256Hash(newPass);
            Core.Context.SaveChanges();

            MessageHelper.ShowInfo("Пароль успешно изменен!");
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}
