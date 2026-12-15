using Marketplace.Helpers;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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


namespace Marketplace.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private Products _product;
        private readonly bool _isNew;
        private string _selectedImageFile;

        public ProductEditWindow(Products product = null)
        {
            InitializeComponent();
            CmbCategory.ItemsSource = Core.Context.Categories.ToList();
            CmbSeller.ItemsSource = Core.Context.Sellers.ToList();

            if (product == null)
            {
                _isNew = true;
                _product = new Products();
                TxtWindowTitle.Text = "Добавление нового товара";
                if (CmbCategory.Items.Count > 0) CmbCategory.SelectedIndex = 0;
                if (CmbSeller.Items.Count > 0) CmbSeller.SelectedIndex = 0;
            }
            else
            {
                _isNew = false;
                _product = product;
                TxtWindowTitle.Text = $"Редактирование: {product.Article}";
                TxtArticle.Text = product.Article;
                TxtTitle.Text = product.Title;
                TxtPrice.Text = product.Price.ToString("0.##");
                TxtDiscount.Text = product.Discount.ToString();
                TxtStock.Text = product.StockQuantity.ToString();
                TxtDescription.Text = product.Description;
                CmbCategory.SelectedValue = product.CategoryID;
                CmbCategory.SelectedItem = Core.Context.Categories.FirstOrDefault(c => c.CategoryID == product.CategoryID);
                CmbSeller.SelectedItem = Core.Context.Sellers.FirstOrDefault(s => s.SellerID == product.SellerID);
                LoadPreview(product.DisplayImagePath);
            }
            if (Core.CurrentUser?.Roles?.RoleName == "Продавец" && Core.CurrentUser.SellerID.HasValue)
            {
                CmbSeller.SelectedItem = Core.Context.Sellers.FirstOrDefault(s => s.SellerID == Core.CurrentUser.SellerID.Value);
                CmbSeller.IsEnabled = false;
            }
        }

        private void LoadPreview(string path)
        {
            try
            {
                Uri uri = path.StartsWith("/") ? new Uri(path, UriKind.Relative) : new Uri(path, UriKind.Absolute);
                ImgPreview.Source = new BitmapImage(uri);
            }
            catch { }
        }

        private void DigitsOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^\d+$");
        }

        private void DecimalOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[\d,\.]+$");
        }

        private void BtnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Filter = "Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg"
            };
            if (dlg.ShowDialog() == true)
            {
                _selectedImageFile = dlg.FileName;
                LoadPreview(_selectedImageFile);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string article = TxtArticle.Text.Trim();
            string title = TxtTitle.Text.Trim();

            if (string.IsNullOrWhiteSpace(article) || string.IsNullOrWhiteSpace(title))
            {
                MessageHelper.ShowWarning("Заполните поля «Артикул» и «Наименование товара».");
                return;
            }

            if (!(CmbCategory.SelectedItem is Categories category) || !(CmbSeller.SelectedItem is Sellers seller))
            {
                MessageHelper.ShowWarning("Выберите категорию и продавца.");
                return;
            }

            string normalizedPrice = TxtPrice.Text.Replace('.', ',');
            if (!decimal.TryParse(normalizedPrice, out decimal price) || price < 1 || price > 1000000)
            {
                MessageHelper.ShowWarning("Цена должна быть числом от 1 до 1 000 000 ₽.");
                return;
            }

            if (!int.TryParse(TxtDiscount.Text, out int discount) || discount < 0 || discount > 90)
            {
                MessageHelper.ShowWarning("Скидка должна быть целым числом от 0 до 90%.");
                return;
            }

            if (!int.TryParse(TxtStock.Text, out int stock) || stock < 0 || stock > 100000)
            {
                MessageHelper.ShowWarning("Остаток на складе должен быть от 0 до 100 000 шт.");
                return;
            }

            if (_isNew && Core.Context.Products.Any(p => p.Article == article))
            {
                MessageHelper.ShowError("Товар с таким артикулом уже существует.");
                return;
            }

            _product.Article = article;
            _product.Title = title;
            _product.CategoryID = category.CategoryID;
            _product.SellerID = seller.SellerID;
            _product.Price = price;
            _product.Discount = discount;
            _product.StockQuantity = stock;
            _product.Description = TxtDescription.Text.Trim();

            if (!string.IsNullOrEmpty(_selectedImageFile))
            {
                string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages");
                Directory.CreateDirectory(imagesDir);
                string destFileName = $"{Guid.NewGuid()}{Path.GetExtension(_selectedImageFile)}";
                string destPath = Path.Combine(imagesDir, destFileName);
                File.Copy(_selectedImageFile, destPath, true);
                _product.ImagePath = Path.Combine("ProductImages", destFileName);
            }

            if (_isNew)
            {
                Core.Context.Products.Add(_product);
            }

            Core.Context.SaveChanges();
            MessageHelper.ShowInfo("Данные товара успешно сохранены!");
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }


    }
}
