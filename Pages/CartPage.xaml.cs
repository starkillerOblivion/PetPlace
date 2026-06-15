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
    /// Логика взаимодействия для CartPage.xaml
    /// </summary>
    public partial class CartPage : Page
    {
        private List<CartItemViewModel> cartItems;

        public CartPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCart();
        }

        private void LoadCart()
        {
            try
            {
                if (MainWindow.CurrentUserId == -1)
                {
                    MessageBox.Show("Войдите в аккаунт, чтобы просмотреть корзину.", "Требуется авторизация",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.Navigate(new LoginPage());
                    return;
                }

                var cartFromDb = DBClass.connect.Cart.Where(c => c.UserId == MainWindow.CurrentUserId).ToList();
                cartItems = cartFromDb.Select(c => new CartItemViewModel
                {
                    Id = c.Id,
                    ProductId = c.ProductId,
                    ProductName = c.Products.Name,
                    Price = c.Products.Price,
                    Quantity = c.Quantity,
                    Total = c.Products.Price * c.Quantity,
                    MainImageUrl = GetMainImageUrl(c.ProductId)
                }).ToList();

                RenderCartItems();
                UpdateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки корзины: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetMainImageUrl(int productId)
        {
            var mainImg = DBClass.connect.ProductImages.FirstOrDefault(img => img.ProductId == productId && img.IsMain == true);
            return mainImg?.ImageUrl ?? "/Images/no-image.png";
        }

        private void RenderCartItems()
        {
            wpCart.Children.Clear();

            if (!cartItems.Any())
            {
                tbEmpty.Visibility = Visibility.Visible;
                return;
            }

            tbEmpty.Visibility = Visibility.Collapsed;

            foreach (var item in cartItems)
            {
                var card = CreateCartCard(item);
                wpCart.Children.Add(card);
            }
        }

        private Border CreateCartCard(CartItemViewModel item)
        {
            var border = new Border
            {
                Style = (Style)FindResource("CartCardStyle"),
                Tag = item.Id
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
                Source = LoadImage(item.MainImageUrl),
                Stretch = Stretch.Uniform,
                Margin = new Thickness(8)
            };
            imgBorder.Child = image;

            var nameText = new TextBlock
            {
                Text = item.ProductName,
                FontWeight = FontWeights.Bold,
                FontSize = 15,
                Foreground = (Brush)Application.Current.Resources["PrimaryDarkBrush"],
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 8)
            };

            var priceText = new TextBlock
            {
                Text = $"Цена: {item.Price:F2} ₽",
                FontSize = 13,
                Foreground = (Brush)Application.Current.Resources["TextSecondaryBrush"],
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 8)
            };

            var quantityPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 8)
            };
            var btnMinus = new Button
            {
                Style = (Style)FindResource("QuantityButtonStyle"),
                Content = "−",
                Tag = item.Id
            };
            btnMinus.Click += DecreaseQuantity_Click;
            var tbQuantity = new TextBlock
            {
                Text = item.Quantity.ToString(),
                Width = 40,
                TextAlignment = TextAlignment.Center,
                FontSize = 15,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            };
            var btnPlus = new Button
            {
                Style = (Style)FindResource("QuantityButtonStyle"),
                Content = "+",
                Tag = item.Id
            };
            btnPlus.Click += IncreaseQuantity_Click;
            quantityPanel.Children.Add(btnMinus);
            quantityPanel.Children.Add(tbQuantity);
            quantityPanel.Children.Add(btnPlus);

            var totalText = new TextBlock
            {
                Text = $"Сумма: {item.Total:F2} ₽",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = (Brush)Application.Current.Resources["PrimaryBrush"],
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 8)
            };

            var removeBtn = new Button
            {
                Style = (Style)FindResource("RemoveButtonStyle"),
                Content = "✖",
                HorizontalAlignment = HorizontalAlignment.Center,
                Tag = item.Id
            };
            removeBtn.Click += RemoveItem_Click;

            stack.Children.Add(imgBorder);
            stack.Children.Add(nameText);
            stack.Children.Add(priceText);
            stack.Children.Add(quantityPanel);
            stack.Children.Add(totalText);
            stack.Children.Add(removeBtn);

            border.Child = stack;
            return border;
        }

        private BitmapImage LoadImage(string url)
        {
            try
            {
                if (string.IsNullOrEmpty(url)) return new BitmapImage(new Uri("/Images/no-image.png", UriKind.Relative));
                return new BitmapImage(new Uri(url, UriKind.RelativeOrAbsolute));
            }
            catch
            {
                return new BitmapImage(new Uri("/Images/no-image.png", UriKind.Relative));
            }
        }

        private void UpdateTotal()
        {
            decimal total = cartItems.Sum(item => item.Total);
            tbTotal.Text = $"{total:F2} ₽";
        }

        private void UpdateQuantityUI()
        {
            RenderCartItems();
            UpdateTotal();
        }

        private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int cartId = (int)(sender as Button).Tag;
                var cartItem = cartItems.FirstOrDefault(ci => ci.Id == cartId);
                if (cartItem != null)
                {
                    cartItem.Quantity++;
                    cartItem.Total = cartItem.Price * cartItem.Quantity;
                    var dbItem = DBClass.connect.Cart.First(c => c.Id == cartId);
                    dbItem.Quantity = cartItem.Quantity;
                    DBClass.connect.SaveChanges();
                    UpdateQuantityUI();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int cartId = (int)(sender as Button).Tag;
                var cartItem = cartItems.FirstOrDefault(ci => ci.Id == cartId);
                if (cartItem != null && cartItem.Quantity > 1)
                {
                    cartItem.Quantity--;
                    cartItem.Total = cartItem.Price * cartItem.Quantity;
                    var dbItem = DBClass.connect.Cart.First(c => c.Id == cartId);
                    dbItem.Quantity = cartItem.Quantity;
                    DBClass.connect.SaveChanges();
                    UpdateQuantityUI();
                }
                else if (cartItem != null && cartItem.Quantity == 1)
                {
                    RemoveCartItem(cartId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            int cartId = (int)(sender as Button).Tag;
            RemoveCartItem(cartId);
        }

        private void RemoveCartItem(int cartId)
        {
            try
            {
                var item = cartItems.FirstOrDefault(ci => ci.Id == cartId);
                if (item != null)
                {
                    cartItems.Remove(item);
                    var dbItem = DBClass.connect.Cart.First(c => c.Id == cartId);
                    DBClass.connect.Cart.Remove(dbItem);
                    DBClass.connect.SaveChanges();
                    UpdateQuantityUI();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }

        private void BtnCheckout_Click(object sender, RoutedEventArgs e)
        {
            if (!cartItems.Any())
            {
                MessageBox.Show("Корзина пуста.", "Оформление заказа", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            NavigationService.Navigate(new CheckoutPage());
        }
    }

    public class CartItemViewModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
        public string MainImageUrl { get; set; }
    }
}