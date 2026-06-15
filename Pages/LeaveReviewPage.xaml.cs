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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PetPlace.Pages
{
    /// <summary>
    /// Логика взаимодействия для LeaveReviewPage.xaml
    /// </summary>
    public partial class LeaveReviewPage : Page
    {
        private int orderItemId;
        private int productId;
        private string productName;

        public LeaveReviewPage(int orderItemId)
        {
            InitializeComponent();
            this.orderItemId = orderItemId;
            LoadOrderItemData();
        }

        private void LoadOrderItemData()
        {
            try
            {
                var orderItem = DBClass.connect.OrderItems.FirstOrDefault(oi => oi.Id == orderItemId);
                if (orderItem == null)
                {
                    MessageBox.Show("Заказ не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    NavigationService.GoBack();
                    return;
                }

                var order = DBClass.connect.Orders.FirstOrDefault(o => o.Id == orderItem.OrderId);
                if (order == null || order.UserId != MainWindow.CurrentUserId)
                {
                    MessageBox.Show("У вас нет прав на оставление отзыва для этого товара.", "Доступ запрещён",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    NavigationService.GoBack();
                    return;
                }

                if (orderItem.Status != "delivered")
                {
                    MessageBox.Show("Оставить отзыв можно только после получения товара (статус 'Доставлен').",
                                    "Недоступно", MessageBoxButton.OK, MessageBoxImage.Warning);
                    NavigationService.GoBack();
                    return;
                }

                var existingReview = DBClass.connect.Reviews.FirstOrDefault(r => r.OrderItemId == orderItemId);
                if (existingReview != null)
                {
                    MessageBox.Show("Вы уже оставили отзыв на этот товар.", "Информация",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.GoBack();
                    return;
                }

                productId = orderItem.ProductId;
                var product = DBClass.connect.Products.First(p => p.Id == productId);
                productName = product.Name;
                tbProductName.Text = $"Товар: {productName}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                NavigationService.GoBack();
            }
        }

        private void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tbComment.Text))
                {
                    tbError.Text = "Напишите комментарий к отзыву.";
                    return;
                }

                int rating = cbRating.SelectedIndex + 1;

                var review = new Reviews
                {
                    ProductId = productId,
                    UserId = MainWindow.CurrentUserId,
                    OrderItemId = orderItemId,
                    Rating = rating,
                    Comment = tbComment.Text.Trim(),
                    CreatedAt = DateTime.Now
                };

                DBClass.connect.Reviews.Add(review);
                DBClass.connect.SaveChanges();

                MessageBox.Show("Спасибо за ваш отзыв! Он поможет другим покупателям.",
                                "Отзыв сохранён", MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.Navigate(new ProfilePage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении отзыва: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
