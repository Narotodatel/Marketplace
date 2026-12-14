using Marketplace.Helpers;
using Marketplace.Windows;
using Microsoft.Win32;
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
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public class CategoryChartItem
    {
        public string CategoryName { get; set; }
        public string SummaryLabel { get; set; }
        public double Percentage { get; set; }
    }

    public partial class AdminPage : Page
    {
        private List<Products> _currentFilteredProducts = new List<Products>();

        public AdminPage()
        {
            InitializeComponent();
            LoadFilterData();
            RefreshProducts();
            RefreshOrders();
            RefreshChart();
        }

        private void LoadFilterData()
        {
            var cats = new List<Categories> { new Categories { CategoryID = 0, CategoryName = "Все категории" } };
            cats.AddRange(Core.Context.Categories.ToList());
            CmbAdminCategory.ItemsSource = cats;
            CmbAdminCategory.SelectedIndex = 0;

            var statuses = Core.Context.OrderStatuses.ToList();
            CmbOrderStatus.ItemsSource = statuses;
            if (statuses.Count > 0) CmbOrderStatus.SelectedIndex = 0;
        }

        private void RefreshProducts()
        {
            if (Core.Context == null || AdminProductsGrid == null) return;

            IEnumerable<Products> query = Core.Context.Products.ToList();

            string search = TxtAdminSearch?.Text.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Title.ToLower().Contains(search) || p.Article.ToLower().Contains(search));
            }

            if (CmbAdminCategory?.SelectedItem is Categories cat && cat.CategoryID > 0)
            {
                query = query.Where(p => p.CategoryID == cat.CategoryID);
            }

            switch (CmbAdminSort?.SelectedIndex)
            {
                case 0: query = query.OrderByDescending(p => p.ProductID); break;
                case 1: query = query.OrderBy(p => p.FinalPrice); break;
                case 2: query = query.OrderByDescending(p => p.FinalPrice); break;
                case 3: query = query.OrderBy(p => p.StockQuantity); break;
            }

            _currentFilteredProducts = query.ToList();
            AdminProductsGrid.ItemsSource = _currentFilteredProducts;
        }

        private void RefreshOrders()
        {
            AdminOrdersGrid.ItemsSource = Core.Context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToList();
        }

        private void RefreshChart()
        {
            var allProducts = Core.Context.Products.ToList();
            int totalStock = allProducts.Sum(p => p.StockQuantity);
            if (totalStock == 0) totalStock = 1;

            var chartData = Core.Context.Categories.ToList().Select(c =>
            {
                var catProducts = allProducts.Where(p => p.CategoryID == c.CategoryID).ToList();
                int stock = catProducts.Sum(p => p.StockQuantity);
                decimal totalValue = catProducts.Sum(p => p.FinalPrice * p.StockQuantity);
                double pct = Math.Round((double)stock / totalStock * 100, 1);

                return new CategoryChartItem
                {
                    CategoryName = c.CategoryName,
                    Percentage = pct,
                    SummaryLabel = $"{stock} шт. ({pct}%) | Сумма: {totalValue:N2} ₽"
                };
            }).ToList();

            ChartItemsControl.ItemsSource = chartData;
        }

        private void AdminFilter_Changed(object sender, RoutedEventArgs e) => RefreshProducts();

        private void BtnAdminReset_Click(object sender, RoutedEventArgs e)
        {
            TxtAdminSearch.Clear();
            CmbAdminCategory.SelectedIndex = 0;
            CmbAdminSort.SelectedIndex = 0;
            RefreshProducts();
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            var win = new ProductEditWindow();
            if (win.ShowDialog() == true)
            {
                RefreshProducts();
                RefreshChart();
            }
        }

        private void BtnEditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (!(AdminProductsGrid.SelectedItem is Products selected))
            {
                MessageHelper.ShowWarning("Выберите товар в таблице для редактирования.");
                return;
            }

            var win = new ProductEditWindow(selected);
            if (win.ShowDialog() == true)
            {
                RefreshProducts();
                RefreshChart();
            }
        }

        private void BtnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (!(AdminProductsGrid.SelectedItem is Products selected))
            {
                MessageHelper.ShowWarning("Выберите товар в таблице для удаления.");
                return;
            }

            if (MessageHelper.Confirm($"Вы действительно хотите удалить товар «{selected.Title}» (арт. {selected.Article})?"))
            {
                var relatedOrderItems = Core.Context.OrderItems.Where(oi => oi.ProductID == selected.ProductID).ToList();
                foreach (var item in relatedOrderItems)
                {
                    Core.Context.OrderItems.Remove(item);
                }

                Core.Context.Products.Remove(selected);
                Core.Context.SaveChanges();

                RefreshProducts();
                RefreshChart();
                MessageHelper.ShowInfo("Товар успешно удален.");
            }
        }

        private void BtnUpdateOrderStatus_Click(object sender, RoutedEventArgs e)
        {
            if (!(AdminOrdersGrid.SelectedItem is Orders selectedOrder))
            {
                MessageHelper.ShowWarning("Выберите заказ в таблице.");
                return;
            }

            if (!(CmbOrderStatus.SelectedItem is OrderStatuses status))
            {
                MessageHelper.ShowWarning("Выберите новый статус.");
                return;
            }

            selectedOrder.StatusID = status.StatusID;
            Core.Context.SaveChanges();
            RefreshOrders();
            MessageHelper.ShowInfo($"Статус заказа №{selectedOrder.OrderID} изменен на «{status.StatusName}».");
        }

        private void BtnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog { Filter = "Excel файл (*.xlsx)|*.xlsx", FileName = "Отчет_Маркетплейс.xlsx" };
            if (dlg.ShowDialog() == true)
            {
                ExportHelper.ExportToExcel(dlg.FileName, _currentFilteredProducts);
                MessageHelper.ShowInfo("Отчет успешно экспортирован в Excel (.xlsx)!");
            }
        }

        private void BtnExportDocx_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog { Filter = "Документ Word (*.docx)|*.docx", FileName = "Отчет_Маркетплейс.docx" };
            if (dlg.ShowDialog() == true)
            {
                ExportHelper.ExportToDocx(dlg.FileName, _currentFilteredProducts);
                MessageHelper.ShowInfo("Отчет успешно экспортирован в Word (.docx)!");
            }
        }

        private void BtnExportPdf_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog { Filter = "PDF документ (*.pdf)|*.pdf", FileName = "Отчет_Маркетплейс.pdf" };
            if (dlg.ShowDialog() == true)
            {
                ExportHelper.ExportToPdf(dlg.FileName, _currentFilteredProducts);
                MessageHelper.ShowInfo("Отчет успешно экспортирован в PDF (.pdf)!");
            }
        }

        private void BtnChangePass_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ChangePassPage());
        }
    }
}
