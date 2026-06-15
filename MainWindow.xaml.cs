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

namespace PetPlace
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static int CurrentUserId { get; set; } = -1;
        public static string CurrentUserRole { get; set; } = "";
        public static List<int> CompareProducts = new List<int>();

        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());
            MainFrame.Navigated += MainFrame_Navigated; 
            UpdateMenuVisibility();
        }
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            bool isLoginPage = e.Content is LoginPage;

            MenuMain.IsEnabled = !isLoginPage;
            MenuCatalog.IsEnabled = !isLoginPage;
            menuCompare.IsEnabled = !isLoginPage;
            menuCart.IsEnabled = !isLoginPage;
            menuFavorites.IsEnabled = !isLoginPage;
            menuProfile.IsEnabled = !isLoginPage;
            menuSellerDashboard.IsEnabled = !isLoginPage && CurrentUserRole == "seller";
            MenuAbout.IsEnabled = !isLoginPage;
            menuLogout.IsEnabled = !isLoginPage;

            menuLogin.IsEnabled = true;

        }
        public void UpdateMenuVisibility()
        {
            bool isLoggedIn = CurrentUserId != -1;
            menuCart.Visibility = isLoggedIn ? Visibility.Visible : Visibility.Collapsed;
            menuFavorites.Visibility = isLoggedIn ? Visibility.Visible : Visibility.Collapsed;
            menuProfile.Visibility = isLoggedIn ? Visibility.Visible : Visibility.Collapsed;
            menuSellerDashboard.Visibility = (isLoggedIn && CurrentUserRole == "seller") ? Visibility.Visible : Visibility.Collapsed;
            menuLogin.Visibility = !isLoggedIn ? Visibility.Visible : Visibility.Collapsed;
            menuLogout.Visibility = isLoggedIn ? Visibility.Visible : Visibility.Collapsed;

            MenuMain.Visibility = Visibility.Visible;
            MenuCatalog.Visibility = Visibility.Visible;
            menuCompare.Visibility = Visibility.Visible;
            MenuAbout.Visibility = Visibility.Visible;
        }

        private void MenuMain_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new CatalogPage());
        private void MenuCatalog_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new CatalogPage());
        private void MenuCart_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new CartPage());
        private void MenuFavorites_Click(object sender, RoutedEventArgs e) 
        {
            MainFrame.Navigate(new FavoritesPage());
        }

        private void MenuProfile_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new ProfilePage());
        private void MenuSellerDashboard_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new SellerDashboardPage());
        private void MenuAbout_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new AboutPage());
        private void MenuLogin_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new LoginPage());
        private void MenuLogout_Click(object sender, RoutedEventArgs e)
        {
            CurrentUserId = -1;
            CurrentUserRole = "";
            MainWindow.CompareProducts.Clear();
            UpdateMenuVisibility();
            MainFrame.Navigate(new LoginPage());
        }

        private void MenuCompare_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ComparePage());
        }
    }
}