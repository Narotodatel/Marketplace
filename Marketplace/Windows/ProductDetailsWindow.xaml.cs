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
using System.Windows.Shapes;

namespace Marketplace.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductDetailsWindow.xaml
    /// </summary>
    public partial class ProductDetailsWindow : Window
    {
        private readonly Products _product;

        public ProductDetailsWindow(Products product)
        {
            InitializeComponent();
            _product = product;
            DataContext = _product;

            AddReviewPanel.Visibility = Core.IsGuest ? Visibility.Collapsed : Visibility.Visible;
            LoadReviews();
        }

        private void LoadReviews()
        {
            ReviewsListBox.ItemsSource = Core.Context.Reviews
                .Where(r => r.ProductID == _product.ProductID)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
        }

        private void BtnSendReview_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null) return;

            string comment = TxtComment.Text.Trim();
            if (string.IsNullOrWhiteSpace(comment))
            {
                MessageHelper.ShowWarning("Напишите текст комментария перед публикацией.");
                return;
            }

            int rating = 5;
            if (CmbRating.SelectedItem is ComboBoxItem item && item.Tag != null)
            {
                int.TryParse(item.Tag.ToString(), out rating);
            }

            var review = new Reviews
            {
                ProductID = _product.ProductID,
                UserID = Core.CurrentUser.UserID,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.Now
            };

            Core.Context.Reviews.Add(review);
            Core.Context.SaveChanges();

            TxtComment.Clear();
            LoadReviews();
            MessageHelper.ShowInfo("Спасибо! Ваш отзыв опубликован.");
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
