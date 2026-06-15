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
    /// Логика взаимодействия для EditAddressWindow.xaml
    /// </summary>
    public partial class EditAddressWindow : Window
    {
        private Addresses address;
        private int addressId;

        public EditAddressWindow(int id)
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
            addressId = id;
            LoadAddressData();
        }

        private void LoadAddressData()
        {
            try
            {
                address = DBClass.connect.Addresses.FirstOrDefault(a => a.Id == addressId);
                if (address == null)
                {
                    MessageBox.Show("Адрес не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    DialogResult = false;
                    Close();
                    return;
                }

                tbFullAddress.Text = address.FullAddress;
                tbCity.Text = address.City;
                tbPostalCode.Text = address.PostalCode;
                cbIsDefault.IsChecked = address.IsDefault == true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки адреса: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                DialogResult = false;
                Close();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tbFullAddress.Text))
                {
                    tbError.Text = "Введите полный адрес.";
                    return;
                }
                if (string.IsNullOrWhiteSpace(tbCity.Text))
                {
                    tbError.Text = "Введите город.";
                    return;
                }

                address.FullAddress = tbFullAddress.Text.Trim();
                address.City = tbCity.Text.Trim();
                address.PostalCode = string.IsNullOrWhiteSpace(tbPostalCode.Text) ? null : tbPostalCode.Text.Trim();

                bool newIsDefault = cbIsDefault.IsChecked == true;
                if (newIsDefault && address.IsDefault != true)
                {
                    var userAddresses = DBClass.connect.Addresses.Where(a => a.UserId == address.UserId);
                    foreach (var addr in userAddresses)
                        addr.IsDefault = false;
                    address.IsDefault = true;
                }
                else if (!newIsDefault)
                {
                    address.IsDefault = false;
                }

                DBClass.connect.SaveChanges();
                MessageBox.Show("Адрес успешно обновлён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
