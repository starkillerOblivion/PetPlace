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
    /// Логика взаимодействия для AnswerReviewWindow.xaml
    /// </summary>
    public partial class AnswerReviewWindow : Window
    {
        private int reviewId;
        private int sellerId;
        public AnswerReviewWindow(int reviewId, int sellerId)
        {
            InitializeComponent();
            this.reviewId = reviewId;
            this.sellerId = sellerId;
            Owner = Application.Current.MainWindow;
            LoadReview();
        }
        private void LoadReview()
        {
            var review = DBClass.connect.Reviews.FirstOrDefault(r => r.Id == reviewId);
            if (review != null)
                tbReview.Text = $"Оценка: {review.Rating}\n{review.Comment}";
        }
        private void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbAnswer.Text))
            {
                MessageBox.Show("Введите ответ.");
                return;
            }
            try
            {
                var answer = new ReviewAnswers
                {
                    ReviewId = reviewId,
                    SellerId = sellerId,
                    AnswerText = tbAnswer.Text,
                    CreatedAt = DateTime.Now
                };
                DBClass.connect.ReviewAnswers.Add(answer);
                DBClass.connect.SaveChanges();
                MessageBox.Show("Ответ на отзыв отправлен.");
                DialogResult = true;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }
        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
