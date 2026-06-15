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

namespace PetPlace.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private Products product;
        private int sellerId;
        private bool isEdit;

        public ProductEditWindow(int sellerId, int? productId = null)
        {
            InitializeComponent();
            this.sellerId = sellerId;
            Owner = Application.Current.MainWindow;
            LoadCategories();
            if (productId.HasValue)
            {
                isEdit = true;
                tbTitle.Text = "Редактирование товара";
                LoadProduct(productId.Value);
            }
            else
            {
                isEdit = false;
                tbTitle.Text = "Добавление товара";
                product = new Products { SellerId = sellerId, IsActive = true };
                DataContext = product;
            }
        }

        private void LoadCategories()
        {
            try
            {
                var categories = DBClass.connect.Categories.ToList();
                cmbCategory.ItemsSource = categories;
                //cmbCategory.DisplayMemberPath = "Name";
                cmbCategory.SelectedValuePath = "Id";
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}"); }
        }

        private void LoadProduct(int productId)
        {
            try
            {
                product = DBClass.connect.Products.First(p => p.Id == productId);
                DataContext = product;
                tbName.Text = product.Name;
                tbDescription.Text = product.Description;
                tbPrice.Text = product.Price.ToString();
                tbQuantity.Text = product.Quantity.ToString();
                cmbCategory.SelectedValue = product.CategoryId;
                LoadImages();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки товара: {ex.Message}"); }
        }

        private void LoadImages()
        {
            try
            {
                var images = DBClass.connect.ProductImages.Where(img => img.ProductId == product.Id).ToList();
                lvImages.ItemsSource = images;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки изображений: {ex.Message}"); }
        }

        private void BtnAddImage_Click(object sender, RoutedEventArgs e)
        {
            if (product.Id == 0)
            {
                MessageBox.Show("Сначала сохраните товар, чтобы добавить изображения.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var win = new ProductImageWindow(product.Id);
            win.ShowDialog();
            LoadImages();
        }

        private void RemoveImage_Click(object sender, RoutedEventArgs e)
        {
            int imageId = (int)(sender as Button).Tag;
            try
            {
                var image = DBClass.connect.ProductImages.First(img => img.Id == imageId);
                DBClass.connect.ProductImages.Remove(image);
                DBClass.connect.SaveChanges();
                LoadImages();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка удаления: {ex.Message}"); }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tbName.Text))
                { MessageBox.Show("Введите название товара."); return; }
                if (cmbCategory.SelectedValue == null)
                { MessageBox.Show("Выберите категорию."); return; }
                if (!decimal.TryParse(tbPrice.Text, out decimal price) || price <= 0)
                { MessageBox.Show("Введите корректную цену."); return; }
                if (!int.TryParse(tbQuantity.Text, out int quantity) || quantity < 0)
                { MessageBox.Show("Введите корректное количество."); return; }

                product.Name = tbName.Text;
                product.Description = tbDescription.Text;
                product.Price = price;
                product.Quantity = quantity;
                product.CategoryId = (int)cmbCategory.SelectedValue;
                product.CreatedAt = DateTime.Now;
                product.SellerId = sellerId;

                if (!isEdit)
                {
                    DBClass.connect.Products.Add(product);
                    DBClass.connect.SaveChanges();
                }
                else
                {
                    DBClass.connect.SaveChanges();
                }
                MessageBox.Show("Товар сохранён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка сохранения: {ex.Message}"); }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
