using PetPlace.DB;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PetPlace.Pages
{
    /// <summary>
    /// Логика взаимодействия для ComparePage.xaml
    /// </summary>
    public partial class ComparePage : Page
    {
        private ObservableCollection<CompareProduct> compareProducts = new ObservableCollection<CompareProduct>();
        private List<Products> foundProducts = new List<Products>();

        public ComparePage()
        {
            InitializeComponent();
            icCompareItems.ItemsSource = compareProducts;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCompareProductsFromGlobal();
        }
        private void LoadCompareProductsFromGlobal()
        {
            compareProducts.Clear();
            foreach (int productId in MainWindow.CompareProducts)
            {
                var product = DBClass.connect.Products.FirstOrDefault(p => p.Id == productId && p.IsActive == true);
                if (product != null)
                {
                    var compareItem = new CompareProduct
                    {
                        ProductId = product.Id,
                        Name = product.Name,
                        Price = product.Price,
                        SellerName = product.Sellers?.ShopName ?? "Неизвестный продавец",
                        Description = product.Description,
                        MainImageUrl = GetMainImageUrl(product.Id)
                    };
                    compareProducts.Add(compareItem);
                }
            }
        }
        private void TbSearchProduct_TextChanged(object sender, TextChangedEventArgs e)
        {
            string search = tbSearchProduct.Text.Trim();
            if (search.Length > 0)
            {
                foundProducts = DBClass.connect.Products
                    .Where(p => p.Name.Contains(search) && p.IsActive == true)
                    .Take(10)
                    .ToList();
                cmbFoundProducts.ItemsSource = foundProducts;
                cmbFoundProducts.IsDropDownOpen = true;
            }
            else
            {
                cmbFoundProducts.ItemsSource = null;
            }
        }

        private void CmbFoundProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFoundProducts.SelectedItem is Products selected)
            {
                AddSelectedProduct(selected);

                cmbFoundProducts.SelectedItem = null;
            }
        }

        private void AddSelectedProduct(Products product)
        {
            if (compareProducts.Count >= 4)
            {
                MessageBox.Show("Можно сравнивать не более 4 товаров одновременно.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (compareProducts.Any(cp => cp.ProductId == product.Id))
            {
                MessageBox.Show("Этот товар уже добавлен для сравнения.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var compareItem = new CompareProduct
            {
                ProductId = product.Id,
                Name = product.Name,
                Price = product.Price,
                SellerName = product.Sellers?.ShopName ?? "Неизвестный продавец",
                Description = product.Description,
                MainImageUrl = GetMainImageUrl(product.Id)
            };
            compareProducts.Add(compareItem);
            MainWindow.CompareProducts.Add(product.Id);

            tbSearchProduct.Text = "";
            cmbFoundProducts.ItemsSource = null;
        }
        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            if (cmbFoundProducts.SelectedItem is Products selected)
            {
                AddSelectedProduct(selected);
            }
            else
            {
                MessageBox.Show("Выберите товар из списка.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private string GetMainImageUrl(int productId)
        {
            var mainImg = DBClass.connect.ProductImages.FirstOrDefault(img => img.ProductId == productId && img.IsMain == true);
            return mainImg?.ImageUrl ?? "/Images/no-image.png";
        }

        private void RemoveProduct_Click(object sender, RoutedEventArgs e)
        {
            int productId = (int)(sender as Button).Tag;
            var toRemove = compareProducts.FirstOrDefault(cp => cp.ProductId == productId);
            if (toRemove != null)
            {
                compareProducts.Remove(toRemove);
                MainWindow.CompareProducts.Remove(productId); 
            }
        }

        public class CompareProduct
        {
            public int ProductId { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public string SellerName { get; set; }
            public string Description { get; set; }
            public string MainImageUrl { get; set; }
        }
    }
}
