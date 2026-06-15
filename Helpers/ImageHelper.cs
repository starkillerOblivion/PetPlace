using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;
using System.Windows.Media.Imaging;

namespace PetPlace.Helpers
{
    public static class ImageHelper
    {
        public const string PlaceholderImagePath = "/Images/zaglush.jpg";
        private static readonly string BaseDirectory = AppDomain.CurrentDomain.BaseDirectory;

        public static BitmapImage LoadImage(string imageUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(imageUrl))
                    return LoadPlaceholder();

                string relativePath = imageUrl.TrimStart('/');
                string absolutePath = Path.Combine(BaseDirectory, relativePath);

                if (File.Exists(absolutePath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(absolutePath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    return bitmap;
                }
                else
                {
                    var uri = new Uri(imageUrl, UriKind.RelativeOrAbsolute);
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = uri;
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    return bitmap;
                }
            }
            catch
            {
                return LoadPlaceholder();
            }
        }

        private static BitmapImage LoadPlaceholder()
        {
            try
            {
                string placeholderPath = Path.Combine(BaseDirectory, PlaceholderImagePath.TrimStart('/'));
                if (File.Exists(placeholderPath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(placeholderPath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    return bitmap;
                }
            }
            catch { }
            return null;
        }

        public static string CopyProductImageToAppFolder()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Изображения (*.png;*.jpg;*.jpeg;*.gif;*.bmp)|*.png;*.jpg;*.jpeg;*.gif;*.bmp|Все файлы (*.*)|*.*",
                Title = "Выберите изображение товара"
            };
            if (dialog.ShowDialog() != true) return null;

            try
            {
                string destDir = Path.Combine(BaseDirectory, "Images", "Products");
                Directory.CreateDirectory(destDir);

                string ext = Path.GetExtension(dialog.FileName);
                string uniqueName = $"{Guid.NewGuid()}{ext}";
                string destPath = Path.Combine(destDir, uniqueName);

                File.Copy(dialog.FileName, destPath, true);
                return $"/Images/Products/{uniqueName}";
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка копирования файла: {ex.Message}", "Ошибка",
                                                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                return null;
            }
        }
    }
}
