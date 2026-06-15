using PetPlace.DB;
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
using Microsoft.Win32;
using System.IO;


namespace PetPlace.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductImageWindow.xaml
    /// </summary>
    public partial class ProductImageWindow : Window
    {
        private int productId;
        public ProductImageWindow(int productId)
        {
            InitializeComponent();
            this.productId = productId;
            Owner = Application.Current.MainWindow;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tbImageUrl.Text))
                {
                    MessageBox.Show("Введите URL изображения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cbIsMain.IsChecked == true)
                {
                    var existingMain = DBClass.connect.ProductImages.Where(img => img.ProductId == productId && img.IsMain == true);
                    foreach (var img in existingMain)
                        img.IsMain = false;
                }

                var newImage = new ProductImages
                {
                    ProductId = productId,
                    ImageUrl = tbImageUrl.Text,
                    IsMain = cbIsMain.IsChecked ?? false
                };
                DBClass.connect.ProductImages.Add(newImage);
                DBClass.connect.SaveChanges();
                MessageBox.Show("Изображение добавлено.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }
        private void SelectFile_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Изображения (*.png;*.jpg;*.jpeg;*.gif;*.bmp)|*.png;*.jpg;*.jpeg;*.gif;*.bmp|Все файлы (*.*)|*.*",
                Title = "Выберите изображение товара"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                     string destDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "Products");
                    Directory.CreateDirectory(destDir);

                    string fileName = System.IO.Path.GetFileName(dialog.FileName);
                    string uniqueName = $"{Guid.NewGuid()}_{fileName}";
                    string destPath = System.IO.Path.Combine(destDir, uniqueName);

                    File.Copy(dialog.FileName, destPath, true);

                    string relativePath = $"/Images/Products/{uniqueName}";
                    tbImageUrl.Text = relativePath;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка копирования файла: {ex.Message}", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
