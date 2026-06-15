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
    /// Логика взаимодействия для OrderDetailsSellerWindow.xaml
    /// </summary>
    public partial class OrderDetailsSellerWindow : Window
    {
        public OrderDetailsSellerWindow(int orderItemId)
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
            LoadData(orderItemId);
        }

        private void LoadData(int orderItemId)
        {
            try
            {
                var orderItem = DBClass.connect.OrderItems.FirstOrDefault(oi => oi.Id == orderItemId);
                if (orderItem == null) return;

                var order = DBClass.connect.Orders.FirstOrDefault(o => o.Id == orderItem.OrderId);
                var user = DBClass.connect.Users.FirstOrDefault(u => u.Id == order.UserId);
                var address = DBClass.connect.Addresses.FirstOrDefault(a => a.Id == order.AddressId);

                tbOrderHeader.Text = $"Заказ №{order.Id} от {order.OrderDate:dd.MM.yyyy HH:mm}";
                tbBuyer.Text = $"{user.FullName} (тел: {user.Phone}, email: {user.Email})";
                tbAddress.Text = address?.FullAddress ?? "Адрес не указан";

                var items = DBClass.connect.OrderItems.Where(oi => oi.OrderId == order.Id)
                    .Select(oi => new { ProductName = oi.Products.Name, oi.Quantity, Price = oi.PriceAtPurchase }).ToList();
                lvOrderItems.ItemsSource = items;

                var logs = DBClass.connect.OrderItemStatusLog.Where(l => l.OrderItemId == orderItem.Id)
                    .OrderBy(l => l.ChangedAt)
                    .Select(l => new { l.Status, l.ChangedAt }).ToList();
                lvStatusLog.ItemsSource = logs;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
