using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Marketplace.Helpers
{
    public static class CaptchaHelper
    {
        private static readonly Random _random = new Random();
        private const string Chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        public static string GenerateCaptcha(Canvas canvas, int length = 5)
        {
            canvas.Children.Clear();
            canvas.Background = new SolidColorBrush(Color.FromRgb(235, 238, 245));

            double width = canvas.Width > 0 ? canvas.Width : 180;
            double height = canvas.Height > 0 ? canvas.Height : 50;

            // Линии шума
            for (int i = 0; i < 6; i++)
            {
                Line line = new Line
                {
                    X1 = _random.Next(0, (int)width),
                    Y1 = _random.Next(0, (int)height),
                    X2 = _random.Next(0, (int)width),
                    Y2 = _random.Next(0, (int)height),
                    Stroke = new SolidColorBrush(Color.FromRgb(
                        (byte)_random.Next(120, 200),
                        (byte)_random.Next(120, 200),
                        (byte)_random.Next(120, 200))),
                    StrokeThickness = 1.5
                };
                canvas.Children.Add(line);
            }

            // Символы капчи со случайным наклоном и смещением
            StringBuilder code = new StringBuilder();
            for (int i = 0; i < length; i++)
            {
                char ch = Chars[_random.Next(Chars.Length)];
                code.Append(ch);

                TextBlock tb = new TextBlock
                {
                    Text = ch.ToString(),
                    FontSize = _random.Next(20, 26),
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Color.FromRgb(
                        (byte)_random.Next(20, 110),
                        (byte)_random.Next(20, 110),
                        (byte)_random.Next(80, 160))),
                    RenderTransform = new RotateTransform(_random.Next(-25, 25))
                };

                Canvas.SetLeft(tb, 14 + i * 30);
                Canvas.SetTop(tb, _random.Next(6, 16));
                canvas.Children.Add(tb);
            }

            return code.ToString();
        }

        public static bool VerifyCaptcha(string expected, string actual)
        {
            return !string.IsNullOrWhiteSpace(actual) &&
                   string.Equals(expected, actual.Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
