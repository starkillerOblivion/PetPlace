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
    /// Логика взаимодействия для ChangeOrderStatusWindow.xaml
    /// </summary>
    public partial class ChangeOrderStatusWindow : Window
    {
        private int orderItemId;
        public ChangeOrderStatusWindow(int orderItemId)
        {
            InitializeComponent();
            this.orderItemId = orderItemId;
            Owner = Application.Current.MainWindow;
            LoadCurrentStatus();
        }

        private void LoadCurrentStatus()
        {
            var orderItem = DBClass.connect.OrderItems.First(oi => oi.Id == orderItemId);
            tbCurrentStatus.Text = orderItem.Status;
            if (orderItem.Status == "pending") cmbNewStatus.SelectedIndex = 0;
            else if (orderItem.Status == "confirmed") cmbNewStatus.SelectedIndex = 1;
            else if (orderItem.Status == "shipped") cmbNewStatus.SelectedIndex = 2;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var orderItem = DBClass.connect.OrderItems.First(oi => oi.Id == orderItemId);
                string newStatus = (cmbNewStatus.SelectedItem as ComboBoxItem).Content.ToString();
                orderItem.Status = newStatus;
                var log = new OrderItemStatusLog
                {
                    OrderItemId = orderItemId,
                    Status = newStatus,
                    ChangedAt = DateTime.Now
                };
                DBClass.connect.OrderItemStatusLog.Add(log);
                DBClass.connect.SaveChanges();
                DialogResult = true;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }
        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
