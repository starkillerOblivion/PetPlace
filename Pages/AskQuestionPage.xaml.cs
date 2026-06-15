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
    /// Логика взаимодействия для AskQuestionPage.xaml
    /// </summary>
    public partial class AskQuestionPage : Page
    {
        private int productId;
        private string productName;

        public AskQuestionPage(int productId)
        {
            InitializeComponent();
            this.productId = productId;
            LoadProductInfo();
        }

        private void LoadProductInfo()
        {
            try
            {
                var product = DBClass.connect.Products.FirstOrDefault(p => p.Id == productId);
                if (product != null)
                {
                    productName = product.Name;
                    tbProductName.Text = $"Товар: {productName}";
                }
                else
                {
                    tbProductName.Text = "Товар не найден";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MainWindow.CurrentUserId == -1)
                {
                    MessageBox.Show("Войдите в аккаунт, чтобы задать вопрос.", "Требуется авторизация",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    NavigationService.Navigate(new LoginPage());
                    return;
                }

                if (string.IsNullOrWhiteSpace(tbQuestion.Text))
                {
                    tbError.Text = "Введите текст вопроса.";
                    return;
                }

                var newQuestion = new Questions
                {
                    ProductId = productId,
                    UserId = MainWindow.CurrentUserId,
                    QuestionText = tbQuestion.Text.Trim(),
                    CreatedAt = DateTime.Now
                };

                DBClass.connect.Questions.Add(newQuestion);
                DBClass.connect.SaveChanges();

                MessageBox.Show("Ваш вопрос отправлен продавцу! Ответ появится в личном кабинете.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.Navigate(new ProductDetailPage(productId));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при отправке вопроса: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
