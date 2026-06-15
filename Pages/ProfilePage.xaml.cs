using PetPlace.DB;
using PetPlace.Windows;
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
    /// Логика взаимодействия для ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : Page
    {
        private Users currentUser;

        public ProfilePage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (MainWindow.CurrentUserId == -1)
            {
                MessageBox.Show("Войдите в аккаунт.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                NavigationService.Navigate(new LoginPage());
                return;
            }
            LoadProfile();
            LoadAddresses();
            LoadOrders();
            LoadFavorites();
            LoadNotifications();
            LoadQuestions();
        }

        private void LoadProfile()
        {
            try
            {
                currentUser = DBClass.connect.Users.First(u => u.Id == MainWindow.CurrentUserId);
                tbFullName.Text = currentUser.FullName;
                tbPhone.Text = currentUser.Phone;
                tbEmail.Text = currentUser.Email;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки профиля: {ex.Message}"); }
        }

        private void BtnSaveProfile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                currentUser.FullName = tbFullName.Text;
                currentUser.Phone = tbPhone.Text;
                currentUser.Email = string.IsNullOrWhiteSpace(tbEmail.Text) ? null : tbEmail.Text;
                DBClass.connect.SaveChanges();
                tbProfileMessage.Text = "Данные обновлены!";
                tbProfileMessage.Foreground = new SolidColorBrush(Colors.Green);
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка сохранения: {ex.Message}"); }
        }

        private void BtnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            new ChangePasswordWindow().ShowDialog();
        }

        private void LoadAddresses()
        {
            try
            {
                lvAddresses.ItemsSource = DBClass.connect.Addresses.Where(a => a.UserId == MainWindow.CurrentUserId).ToList();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки адресов: {ex.Message}"); }
        }

        private void BtnAddAddress_Click(object sender, RoutedEventArgs e)
        {
            var win = new AddAddressWindow();
            win.ShowDialog();
            LoadAddresses();
        }

        private void EditAddress_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)(sender as Button).Tag;
            var win = new EditAddressWindow(id);
            win.ShowDialog();
            LoadAddresses();
        }

        private void DeleteAddress_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)(sender as Button).Tag;

            bool hasOrders = DBClass.connect.Orders.Any(o => o.AddressId == id);
            if (hasOrders)
            {
                MessageBox.Show("Невозможно удалить адрес, так как он используется в оформленных заказах.",
                                "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Удалить адрес?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var addr = DBClass.connect.Addresses.First(a => a.Id == id);
                    DBClass.connect.Addresses.Remove(addr);
                    DBClass.connect.SaveChanges();
                    LoadAddresses();
                }
                catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
            }
        }

        private void SetDefaultAddress_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)(sender as Button).Tag;
            try
            {
                var userAddrs = DBClass.connect.Addresses.Where(a => a.UserId == MainWindow.CurrentUserId);
                foreach (var a in userAddrs) a.IsDefault = false;
                var newDefault = DBClass.connect.Addresses.First(a => a.Id == id);
                newDefault.IsDefault = true;
                DBClass.connect.SaveChanges();
                LoadAddresses();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void LoadOrders()
        {
            try
            {
                var orders = DBClass.connect.Orders.Where(o => o.UserId == MainWindow.CurrentUserId).OrderByDescending(o => o.OrderDate).ToList();
                var orderViewModels = orders.Select(o => new
                {
                    o.Id,
                    o.OrderDate,
                    o.TotalAmount,
                    StatusText = GetOrderStatusText(o.Id),
                    StatusColor = GetOrderStatusColor(o.Id)
                }).ToList();
                lvOrders.ItemsSource = orderViewModels;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}"); }
        }

        private string GetOrderStatusText(int orderId)
        {
            var items = DBClass.connect.OrderItems.Where(oi => oi.OrderId == orderId).ToList();
            if (!items.Any()) return "Нет товаров";
            if (items.All(i => i.Status == "delivered")) return "Доставлен";
            if (items.All(i => i.Status == "shipped")) return "Отправлен";
            if (items.All(i => i.Status == "confirmed")) return "Подтвержден";
            if (items.Any(i => i.Status == "pending")) return "Ожидает обработки";
            return "В обработке";
        }

        private SolidColorBrush GetOrderStatusColor(int orderId)
        {
            string status = GetOrderStatusText(orderId);
            if (status == "Доставлен") return new SolidColorBrush(Colors.Green);
            if (status == "Отправлен") return new SolidColorBrush(Colors.Blue);
            if (status == "Подтвержден") return new SolidColorBrush(Colors.Orange);
            return new SolidColorBrush(Colors.Gray);
        }

        private void ViewOrderDetails_Click(object sender, RoutedEventArgs e)
        {
            int orderId = (int)(sender as Button).Tag;
            new OrderDetailsWindow(orderId).ShowDialog();
            LoadOrders();
        }

        private void LoadFavorites()
        {
            try
            {
                lvFavorites.ItemsSource = DBClass.connect.Favorites.Where(f => f.UserId == MainWindow.CurrentUserId).ToList();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки избранного: {ex.Message}"); }
        }

        private void LvFavorites_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvFavorites.SelectedItem is Favorites fav)
                NavigationService.Navigate(new ProductDetailPage(fav.ProductId));
        }

        private void RemoveFromFavorites_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)(sender as Button).Tag;
            try
            {
                var fav = DBClass.connect.Favorites.First(f => f.Id == id);
                DBClass.connect.Favorites.Remove(fav);
                DBClass.connect.SaveChanges();
                LoadFavorites();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void LoadNotifications()
        {
            try
            {
                lvNotifications.ItemsSource = DBClass.connect.Notifications.Where(n => n.UserId == MainWindow.CurrentUserId).OrderByDescending(n => n.CreatedAt).ToList();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки уведомлений: {ex.Message}"); }
        }

        private void MarkNotificationRead_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)(sender as Button).Tag;
            try
            {
                var notif = DBClass.connect.Notifications.First(n => n.Id == id);
                notif.IsRead = true;
                DBClass.connect.SaveChanges();
                LoadNotifications();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void LoadQuestions()
        {
            try
            {
                lvQuestions.ItemsSource = DBClass.connect.Questions.Where(q => q.UserId == MainWindow.CurrentUserId).OrderByDescending(q => q.CreatedAt).ToList();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки вопросов: {ex.Message}"); }
        }
    }
}
