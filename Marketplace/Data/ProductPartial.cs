using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Marketplace
{
    public partial class Products
    {
        public decimal FinalPrice => Math.Round(Price * (100 - Discount) / 100m, 2);

        public Visibility DiscountVisibility => Discount > 0 ? Visibility.Visible : Visibility.Collapsed;

        public string OldPriceText => Discount > 0 ? $"{Price:N2} ₽" : string.Empty;

        public string FinalPriceText => $"{FinalPrice:N2} ₽";

        public string DiscountBadgeText => Discount > 0 ? $"-{Discount}%" : string.Empty;

        public string AverageRatingText
        {
            get
            {
                if (Reviews == null || Reviews.Count == 0) return "Нет отзывов";
                double avg = Reviews.Average(r => r.Rating);
                return $"★ {avg:F1} ({Reviews.Count})";
            }
        }

        public string DisplayImagePath
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(ImagePath))
                {
                    string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ImagePath);
                    if (File.Exists(fullPath)) return fullPath;
                    if (File.Exists(ImagePath)) return ImagePath;
                }
                return "/Resources/picture.png";
            }
        }
    }
}
