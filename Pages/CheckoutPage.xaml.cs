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
using PetPlace.Windows;

namespace PetPlace.Pages
{
    /// <summary>
    /// Логика взаимодействия для CheckoutPage.xaml
    /// </summary>
    public partial class CheckoutPage : Page
    {
        private List<Cart> cartItems;           // поле класса – корзина
        private List<CartItemViewModel> orderItems;
        private decimal totalAmount;
        private int selectedAddressId = -1;

        public CheckoutPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCheckoutData();
        }

        private void LoadCheckoutData()
        {
            try
            {
                if (MainWindow.CurrentUserId == -1)
                {
                    MessageBox.Show("Войдите в аккаунт для оформления заказа.", "Требуется авторизация",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.Navigate(new LoginPage());
                    return;
                }

                // Загружаем корзину из БД в поле класса
                cartItems = DBClass.connect.Cart
                    .Where(c => c.UserId == MainWindow.CurrentUserId)
                    .ToList();

                if (cartItems.Count == 0)
                {
                    MessageBox.Show("Корзина пуста. Добавьте товары перед оформлением.", "Корзина пуста",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    NavigationService.GoBack();
                    return;
                }

                // Формируем список для отображения
                orderItems = cartItems.Select(c => new CartItemViewModel
                {
                    Id = c.Id,
                    ProductId = c.ProductId,
                    ProductName = c.Products.Name,
                    Price = c.Products.Price,
                    Quantity = c.Quantity,
                    Total = c.Products.Price * c.Quantity
                }).ToList();

                lvOrderItems.ItemsSource = orderItems;

                totalAmount = orderItems.Sum(i => i.Total);
                tbTotal.Text = totalAmount.ToString("F2") + " ₽";

                // Загружаем адреса
                var addresses = DBClass.connect.Addresses.Where(a => a.UserId == MainWindow.CurrentUserId).ToList();
                cmbAddresses.ItemsSource = addresses;
                if (addresses.Any())
                {
                    var defaultAddr = addresses.FirstOrDefault(a => a.IsDefault == true);
                    if (defaultAddr != null)
                        cmbAddresses.SelectedItem = defaultAddr;
                    else
                        cmbAddresses.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CmbAddresses_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbAddresses.SelectedItem is Addresses addr)
                selectedAddressId = addr.Id;
            else
                selectedAddressId = -1;
            tbAddressError.Text = "";
        }

        private void BtnAddAddress_Click(object sender, RoutedEventArgs e)
        {
            var win = new AddAddressWindow();
            win.ShowDialog();
            // Обновляем список адресов
            var addresses = DBClass.connect.Addresses.Where(a => a.UserId == MainWindow.CurrentUserId).ToList();
            cmbAddresses.ItemsSource = addresses;
            if (addresses.Any())
                cmbAddresses.SelectedIndex = addresses.Count - 1;
        }

        private void BtnConfirmOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка выбора адреса
                if (selectedAddressId == -1 || cmbAddresses.SelectedItem == null)
                {
                    tbAddressError.Text = "Пожалуйста, выберите адрес доставки.";
                    return;
                }

                // Если корзина не загружена или пуста – загружаем заново
                if (cartItems == null || cartItems.Count == 0)
                {
                    LoadCheckoutData();
                    if (cartItems == null || cartItems.Count == 0)
                    {
                        MessageBox.Show("Корзина пуста. Добавьте товары перед оформлением.", "Корзина пуста",
                                        MessageBoxButton.OK, MessageBoxImage.Warning);
                        NavigationService.GoBack();
                        return;
                    }
                }

                // Проверка наличия товаров на складе (актуальные остатки)
                foreach (var cartItem in cartItems)
                {
                    var product = DBClass.connect.Products.FirstOrDefault(p => p.Id == cartItem.ProductId);
                    if (product == null)
                    {
                        MessageBox.Show($"Товар с ID {cartItem.ProductId} не найден.", "Ошибка",
                                        MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    if (product.Quantity < cartItem.Quantity)
                    {
                        MessageBox.Show($"Недостаточно товара \"{product.Name}\" на складе. Доступно: {product.Quantity} шт.",
                                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                string paymentMethod = rbCard.IsChecked == true ? "card" : "cash";

                // Создание заказа
                var order = new Orders
                {
                    UserId = MainWindow.CurrentUserId,
                    AddressId = selectedAddressId,
                    OrderDate = DateTime.Now,
                    TotalAmount = totalAmount,
                    PaymentMethod = paymentMethod,
                    PaymentStatus = "paid"
                };
                DBClass.connect.Orders.Add(order);
                DBClass.connect.SaveChanges();

                // Добавление позиций заказа и списание остатков
                foreach (var cartItem in cartItems)
                {
                    var product = DBClass.connect.Products.First(p => p.Id == cartItem.ProductId);

                    var orderItem = new OrderItems
                    {
                        OrderId = order.Id,
                        ProductId = cartItem.ProductId,
                        SellerId = product.SellerId,
                        Quantity = cartItem.Quantity,
                        PriceAtPurchase = product.Price,
                        Status = "pending"
                    };
                    DBClass.connect.OrderItems.Add(orderItem);
                    DBClass.connect.SaveChanges(); // чтобы получить Id для лога

                    var statusLog = new OrderItemStatusLog
                    {
                        OrderItemId = orderItem.Id,
                        Status = "pending",
                        ChangedAt = DateTime.Now
                    };
                    DBClass.connect.OrderItemStatusLog.Add(statusLog);

                    product.Quantity -= cartItem.Quantity;
                }

                // Удаление товаров из корзины
                foreach (var cartItem in cartItems)
                {
                    DBClass.connect.Cart.Remove(cartItem);
                }
                DBClass.connect.SaveChanges();

                // Уведомление
                var notification = new Notifications
                {
                    UserId = MainWindow.CurrentUserId,
                    Title = "Заказ оформлен",
                    Message = $"Ваш заказ №{order.Id} успешно оформлен. Ожидайте подтверждения.",
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };
                DBClass.connect.Notifications.Add(notification);
                DBClass.connect.SaveChanges();

                MessageBox.Show($"Заказ №{order.Id} успешно оформлен! Спасибо за покупку.", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new CatalogPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }



    //public class CartItemViewModel
    //{
    //    public int Id { get; set; }
    //    public int ProductId { get; set; }
    //    public string ProductName { get; set; }
    //    public decimal Price { get; set; }
    //    public int Quantity { get; set; }
    //    public decimal Total { get; set; }
    //}
}
