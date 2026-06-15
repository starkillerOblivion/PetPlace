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
    /// Логика взаимодействия для FavoritesPage.xaml
    /// </summary>
    public partial class FavoritesPage : Page
    {
        public FavoritesPage()
        {
            InitializeComponent();
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadFavorites();
        }

        private void LoadFavorites()
        {
            try
            {
                if (MainWindow.CurrentUserId == -1)
                {
                    MessageBox.Show("Войдите в аккаунт, чтобы просмотреть избранное.", "Требуется авторизация",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.Navigate(new LoginPage());
                    return;
                }

                var favorites = DBClass.connect.Favorites
                    .Where(f => f.UserId == MainWindow.CurrentUserId)
                    .Select(f => new
                    {
                        f.Id,
                        f.ProductId,
                        f.Products.Name,
                        f.Products.Price,
                        f.Products.Description,
                        f.AddedAt,
                        MainImageUrl = f.Products.ProductImages.FirstOrDefault(img => img.IsMain == true).ImageUrl ?? "/Images/no-image.png"
                    })
                    .ToList();

                wpFavorites.Children.Clear();

                if (!favorites.Any())
                {
                    tbEmpty.Visibility = Visibility.Visible;
                    return;
                }

                tbEmpty.Visibility = Visibility.Collapsed;

                foreach (var fav in favorites)
                {
                    var card = CreateProductCard(fav);
                    wpFavorites.Children.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки избранного: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private Border CreateProductCard(dynamic fav)
        {
            var border = new Border
            {
                Style = (Style)FindResource("ProductCardStyle"),
                Tag = fav.ProductId,
                Cursor = System.Windows.Input.Cursors.Hand
            };

            var stack = new StackPanel();

            var removeBtn = new Button
            {
                Style = (Style)FindResource("RemoveButtonStyle"),
                Content = "✖",
                HorizontalAlignment = HorizontalAlignment.Right,
                Tag = fav.Id
            };
            removeBtn.Click += RemoveFavorite_Click;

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
                Source = LoadImage(fav.MainImageUrl),
                Stretch = Stretch.Uniform,
                Margin = new Thickness(8)
            };
            imgBorder.Child = image;

            var nameText = new TextBlock
            {
                Text = fav.Name,
                FontWeight = FontWeights.Bold,
                FontSize = 16,
                Foreground = (Brush)FindResource("PrimaryDarkBrush"),
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 8)
            };

            var priceBorder = new Border
            {
                Background = (Brush)FindResource("PrimaryBrush"),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(8, 4, 8, 4),
                Margin = new Thickness(0, 10, 0, 10)
            };
            var priceText = new TextBlock
            {
                Text = fav.Price.ToString("C"),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                FontSize = 16,
                TextAlignment = TextAlignment.Center
            };
            priceBorder.Child = priceText;

            stack.Children.Add(removeBtn);
            stack.Children.Add(imgBorder);
            stack.Children.Add(nameText);
            stack.Children.Add(priceBorder);

            border.Child = stack;
            border.MouseLeftButtonUp += (s, e) => NavigationService.Navigate(new ProductDetailPage(fav.ProductId));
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

        private void RemoveFavorite_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int favoriteId = (int)(sender as Button).Tag;
                var fav = DBClass.connect.Favorites.FirstOrDefault(f => f.Id == favoriteId);
                if (fav != null)
                {
                    DBClass.connect.Favorites.Remove(fav);
                    DBClass.connect.SaveChanges();
                    LoadFavorites(); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
