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
    /// Логика взаимодействия для CartPage.xaml
    /// </summary>
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            LoadPickupPoints();
            RefreshCart();
        }

        private void LoadPickupPoints()
        {
            var points = Core.Context.PickupPoints.ToList();
            CmbPickupPoints.ItemsSource = points;
            if (points.Count > 0) CmbPickupPoints.SelectedIndex = 0;
        }

        private void RefreshCart()
        {
            CartGrid.ItemsSource = null;
            CartGrid.ItemsSource = CartHelper.Items;
            TxtTotalSum.Text = $"Итого: {CartHelper.TotalAmount:N2} ₽";
        }

        private void BtnRemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int productId)
            {
                if (MessageHelper.Confirm("Удалить выбранный товар из корзины?"))
                {
                    CartHelper.RemoveProduct(productId);
                    RefreshCart();
                }
            }
        }

        private void BtnCheckout_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null) return;

            if (CartHelper.Items.Count == 0)
            {
                MessageHelper.ShowWarning("Ваша корзина пуста.");
                return;
            }

            if (!(CmbPickupPoints.SelectedItem is PickupPoints selectedPoint))
            {
                MessageHelper.ShowWarning("Выберите пункт выдачи заказов.");
                return;
            }

            var initialStatus = Core.Context.OrderStatuses.FirstOrDefault(s => s.StatusName == "Оформлен")
                                ?? Core.Context.OrderStatuses.First();

            var order = new Orders
            {
                UserID = Core.CurrentUser.UserID,
                PickupPointID = selectedPoint.PickupPointID,
                StatusID = initialStatus.StatusID,
                OrderDate = DateTime.Now,
                TotalAmount = CartHelper.TotalAmount
            };

            Core.Context.Orders.Add(order);
            Core.Context.SaveChanges();

            foreach (var item in CartHelper.Items)
            {
                var orderItem = new OrderItems
                {
                    OrderID = order.OrderID,
                    ProductID = item.Product.ProductID,
                    Quantity = item.Quantity,
                    PriceAtPurchase = item.Product.FinalPrice
                };
                Core.Context.OrderItems.Add(orderItem);

                var dbProduct = Core.Context.Products.FirstOrDefault(p => p.ProductID == item.Product.ProductID);
                if (dbProduct != null && dbProduct.StockQuantity >= item.Quantity)
                {
                    dbProduct.StockQuantity -= item.Quantity;
                }
            }

            Core.Context.SaveChanges();
            CartHelper.Clear();

            MessageHelper.ShowInfo($"Заказ №{order.OrderID} успешно оформлен!\nПункт выдачи: {selectedPoint.City}, {selectedPoint.Address}.");
            NavigationService?.Navigate(new MyOrdersPage());
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new CatalogPage());
        }
    }
}
