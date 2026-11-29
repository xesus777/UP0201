using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace StroyMaterials
{
    public partial class Products
    {
        /// <summary>
        /// Загружает фото товара в память без блокировки файла на диске; при отсутствии подставляет picture.png.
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

        public decimal FinalPrice => Discount > 0 ? Price * (100 - Discount) / 100m : Price;

        public Visibility HasDiscountVisibility => Discount > 0 ? Visibility.Visible : Visibility.Collapsed;

        /// <summary>
        /// Подсветка строк по ТЗ: нет на складе -> голубой, скидка > 12% -> #F4A460, иначе белый.
        /// </summary>
        public Brush CardBackground
        {
            get
            {
                if (StockQuantity == 0)
                    return Brushes.LightBlue;
                if (Discount > 12)
                    return (SolidColorBrush)new BrushConverter().ConvertFrom("#F4A460");
                return Brushes.White;
            }
        }
    }
}
