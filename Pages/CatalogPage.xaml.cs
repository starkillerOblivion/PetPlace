using PetPlace.DB;
using PetPlace.Helpers;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PetPlace.Pages
{
    /// <summary>
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        private List<ProductViewModel> allProducts;

        public CatalogPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCatalog();
            LoadCategories();
        }

        private void LoadCatalog()
        {
            try
            {
                var products = DBClass.connect.Products
                    .Where(p => p.IsActive == true)
                    .ToList();

                allProducts = products.Select(p => new ProductViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Quantity = p.Quantity,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Categories?.Name ?? "Без категории",
                    SellerName = p.Sellers?.ShopName ?? "Неизвестный продавец",
                    MainImageUrl = GetMainImageUrl(p.Id)
                }).ToList();

                RenderProducts(allProducts);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки каталога: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetMainImageUrl(int productId)
        {
            try
            {
                var mainImage = DBClass.connect.ProductImages
                    .FirstOrDefault(img => img.ProductId == productId && img.IsMain == true);
                if (mainImage != null)
                    return mainImage.ImageUrl;
                var anyImage = DBClass.connect.ProductImages
                    .FirstOrDefault(img => img.ProductId == productId);
                return anyImage?.ImageUrl ?? ImageHelper.PlaceholderImagePath;
            }
            catch
            {
                return ImageHelper.PlaceholderImagePath;
            }
        }

        private void LoadCategories()
        {
            try
            {
                var categories = DBClass.connect.Categories
                    .Where(c => c.ParentId == null)
                    .OrderBy(c => c.Name)
                    .ToList();
                categories.Insert(0, new Categories { Id = -1, Name = "Все категории" });

                cmbCategory.ItemsSource = categories;
                cmbCategory.DisplayMemberPath = "Name";
                cmbCategory.SelectedValuePath = "Id";
                cmbCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}");
            }
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => FilterProducts();

        private void CmbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e) => FilterProducts();

        private void FilterProducts()
        {
            if (allProducts == null) return;

            string searchText = tbSearch.Text?.Trim().ToLower() ?? "";
            int selectedCategoryId = -1;
            if (cmbCategory.SelectedItem is Categories selectedCat)
                selectedCategoryId = selectedCat.Id;

            var filtered = allProducts.AsEnumerable();

            if (!string.IsNullOrEmpty(searchText))
                filtered = filtered.Where(p => p.Name.ToLower().Contains(searchText));

            if (selectedCategoryId != -1)
            {
                var categoryIds = GetCategoryAndSubcategoryIds(selectedCategoryId);
                filtered = filtered.Where(p => categoryIds.Contains(p.CategoryId));
            }

            RenderProducts(filtered.ToList());
        }

        private List<int> GetCategoryAndSubcategoryIds(int parentId)
        {
            var ids = new List<int> { parentId };
            var subcategories = DBClass.connect.Categories.Where(c => c.ParentId == parentId).ToList();
            foreach (var sub in subcategories)
                ids.AddRange(GetCategoryAndSubcategoryIds(sub.Id));
            return ids;
        }

        private void RenderProducts(List<ProductViewModel> products)
        {
            wpProducts.Children.Clear();

            if (!products.Any())
            {
                tbEmpty.Visibility = Visibility.Visible;
                return;
            }

            tbEmpty.Visibility = Visibility.Collapsed;

            foreach (var product in products)
            {
                var card = CreateProductCard(product);
                wpProducts.Children.Add(card);
            }
        }

        private Border CreateProductCard(ProductViewModel product)
        {
            var border = new Border
            {
                Style = (Style)FindResource("ProductCardStyle"),
                Tag = product.Id
            };

            var stack = new StackPanel();

            var imgBorder = new Border
            {
                Width = 140,
                Height = 140,
                CornerRadius = new CornerRadius(12),
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F5F5F5")),
                Margin = new Thickness(0, 10, 0, 10),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            var image = new Image
            {
                Source = ImageHelper.LoadImage(product.MainImageUrl),
                Stretch = Stretch.Uniform,
                Margin = new Thickness(8)
            };
            imgBorder.Child = image;

            var nameText = new TextBlock
            {
                Text = product.Name,
                FontWeight = FontWeights.Bold,
                FontSize = 15,
                Foreground = (Brush)Application.Current.Resources["PrimaryDarkBrush"],
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 8)
            };

            var priceBorder = new Border
            {
                Background = (Brush)Application.Current.Resources["PrimaryBrush"],
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(8, 4, 8, 4),
                Margin = new Thickness(0, 0, 0, 8)
            };
            var priceText = new TextBlock
            {
                Text = product.Price.ToString("C"),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                FontSize = 16,
                TextAlignment = TextAlignment.Center
            };
            priceBorder.Child = priceText;

            var sellerText = new TextBlock
            {
                Text = $"🏪 {product.SellerName}",
                FontSize = 11,
                Foreground = (Brush)Application.Current.Resources["TextSecondaryBrush"],
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 4)
            };

            var stockText = new TextBlock
            {
                Text = product.Quantity > 0 ? $"В наличии: {product.Quantity} шт." : "Нет в наличии",
                FontSize = 11,
                Foreground = product.Quantity > 0 ? (Brush)Application.Current.Resources["PrimaryBrush"] : (Brush)Application.Current.Resources["ErrorBrush"],
                TextAlignment = TextAlignment.Center
            };

            stack.Children.Add(imgBorder);
            stack.Children.Add(nameText);
            stack.Children.Add(priceBorder);
            stack.Children.Add(sellerText);
            stack.Children.Add(stockText);
            border.Child = stack;

            border.MouseLeftButtonUp += (s, e) => NavigationService.Navigate(new ProductDetailPage(product.Id));
            return border;
        }


        public class ProductViewModel
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public int CategoryId { get; set; }
            public string CategoryName { get; set; }
            public string SellerName { get; set; }
            public string MainImageUrl { get; set; }
        }
    }
}
