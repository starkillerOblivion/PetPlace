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
    /// Логика взаимодействия для ProductDetailPage.xaml
    /// </summary>
    public partial class ProductDetailPage : Page
    {
        private int productId;
        private Products currentProduct;

        public ProductDetailPage(int id)
        {
            InitializeComponent();
            productId = id;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProductData();
        }

        private void LoadProductData()
        {
            try
            {
                currentProduct = DBClass.connect.Products.FirstOrDefault(p => p.Id == productId && p.IsActive == true);
                if (currentProduct == null)
                {
                    MessageBox.Show("Товар не найден или неактивен.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    NavigationService.GoBack();
                    return;
                }

                tbName.Text = currentProduct.Name;
                tbPrice.Text = $"{currentProduct.Price:C}";
                tbQuantity.Text = $"В наличии: {currentProduct.Quantity} шт.";
                tbDescription.Text = currentProduct.Description;

                var mainImage = DBClass.connect.ProductImages.FirstOrDefault(img => img.ProductId == productId && img.IsMain == true);
                imgMain.Source = ImageHelper.LoadImage(mainImage?.ImageUrl);

                var allImages = DBClass.connect.ProductImages.Where(img => img.ProductId == productId).ToList();
                var imageViewModels = allImages.Select(img => new ProductImageViewModel
                {
                    Id = img.Id,
                    Source = ImageHelper.LoadImage(img.ImageUrl),
                    IsMain = img.IsMain ?? false
                }).ToList();
                icImages.ItemsSource = imageViewModels;

                var reviews = DBClass.connect.Reviews
                .Where(r => r.ProductId == productId)
                .Select(r => new
                {
                    FullName = r.Users.FullName,
                    r.Rating,
                    r.Comment,
                    r.CreatedAt
                }).ToList();
                lvReviews.ItemsSource = reviews;

                var questions = DBClass.connect.Questions
                .Where(q => q.ProductId == productId)
                .Select(q => new
                {
                    q.QuestionText,
                    q.CreatedAt,
                    AnswerText = q.QuestionAnswers.FirstOrDefault().AnswerText
                }).ToList();
                lvQuestions.ItemsSource = questions;

                var similar = DBClass.connect.Products
                .Where(p => p.CategoryId == currentProduct.CategoryId && p.Id != productId && p.IsActive == true)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    SellerName = p.Sellers.ShopName
                })
                .Take(10)
                .ToList(); 

                var similarWithImages = similar.Select(p => new SimilarProductViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    SellerName = p.SellerName,
                    MainImageUrl = GetMainImageUrl(p.Id) 
                }).ToList();

                icSimilar.ItemsSource = similarWithImages;

                bool isLoggedIn = MainWindow.CurrentUserId != -1;
                btnAddToFavorites.Visibility = isLoggedIn ? Visibility.Visible : Visibility.Collapsed;
                if (currentProduct.Quantity <= 0 || currentProduct.IsActive != true)
                {
                    btnAddToCart.IsEnabled = false;
                    btnAddToCart.Content = "Нет в наличии";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private string GetMainImageUrl(int productId)
        {
            var mainImg = DBClass.connect.ProductImages.FirstOrDefault(img => img.ProductId == productId && img.IsMain == true);
            return mainImg?.ImageUrl ?? "/Images/no-image.png";
        }
        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MainWindow.CurrentUserId == -1)
                {
                    MessageBox.Show("Войдите в аккаунт, чтобы добавить товар в корзину.", "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.Navigate(new LoginPage());
                    return;
                }

                var existing = DBClass.connect.Cart.FirstOrDefault(c => c.UserId == MainWindow.CurrentUserId && c.ProductId == productId);
                if (existing != null)
                    existing.Quantity++;
                else
                {
                    DBClass.connect.Cart.Add(new Cart
                    {
                        UserId = MainWindow.CurrentUserId,
                        ProductId = productId,
                        Quantity = 1,
                        AddedAt = DateTime.Now
                    });
                }
                DBClass.connect.SaveChanges();
                MessageBox.Show("Товар добавлен в корзину!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления в корзину: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddToFavorites_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MainWindow.CurrentUserId == -1)
                {
                    MessageBox.Show("Войдите в аккаунт, чтобы добавить товар в избранное.", "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.Navigate(new LoginPage());
                    return;
                }

                var existing = DBClass.connect.Favorites.FirstOrDefault(f => f.UserId == MainWindow.CurrentUserId && f.ProductId == productId);
                if (existing != null)
                {
                    MessageBox.Show("Товар уже в избранном.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                DBClass.connect.Favorites.Add(new Favorites
                {
                    UserId = MainWindow.CurrentUserId,
                    ProductId = productId,
                    AddedAt = DateTime.Now
                });
                DBClass.connect.SaveChanges();
                MessageBox.Show("Товар добавлен в избранное!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления в избранное: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAskQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (MainWindow.CurrentUserId == -1)
            {
                MessageBox.Show("Войдите в аккаунт, чтобы задать вопрос.");
                NavigationService.Navigate(new LoginPage());
                return;
            }
            NavigationService.Navigate(new AskQuestionPage(productId));
        }

        private void SimilarProduct_Click(object sender, MouseButtonEventArgs e)
        {
            int id = (int)((Border)sender).Tag;
            NavigationService.Navigate(new ProductDetailPage(id));
        }

        private void BtnAddToCompare_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (currentProduct == null) return;

                var compareList = MainWindow.CompareProducts;
                if (compareList == null)
                    MainWindow.CompareProducts = new List<int>();

                if (MainWindow.CompareProducts.Contains(currentProduct.Id))
                {
                    MessageBox.Show("Этот товар уже добавлен в сравнение.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (MainWindow.CompareProducts.Count >= 4)
                {
                    MessageBox.Show("Можно сравнивать не более 4 товаров одновременно. Удалите один из списка сравнения.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                MainWindow.CompareProducts.Add(currentProduct.Id);
                MessageBox.Show($"Товар \"{currentProduct.Name}\" добавлен в сравнение.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
        public class SimilarProductViewModel
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public string SellerName { get; set; }
            public string MainImageUrl { get; set; }
        }
    }
}
