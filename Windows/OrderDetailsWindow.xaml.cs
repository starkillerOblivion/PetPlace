using PetPlace.DB;
using PetPlace.Pages;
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

namespace PetPlace.Windows
{
    /// <summary>
    /// Логика взаимодействия для OrderDetailsWindow.xaml
    /// </summary>
    public partial class OrderDetailsWindow : Window
    {
        private int orderId;
        public OrderDetailsWindow(int orderId)
        {
            InitializeComponent();
            this.orderId = orderId;
            Owner = Application.Current.MainWindow;
            LoadOrderDetails();
        }
        private void LoadOrderDetails()
        {
            try
            {
                var order = DBClass.connect.Orders.First(o => o.Id == orderId);
                tbOrderInfo.Text = $"Заказ №{order.Id} от {order.OrderDate:dd.MM.yyyy HH:mm} | Сумма: {order.TotalAmount:F2} ₽";

                var items = DBClass.connect.OrderItems.Where(oi => oi.OrderId == orderId).ToList();
                var itemsWithReviewFlag = items.Select(i => new
                {
                    i.Id,
                    Products = i.Products,
                    i.Quantity,
                    i.PriceAtPurchase,
                    Total = i.PriceAtPurchase * i.Quantity,
                    Status = i.Status,
                    StatusText = GetStatusText(i.Status),
                    StatusColor = GetStatusColor(i.Status),
                    CanReview = i.Status == "delivered" && !DBClass.connect.Reviews.Any(r => r.OrderItemId == i.Id)
                }).ToList();

                lvItems.ItemsSource = itemsWithReviewFlag;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private string GetStatusText(string status)
        {
            if (status == "pending") return "Ожидает";
            if (status == "confirmed") return "Подтверждён";
            if (status == "shipped") return "Отправлен";
            if (status == "delivered") return "Доставлен";
            return status ?? "Неизвестно";
        }

        private SolidColorBrush GetStatusColor(string status)
        {
            if (status == "delivered") return new SolidColorBrush(Colors.Green);
            if (status == "shipped") return new SolidColorBrush(Colors.Blue);
            if (status == "confirmed") return new SolidColorBrush(Colors.Orange);
            return new SolidColorBrush(Colors.Gray);
        }
        private void LeaveReview_Click(object sender, RoutedEventArgs e)
        {
            int orderItemId = (int)(sender as Button).Tag;
            var reviewWindow = new LeaveReviewWindow(orderItemId);
            reviewWindow.Owner = this;
            if (reviewWindow.ShowDialog() == true)
            {
                LoadOrderDetails();
            }
        }
    }
}
