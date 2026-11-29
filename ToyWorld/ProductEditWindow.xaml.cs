using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace ToyWorld
{
    public partial class ProductEditWindow : Window
    {
        private readonly Products _product;
        private string _selectedSourceImagePath;

        public ProductEditWindow(Products product)
        {
            InitializeComponent();
            _product = product;

            string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "icon.ico");
            if (File.Exists(iconPath))
                this.Icon = new BitmapImage(new Uri(iconPath));

            CategoryComboBox.ItemsSource = Core.Context.Categories.ToList();
            SupplierComboBox.ItemsSource = Core.Context.Suppliers.ToList();

            if (_product != null)
            {
                Title = "Редактирование товара";
                IdPanel.Visibility = Visibility.Visible;
                IdTextBox.Text = _product.ProductID.ToString();
                ArticleTextBox.Text = _product.Article;
                NameTextBox.Text = _product.ProductName;
                CategoryComboBox.SelectedValue = _product.CategoryID;
                ManufacturerTextBox.Text = _product.Manufacturers?.ManufacturerName;
                SupplierComboBox.SelectedValue = _product.SupplierID;
                UnitTextBox.Text = _product.Unit;
                PriceTextBox.Text = _product.Price.ToString("F2");
                StockTextBox.Text = _product.StockQuantity.ToString();
                DiscountTextBox.Text = _product.Discount.ToString();
                DescriptionTextBox.Text = _product.Description;
                ProductImage.Source = _product.FullImagePath;
            }
            else
            {
                Title = "Добавление товара";
                SetImagePreview(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "picture.png"));
            }
        }

        private void SetImagePreview(string path)
        {
            if (!File.Exists(path)) return;
            BitmapImage bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.UriSource = new Uri(path);
            bitmap.EndInit();
            ProductImage.Source = bitmap;
        }

        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png" };
            if (dlg.ShowDialog() == true)
            {
                _selectedSourceImagePath = dlg.FileName;
                SetImagePreview(_selectedSourceImagePath);
            }
        }

        private string SaveResizedImage(string sourcePath, string oldFileName)
        {
            string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            Directory.CreateDirectory(imagesDir);
            string newFileName = Guid.NewGuid().ToString("N") + ".jpg";
            string destPath = Path.Combine(imagesDir, newFileName);

            using (var srcImage = Image.FromFile(sourcePath))
            using (var resized = new Bitmap(300, 200))
            using (var graphics = Graphics.FromImage(resized))
            {
                graphics.DrawImage(srcImage, 0, 0, 300, 200);
                resized.Save(destPath, ImageFormat.Jpeg);
            }

            if (!string.IsNullOrEmpty(oldFileName))
            {
                string oldPath = Path.Combine(imagesDir, oldFileName);
                if (File.Exists(oldPath)) File.Delete(oldPath);
            }

            return newFileName;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string article = ArticleTextBox.Text.Trim();
            string name = NameTextBox.Text.Trim();
            string manufacturerName = ManufacturerTextBox.Text.Trim();
            string unit = UnitTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(article) || string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(manufacturerName) || string.IsNullOrWhiteSpace(unit) ||
                CategoryComboBox.SelectedValue == null || SupplierComboBox.SelectedValue == null)
            {
                MessageBox.Show("Заполните все обязательные поля и выберите значения из списков.", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (article.Length > 20 || name.Length > 250 || manufacturerName.Length > 100 || unit.Length > 20)
            {
                MessageBox.Show("Превышена допустимая длина текста в одном из полей.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int currentId = _product?.ProductID ?? 0;
            if (Core.Context.Products.Any(p => p.Article == article && p.ProductID != currentId))
            {
                MessageBox.Show("Товар с таким артикулом уже существует в базе данных.", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!decimal.TryParse(PriceTextBox.Text.Replace('.', ','), out decimal price) || price < 0 || price > 99999999.99m)
            {
                MessageBox.Show("Цена должна быть числом от 0 до 99 999 999,99 руб.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(StockTextBox.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Количество на складе не может принимать отрицательные значения.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(DiscountTextBox.Text, out int discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть целым числом от 0 до 100.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var manufacturer = Core.Context.Manufacturers.FirstOrDefault(m => m.ManufacturerName == manufacturerName);
            if (manufacturer == null)
            {
                manufacturer = new Manufacturers { ManufacturerName = manufacturerName };
                Core.Context.Manufacturers.Add(manufacturer);
                Core.Context.SaveChanges();
            }

            Products target = _product ?? new Products();
            if (_product == null) Core.Context.Products.Add(target);

            target.Article = article;
            target.ProductName = name;
            target.CategoryID = (int)CategoryComboBox.SelectedValue;
            target.ManufacturerID = manufacturer.ManufacturerID;
            target.SupplierID = (int)SupplierComboBox.SelectedValue;
            target.Unit = unit;
            target.Price = price;
            target.StockQuantity = stock;
            target.Discount = discount;
            target.Description = DescriptionTextBox.Text.Trim();

            if (!string.IsNullOrEmpty(_selectedSourceImagePath))
            {
                target.ImagePath = SaveResizedImage(_selectedSourceImagePath, target.ImagePath);
            }

            Core.Context.SaveChanges();
            MessageBox.Show("Данные товара успешно сохранены.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}
