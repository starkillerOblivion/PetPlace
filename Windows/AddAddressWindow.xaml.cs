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
    /// Логика взаимодействия для AddAddressWindow.xaml
    /// </summary>
    public partial class AddAddressWindow : Window
    {
        public AddAddressWindow()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tbFullAddress.Text))
                {
                    MessageBox.Show("Введите полный адрес.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var newAddress = new Addresses
                {
                    UserId = MainWindow.CurrentUserId,
                    FullAddress = tbFullAddress.Text,
                    City = string.IsNullOrWhiteSpace(tbCity.Text) ? null : tbCity.Text,
                    PostalCode = string.IsNullOrWhiteSpace(tbPostalCode.Text) ? null : tbPostalCode.Text,
                    IsDefault = cbIsDefault.IsChecked ?? false
                };

                if (newAddress.IsDefault == true)
                {
                    var existingDefaults = DBClass.connect.Addresses.Where(a => a.UserId == MainWindow.CurrentUserId && a.IsDefault == true).ToList();
                    foreach (var addr in existingDefaults)
                        addr.IsDefault = false;
                }

                DBClass.connect.Addresses.Add(newAddress);
                DBClass.connect.SaveChanges();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения адреса: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
