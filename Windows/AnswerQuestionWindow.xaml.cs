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
    /// Логика взаимодействия для AnswerQuestionWindow.xaml
    /// </summary>
    public partial class AnswerQuestionWindow : Window
    {
        private int questionId;
        private int sellerId;
        public AnswerQuestionWindow(int questionId, int sellerId)
        {
            InitializeComponent();
            this.questionId = questionId;
            this.sellerId = sellerId;
            Owner = Application.Current.MainWindow;
            LoadQuestion();
        }
        private void LoadQuestion()
        {
            var q = DBClass.connect.Questions.FirstOrDefault(qq => qq.Id == questionId);
            if (q != null) tbQuestion.Text = q.QuestionText;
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
                var answer = new QuestionAnswers
                {
                    QuestionId = questionId,
                    SellerId = sellerId,
                    AnswerText = tbAnswer.Text,
                    CreatedAt = DateTime.Now
                };
                DBClass.connect.QuestionAnswers.Add(answer);
                DBClass.connect.SaveChanges();
                MessageBox.Show("Ответ отправлен.");
                DialogResult = true;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }
        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
