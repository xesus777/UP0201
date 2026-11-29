using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ToyWorld
{
    public partial class Products
    {
        public ImageSource FullImagePath
        {
            get
            {
                string baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                string path = Path.Combine(baseDir, "picture.png");

                if (!string.IsNullOrWhiteSpace(ImagePath))
                {
                    string customPath = Path.Combine(baseDir, ImagePath);
                    if (File.Exists(customPath)) path = customPath;
                }

                if (!File.Exists(path)) return null;

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(path);
                bitmap.EndInit();
                bitmap.Freeze();
                return bitmap;
            }
        }

        public decimal FinalPrice => Discount > 0 ? Price * (100 - Discount) / 100m : Price;

        public Visibility HasDiscountVisibility => Discount > 0 ? Visibility.Visible : Visibility.Collapsed;

        /// <summary>
        /// Подсветка строк по ТЗ: нет на складе -> голубой, скидка > 17% -> #FFDEAD, иначе белый.
        /// </summary>
        public Brush CardBackground
        {
            get
            {
                if (StockQuantity == 0)
                    return Brushes.LightBlue;
                if (Discount > 17)
                    return (SolidColorBrush)new BrushConverter().ConvertFrom("#FFDEAD");
                return Brushes.White;
            }
        }
    }
}
