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
using Marketplace.Windows;

namespace Marketplace.Pages
{
    /// <summary>
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        public Visibility AuthOnlyVisibility => Core.IsGuest ? Visibility.Collapsed : Visibility.Visible;

        public CatalogPage()
        {
            InitializeComponent();
            DataContext = this;
            ConfigureRoleAccess();
            LoadCategories();
            UpdateCatalog();
            UpdateCartButton();
        }

        private void ConfigureRoleAccess()
        {
            if (Core.IsGuest)
            {
                TxtGuestNotice.Visibility = Visibility.Visible;
                UserActionsPanel.Visibility = Visibility.Collapsed;
                FilterPanel.IsEnabled = false;
                FilterPanel.Opacity = 0.55;
                FilterPanel.ToolTip = "Поиск, сортировка и фильтрация доступны только авторизованным пользователям";
            }
            else
            {
                TxtGuestNotice.Visibility = Visibility.Collapsed;
                UserActionsPanel.Visibility = Visibility.Visible;
                FilterPanel.IsEnabled = true;
            }
        }

        private void LoadCategories()
        {
            var categories = new List<Categories>
            {
                new Categories { CategoryID = 0, CategoryName = "Все категории" }
            };
            categories.AddRange(Core.Context.Categories.ToList());
            CmbCategory.ItemsSource = categories;
            CmbCategory.SelectedIndex = 0;
        }

        private void UpdateCatalog()
        {
            if (Core.Context == null || ProductsListBox == null) return;

            IEnumerable<Products> query = Core.Context.Products.ToList();
            int totalCount = query.Count();

            if (!Core.IsGuest)
            {
                string search = TxtSearch?.Text.Trim().ToLower() ?? "";
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(p =>
                        p.Title.ToLower().Contains(search) ||
                        p.Article.ToLower().Contains(search) ||
                        (p.Description != null && p.Description.ToLower().Contains(search)));
                }

                if (CmbCategory?.SelectedItem is Categories selectedCat && selectedCat.CategoryID > 0)
                {
                    query = query.Where(p => p.CategoryID == selectedCat.CategoryID);
                }

                switch (CmbDiscount?.SelectedIndex)
                {
                    case 1: query = query.Where(p => p.Discount >= 1); break;
                    case 2: query = query.Where(p => p.Discount >= 15); break;
                    case 3: query = query.Where(p => p.Discount >= 25); break;
                }

                switch (CmbSort?.SelectedIndex)
                {
                    case 1: query = query.OrderBy(p => p.FinalPrice); break;
                    case 2: query = query.OrderByDescending(p => p.FinalPrice); break;
                    case 3: query = query.OrderByDescending(p => p.Discount); break;
                    case 4: query = query.OrderBy(p => p.Title); break;
                }
            }

            var result = query.ToList();
            ProductsListBox.ItemsSource = result;
            TxtCountInfo.Text = $"Показано товаров: {result.Count} из {totalCount}";
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            UpdateCatalog();
        }

        private void BtnResetFilters_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Clear();
            CmbCategory.SelectedIndex = 0;
            CmbDiscount.SelectedIndex = 0;
            CmbSort.SelectedIndex = 0;
            UpdateCatalog();
        }

        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is Products product)
            {
                if (product.StockQuantity <= 0)
                {
                    MessageHelper.ShowWarning("Товар временно отсутствует на складе.");
                    return;
                }

                CartHelper.AddProduct(product);
                UpdateCartButton();
                MessageHelper.ShowInfo($"Товар «{product.Title}» добавлен в корзину.");
            }
        }

        private void UpdateCartButton()
        {
            BtnCart.Content = $"Корзина ({CartHelper.TotalCount})";
        }

        private void BtnDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is Products product)
            {
                var detailsWin = new ProductDetailsWindow(product);
                detailsWin.ShowDialog();
                UpdateCatalog(); // Обновляем средний рейтинг после возможного нового отзыва
            }
        }

        private void BtnCart_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new CartPage());
        }

        private void BtnMyOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new MyOrdersPage());
        }

        private void BtnChangePass_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ChangePassPage());
        }
    }
}
