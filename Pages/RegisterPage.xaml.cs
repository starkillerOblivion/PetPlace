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
    /// Логика взаимодействия для RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }
        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var role = (cmbRole.SelectedItem as ComboBoxItem).Content.ToString() == "Покупателем" ? "buyer" : "seller";
                var newUser = new Users
                {
                    Phone = tbPhone.Text,
                    PasswordHash = pbPassword.Password,
                    FullName = tbFullName.Text,
                    Email = tbEmail.Text,
                    Role = role,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };
                DBClass.connect.Users.Add(newUser);
                DBClass.connect.SaveChanges();

                if (role == "seller")
                {
                    var seller = new Sellers
                    {
                        UserId = newUser.Id,
                        ShopName = $"Магазин {newUser.FullName}",
                        Rating = 0
                    };
                    DBClass.connect.Sellers.Add(seller);
                    DBClass.connect.SaveChanges();
                }
                MessageBox.Show("Регистрация успешна! Войдите.");
                NavigationService.Navigate(new LoginPage());
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }
        private void BtnBack_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new LoginPage());
    }
}
