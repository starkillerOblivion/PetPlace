using PetPlace.DB;
using PetPlace.Windows;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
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
using Microsoft.Win32;

namespace PetPlace.Pages
{
    /// <summary>
    /// Логика взаимодействия для SellerDashboardPage.xaml
    /// </summary>
    public partial class SellerDashboardPage : Page
    {
        private int sellerId;
        private Sellers seller;
        private string currentLogoPath = "";
        public SellerDashboardPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (MainWindow.CurrentUserId == -1 || MainWindow.CurrentUserRole != "seller")
            {
                MessageBox.Show("Доступ запрещён. Только для продавцов.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                NavigationService.Navigate(new CatalogPage());
                return;
            }
            LoadSellerData();
            LoadStatistics();
            LoadProducts();
            LoadSellerOrders();
            LoadUnansweredQuestions();
            LoadUnansweredReviews();
        }

        private void LoadSellerData()
        {
            try
            {
                seller = DBClass.connect.Sellers.FirstOrDefault(s => s.UserId == MainWindow.CurrentUserId);
                if (seller == null)
                {
                    MessageBox.Show("Профиль продавца не найден. Обратитесь к администратору.", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                    NavigationService.GoBack();
                    return;
                }
                sellerId = seller.Id;

                tbShopName.Text = seller.ShopName ?? "";
                tbShopDescription.Text = seller.ShopDescription ?? "";
                tbContactInfo.Text = seller.ContactInfo ?? "";

                if (!string.IsNullOrEmpty(seller.LogoUrl))
                {
                    try
                    {
                        string relativePath = seller.LogoUrl;
                        string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath.TrimStart('/'));
                        if (System.IO.File.Exists(fullPath))
                        {
                            imgLogo.Source = new BitmapImage(new Uri(fullPath));
                            tbLogoFileName.Text = System.IO.Path.GetFileName(relativePath);
                            BtnClearLogo.Visibility = Visibility.Visible;
                            currentLogoPath = relativePath; 
                        }
                        else
                        {
                            imgLogo.Source = null;
                            tbLogoFileName.Text = "";
                            BtnClearLogo.Visibility = Visibility.Collapsed;
                            currentLogoPath = "";
                        }
                    }
                    catch (Exception ex)
                    {
                        imgLogo.Source = null;
                        tbLogoFileName.Text = "";
                        BtnClearLogo.Visibility = Visibility.Collapsed;
                        currentLogoPath = "";
                    }
                }
                else
                {
                    imgLogo.Source = null;
                    tbLogoFileName.Text = "";
                    BtnClearLogo.Visibility = Visibility.Collapsed;
                    currentLogoPath = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных продавца: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                NavigationService.GoBack();
            }
        }
        private void BtnSelectLogo_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Title = "Выберите логотип магазина";
            dialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Все файлы|*.*";
            if (dialog.ShowDialog() == true)
            {
                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string logosDir = System.IO.Path.Combine(appDir, "Images", "Logos");
                if (!Directory.Exists(logosDir))
                    Directory.CreateDirectory(logosDir);

                string ext = System.IO.Path.GetExtension(dialog.FileName);
                string newFileName = $"seller_{sellerId}_{DateTime.Now:yyyyMMddHHmmss}{ext}";
                string destPath = System.IO.Path.Combine(logosDir, newFileName);
                File.Copy(dialog.FileName, destPath, true);

                currentLogoPath = $"/Images/Logos/{newFileName}";

                imgLogo.Source = new BitmapImage(new Uri(destPath));
                tbLogoFileName.Text = newFileName;
                BtnClearLogo.Visibility = Visibility.Visible;
            }
        }
        private void BtnClearLogo_Click(object sender, RoutedEventArgs e)
        {
            currentLogoPath = "";
            imgLogo.Source = null;
            tbLogoFileName.Text = "";
            BtnClearLogo.Visibility = Visibility.Collapsed;
        }
        private void BtnSaveShopInfo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                seller.ShopName = tbShopName.Text.Trim();
                seller.ShopDescription = tbShopDescription.Text.Trim();
                seller.ContactInfo = tbContactInfo.Text.Trim();
                seller.LogoUrl = currentLogoPath;
                DBClass.connect.SaveChanges();
                tbShopMessage.Text = "Информация о магазине обновлена!";
                tbShopMessage.Foreground = new SolidColorBrush(Colors.Green);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void LoadStatistics()
        {
            try
            {
                var productIds = DBClass.connect.Products
                    .Where(p => p.SellerId == sellerId)
                    .Select(p => p.Id)
                    .ToList();

                var orderItems = DBClass.connect.OrderItems
                    .Where(oi => productIds.Contains(oi.ProductId))
                    .ToList();

                int totalOrders = orderItems.Select(oi => oi.OrderId).Distinct().Count();
                tbTotalOrders.Text = totalOrders.ToString();

                decimal totalRevenue = orderItems.Sum(oi => oi.PriceAtPurchase * oi.Quantity);
                tbTotalRevenue.Text = totalRevenue.ToString("C");

                var reviews = DBClass.connect.Reviews
                    .Where(r => productIds.Contains(r.ProductId))
                    .ToList();
                double avgRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
                tbAverageRating.Text = avgRating.ToString("0.0");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                var products = DBClass.connect.Products
                    .Where(p => p.SellerId == sellerId)
                    .Select(p => new ProductViewModel
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.Price,
                        Quantity = p.Quantity,
                        CategoryName = p.Categories.Name,
                        IsActive = p.IsActive
                    })
                    .ToList();
                lvProducts.ItemsSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}");
            }
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            var win = new ProductEditWindow(sellerId);
            if (win.ShowDialog() == true)
            {
                LoadProducts(); 
            }
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            int productId = (int)(sender as Button).Tag;
            var win = new ProductEditWindow(sellerId, productId);
            if (win.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void ToggleProductActive_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int productId = (int)(sender as Button).Tag;
                var product = DBClass.connect.Products.FirstOrDefault(p => p.Id == productId);
                if (product != null && product.SellerId == sellerId)
                {
                    product.IsActive = !product.IsActive;
                    DBClass.connect.SaveChanges();
                    LoadProducts(); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка изменения статуса товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LvProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
             if (lvProducts.SelectedItem != null)
            {
                dynamic selected = lvProducts.SelectedItem;
                int productId = selected.Id;
                var win = new ProductEditWindow(sellerId, productId);
                if (win.ShowDialog() == true) LoadProducts();
            }
        }

        private void LoadSellerOrders()
        {
            try
            {
                var orderItemsData = DBClass.connect.OrderItems
                    .Where(oi => oi.SellerId == sellerId)
                    .Select(oi => new
                    {
                        oi.Id,
                        oi.OrderId,
                        ProductName = oi.Products.Name,
                        oi.Quantity,
                        oi.PriceAtPurchase,
                        oi.Status
                    })
                    .ToList(); 

                var orderItems = orderItemsData.Select(oi => new SellerOrderViewModel
                {
                    Id = oi.Id,
                    OrderId = oi.OrderId,
                    ProductName = oi.ProductName,
                    Quantity = oi.Quantity,
                    PriceAtPurchase = oi.PriceAtPurchase,
                    Status = oi.Status,
                    StatusColor = GetStatusColor(oi.Status)
                }).ToList();

                lvSellerOrders.ItemsSource = orderItems;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}"); }
        }

        private SolidColorBrush GetStatusColor(string status)
        {
            switch (status)
            {
                case "delivered": return new SolidColorBrush(Colors.Green);
                case "shipped": return new SolidColorBrush(Colors.Blue);
                case "confirmed": return new SolidColorBrush(Colors.Orange);
                default: return new SolidColorBrush(Colors.Gray);
            }
        }

        private void LvSellerOrders_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void ViewOrderDetails_Click(object sender, RoutedEventArgs e)
        {
            int orderItemId = (int)(sender as Button).Tag;
            var win = new OrderDetailsSellerWindow(orderItemId);
            win.ShowDialog();
        }

        private void ChangeOrderStatus_Click(object sender, RoutedEventArgs e)
        {
            int orderItemId = (int)(sender as Button).Tag;
            var win = new ChangeOrderStatusWindow(orderItemId);
            if (win.ShowDialog() == true)
                LoadSellerOrders();
        }

        private void LoadUnansweredQuestions()
        {
            try
            {
                var productIds = DBClass.connect.Products.Where(p => p.SellerId == sellerId).Select(p => p.Id).ToList();
                var questions = DBClass.connect.Questions
                    .Where(q => productIds.Contains(q.ProductId) && !q.QuestionAnswers.Any())
                    .Select(q => new UnansweredQuestionViewModel
                    {
                        Id = q.Id,
                        ProductName = q.Products.Name,
                        QuestionText = q.QuestionText,
                        BuyerName = q.Users.FullName,
                        CreatedAt = q.CreatedAt
                    }).ToList();
                lvUnansweredQuestions.ItemsSource = questions;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки вопросов: {ex.Message}"); }
        }

        private void AnswerQuestion_Click(object sender, RoutedEventArgs e)
        {
            int questionId = (int)(sender as Button).Tag;
            var win = new AnswerQuestionWindow(questionId, sellerId);
            if (win.ShowDialog() == true)
                LoadUnansweredQuestions();
        }

        private void LoadUnansweredReviews()
        {
            try
            {
                var productIds = DBClass.connect.Products.Where(p => p.SellerId == sellerId).Select(p => p.Id).ToList();
                var reviews = DBClass.connect.Reviews
                    .Where(r => productIds.Contains(r.ProductId) && !r.ReviewAnswers.Any())
                    .Select(r => new UnansweredReviewViewModel
                    {
                        Id = r.Id,
                        ProductName = r.Products.Name,
                        Rating = r.Rating,
                        Comment = r.Comment,
                        BuyerName = r.Users.FullName,
                        CreatedAt = r.CreatedAt
                    }).ToList();
                lvUnansweredReviews.ItemsSource = reviews;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки отзывов: {ex.Message}"); }
        }

        private void AnswerReview_Click(object sender, RoutedEventArgs e)
        {
            int reviewId = (int)(sender as Button).Tag;
            var win = new AnswerReviewWindow(reviewId, sellerId);
            if (win.ShowDialog() == true)
                LoadUnansweredReviews();
        }
    }

    public class SellerOrderViewModel
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtPurchase { get; set; }
        public string Status { get; set; }
        public SolidColorBrush StatusColor { get; set; }
    }

    public class UnansweredQuestionViewModel
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public string QuestionText { get; set; }
        public string BuyerName { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class UnansweredReviewViewModel
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public string BuyerName { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string CategoryName { get; set; }
        public bool? IsActive { get; set; }
    }
}
