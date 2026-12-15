using Marketplace.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для RegPage.xaml
    /// </summary>
    public partial class RegPage : Page
    {
        private bool _isFormattingPhone = false;

        public RegPage()
        {
            InitializeComponent();
        }

        private void TxtFullName_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[а-яА-ЯёЁa-zA-Z\-\s]+$");
        }

        private void TxtPhone_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^\d+$");
        }

        private void TxtPhone_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isFormattingPhone) return;
            _isFormattingPhone = true;

            string digits = Regex.Replace(TxtPhone.Text, @"\D", "");
            if (digits.StartsWith("8")) digits = "7" + digits.Substring(1);
            if (digits.Length > 0 && !digits.StartsWith("7")) digits = "7" + digits;
            if (digits.Length > 11) digits = digits.Substring(0, 11);

            string formatted = string.Empty;
            if (digits.Length > 0)
            {
                formatted = "+7";
                if (digits.Length > 1)
                    formatted += " (" + digits.Substring(1, Math.Min(3, digits.Length - 1));
                if (digits.Length >= 4)
                    formatted += ") " + digits.Substring(4, Math.Min(3, digits.Length - 4));
                if (digits.Length >= 7)
                    formatted += "-" + digits.Substring(7, Math.Min(2, digits.Length - 7));
                if (digits.Length >= 9)
                    formatted += "-" + digits.Substring(9, Math.Min(2, digits.Length - 9));
            }

            TxtPhone.Text = formatted;
            TxtPhone.CaretIndex = formatted.Length;
            _isFormattingPhone = false;
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string fullName = TxtFullName.Text.Trim();
            string login = TxtLogin.Text.Trim();
            string email = TxtEmail.Text.Trim();
            string phone = TxtPhone.Text.Trim();
            string password = PwdPassword.Password;
            string confirm = PwdConfirm.Password;

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageHelper.ShowWarning("Все поля обязательны для заполнения.");
                return;
            }

            if (login.Length < 4)
            {
                MessageHelper.ShowWarning("Логин должен содержать минимум 4 символа.");
                return;
            }

            if (!AuthHelper.IsValidEmail(email))
            {
                MessageHelper.ShowWarning("Введите корректный адрес электронной почты (например, user@mail.ru).");
                return;
            }

            if (!AuthHelper.IsValidPhone(phone))
            {
                MessageHelper.ShowWarning("Введите номер телефона полностью в формате +7 (XXX) XXX-XX-XX.");
                return;
            }

            if (password.Length < 6)
            {
                MessageHelper.ShowWarning("Пароль должен содержать минимум 6 символов.");
                return;
            }

            if (password != confirm)
            {
                MessageHelper.ShowWarning("Введенные пароли не совпадают.");
                return;
            }

            if (Core.Context.Users.Any(u => u.Login == login))
            {
                MessageHelper.ShowError("Пользователь с таким логином уже существует.");
                return;
            }

            if (Core.Context.Users.Any(u => u.Email == email))
            {
                MessageHelper.ShowError("Указанный Email уже зарегистрирован.");
                return;
            }

           

            bool isSeller = ChkIsSeller.IsChecked == true;
            string targetRoleName = isSeller ? "Продавец" : "Пользователь";
            var userRole = Core.Context.Roles.FirstOrDefault(r => r.RoleName == targetRoleName);
            if (userRole == null)
            {
                MessageHelper.ShowError($"В базе данных не найдена роль «{targetRoleName}».");
                return;
            }

            int? sellerId = null;

            if (isSeller)
            {
                string shopName = TxtShopName.Text.Trim();
                if (string.IsNullOrWhiteSpace(shopName))
                {
                    MessageHelper.ShowWarning("Укажите название вашего магазина.");
                    return;
                }

                var existingSeller = Core.Context.Sellers.FirstOrDefault(s => s.SellerName == shopName);
                if (existingSeller == null)
                {
                    existingSeller = new Sellers { SellerName = shopName, Rating = 5.00m };
                    Core.Context.Sellers.Add(existingSeller);
                    Core.Context.SaveChanges();
                }
                sellerId = existingSeller.SellerID;
             }   

            var newUser = new Users
            {
                FullName = fullName,
                Login = login,
                Email = email,
                Phone = phone,
                PasswordHash = AuthHelper.ComputeSha256Hash(password),
                RoleID = userRole.RoleID,
                SellerID = sellerId
            };

            Core.Context.Users.Add(newUser);
            Core.Context.SaveChanges();

            MessageHelper.ShowInfo("Регистрация прошла успешно! Теперь вы можете войти в систему.");
            NavigationService?.Navigate(new AuthPage());
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AuthPage());
        }

        private void ChkIsSeller_Changed(object sender, RoutedEventArgs e)
        {
            SellerShopPanel.Visibility = ChkIsSeller.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
