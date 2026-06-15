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
    /// Логика взаимодействия для AskQuestionWindow.xaml
    /// </summary>
    public partial class AskQuestionWindow : Window
    {
        private int productId;
        public AskQuestionWindow(int productId)
        {
            InitializeComponent();
            this.productId = productId;
            Owner = Application.Current.MainWindow;
        }

        private void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tbQuestion.Text))
                {
                    MessageBox.Show("Введите вопрос.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var question = new Questions
                {
                    ProductId = productId,
                    UserId = MainWindow.CurrentUserId,
                    QuestionText = tbQuestion.Text,
                    CreatedAt = DateTime.Now
                };
                DBClass.connect.Questions.Add(question);
                DBClass.connect.SaveChanges();
                MessageBox.Show("Вопрос отправлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
