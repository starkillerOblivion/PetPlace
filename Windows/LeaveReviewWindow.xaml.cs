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
    /// Логика взаимодействия для LeaveReviewWindow.xaml
    /// </summary>
    public partial class LeaveReviewWindow : Window
    {
        private int orderItemId;
        public LeaveReviewWindow(int orderItemId)
        {
            InitializeComponent();
            this.orderItemId = orderItemId;
            Owner = Application.Current.MainWindow;
        }
        private void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var orderItem = DBClass.connect.OrderItems.First(oi => oi.Id == orderItemId);
                int rating = cbRating.SelectedIndex + 1;
                var review = new Reviews
                {
                    ProductId = orderItem.ProductId,
                    UserId = MainWindow.CurrentUserId,
                    OrderItemId = orderItemId,
                    Rating = rating,
                    Comment = tbComment.Text,
                    CreatedAt = DateTime.Now
                };
                DBClass.connect.Reviews.Add(review);
                DBClass.connect.SaveChanges();
                MessageBox.Show("Спасибо за отзыв!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }
        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
