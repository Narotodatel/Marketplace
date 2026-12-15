using Marketplace.Helpers;
using Marketplace.Windows;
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
    /// Логика взаимодействия для SellerPage.xaml
    /// </summary>
    public partial class SellerPage : Page
    {
        public SellerPage()
        {
            InitializeComponent();
            TxtShopTitle.Text = Core.CurrentUser?.Sellers != null
                ? $"Магазин: {Core.CurrentUser.Sellers.SellerName}"
                : "Мои товары";

            var cats = new List<Categories> { new Categories { CategoryID = 0, CategoryName = "Все категории" } };
            cats.AddRange(Core.Context.Categories.ToList());
            CmbCategory.ItemsSource = cats;
            CmbCategory.SelectedIndex = 0;

            RefreshProducts();
        }

        private void RefreshProducts()
        {
            if (Core.CurrentUser == null) return;

            IEnumerable<Products> query = Core.Context.Products
                .Where(p => p.SellerID == Core.CurrentUser.SellerID)
                .ToList();

            string search = TxtSearch?.Text.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Title.ToLower().Contains(search) || p.Article.ToLower().Contains(search));
            }

            if (CmbCategory?.SelectedItem is Categories cat && cat.CategoryID > 0)
            {
                query = query.Where(p => p.CategoryID == cat.CategoryID);
            }

            SellerProductsGrid.ItemsSource = query.OrderByDescending(p => p.ProductID).ToList();
        }

        private void Filter_Changed(object sender, RoutedEventArgs e) => RefreshProducts();

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Clear();
            CmbCategory.SelectedIndex = 0;
            RefreshProducts();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var win = new ProductEditWindow();
            if (win.ShowDialog() == true) RefreshProducts();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (!(SellerProductsGrid.SelectedItem is Products selected))
            {
                MessageHelper.ShowWarning("Выберите товар в таблице.");
                return;
            }
            var win = new ProductEditWindow(selected);
            if (win.ShowDialog() == true) RefreshProducts();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!(SellerProductsGrid.SelectedItem is Products selected))
            {
                MessageHelper.ShowWarning("Выберите товар в таблице.");
                return;
            }

            if (MessageHelper.Confirm($"Удалить ваш товар «{selected.Title}»?"))
            {
                var related = Core.Context.OrderItems.Where(oi => oi.ProductID == selected.ProductID).ToList();
                foreach (var item in related) Core.Context.OrderItems.Remove(item);

                Core.Context.Products.Remove(selected);
                Core.Context.SaveChanges();
                RefreshProducts();
                MessageHelper.ShowInfo("Товар удалён.");
            }
        }

        private void BtnChangePass_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ChangePassPage());
        }
    }
}
