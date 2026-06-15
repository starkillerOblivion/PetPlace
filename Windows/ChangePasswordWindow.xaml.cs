using PetPlace.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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
    /// Логика взаимодействия для ChangePasswordWindow.xaml
    /// </summary>
    public partial class ChangePasswordWindow : Window
    {
        public ChangePasswordWindow()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
        }
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string current = pbOldPassword.Password;
                string newPass = pbNewPassword.Password;
                string confirm = pbConfirmPassword.Password;

                if (string.IsNullOrEmpty(current))
                {
                    tbError.Text = "Введите текущий пароль.";
                    return;
                }
                if (string.IsNullOrEmpty(newPass))
                {
                    tbError.Text = "Введите новый пароль.";
                    return;
                }
                if (newPass != confirm)
                {
                    tbError.Text = "Новый пароль и подтверждение не совпадают.";
                    return;
                }

                var user = DBClass.connect.Users.FirstOrDefault(u => u.Id == MainWindow.CurrentUserId);
                if (user == null)
                {
                    MessageBox.Show("Пользователь не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    DialogResult = false;
                    Close();
                    return;
                }

                if (user.PasswordHash != current)
                {
                    tbError.Text = "Неверный текущий пароль.";
                    return;
                }

                user.PasswordHash = newPass;
                DBClass.connect.SaveChanges();

                MessageBox.Show("Пароль успешно изменён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
