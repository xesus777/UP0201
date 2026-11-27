using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UP_Bicycle
{
    public partial class Products
    {
        /// <summary>
        /// Загружает фото товара в память из папки Images (или заглушку picture.png) без блокировки файла на диске.
        /// </summary>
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

        /// <summary>
        /// Итоговая цена товара с учетом скидки.
        /// </summary>
        public decimal FinalPrice => Discount > 0 ? Price * (100 - Discount) / 100m : Price;

        /// <summary>
        /// Показывает старую перечеркнутую цену только при наличии скидки.
        /// </summary>
        public Visibility HasDiscountVisibility => Discount > 0 ? Visibility.Visible : Visibility.Collapsed;

        /// <summary>
        /// Цвет фона карточки по ТЗ: нет на складе -> серый, скидка > 15% -> #483D8B, иначе белый.
        /// </summary>
        public Brush CardBackground
        {
            get
            {
                if (StockQuantity == 0)
                    return Brushes.LightGray;
                if (Discount > 15)
                    return (SolidColorBrush)new BrushConverter().ConvertFrom("#483D8B");
                return Brushes.White;
            }
        }

        /// <summary>
        /// Цвет шрифта карточки для контрастности на темном фоне #483D8B.
        /// </summary>
        public Brush CardForeground => (StockQuantity > 0 && Discount > 15) ? Brushes.White : Brushes.Black;
    }
}
