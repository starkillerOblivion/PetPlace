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
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string phone = tbPhone.Text.Trim();
                string password = pbPassword.Password; 

                var user = DBClass.connect.Users.FirstOrDefault(u => u.Phone == phone && u.PasswordHash == password && u.IsActive == true);
                if (user != null)
                {
                    MainWindow.CurrentUserId = user.Id;
                    MainWindow.CurrentUserRole = user.Role;
                    ((MainWindow)Application.Current.MainWindow).UpdateMenuVisibility();
                    NavigationService.Navigate(new CatalogPage());
                }
                else
                {
                    tbError.Text = "Неверный телефон или пароль";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }
    }
}
