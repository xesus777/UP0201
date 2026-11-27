using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Media;

namespace UP_Bicycle
{
    public partial class Products
    {
        /// <summary>
        /// Возвращает полный путь к фото товара в папке Images или к заглушке picture.png.
        /// </summary>
        public string FullImagePath
        {
            get
            {
                string baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                if (!string.IsNullOrWhiteSpace(ImagePath))
                {
                    string path = Path.Combine(baseDir, ImagePath);
                    if (File.Exists(path)) return path;
                }
                return Path.Combine(baseDir, "picture.png");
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
