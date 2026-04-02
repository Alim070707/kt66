using System;
using System.Text.RegularExpressions;
using System.Windows;

namespace DataValidationApp
{
    public partial class FeedbackWindow : Window
    {
        public FeedbackWindow()
        {
            InitializeComponent();
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            // Очищаем ошибки
            nameErrorBlock.Text = "";
            emailErrorBlock.Text = "";
            messageErrorBlock.Text = "";

            bool isValid = true;

            // Проверка имени
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                nameErrorBlock.Text = "Введите ваше имя";
                isValid = false;
            }

            // Проверка email
            if (string.IsNullOrWhiteSpace(emailTextBox.Text))
            {
                emailErrorBlock.Text = "Введите email";
                isValid = false;
            }
            else if (!Regex.IsMatch(emailTextBox.Text, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"))
            {
                emailErrorBlock.Text = "Неверный формат email";
                isValid = false;
            }

            // Проверка сообщения
            if (string.IsNullOrWhiteSpace(messageTextBox.Text))
            {
                messageErrorBlock.Text = "Введите сообщение";
                isValid = false;
            }
            else if (messageTextBox.Text.Length < 10)
            {
                messageErrorBlock.Text = "Сообщение должно быть минимум 10 символов";
                isValid = false;
            }

            // Результат
            if (isValid)
            {
                statusBlock.Text = "✅ Сообщение успешно отправлено!";
                statusBlock.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Green);
            }
            else
            {
                statusBlock.Text = "❌ Исправьте ошибки в форме";
                statusBlock.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Red);
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            nameTextBox.Text = "";
            emailTextBox.Text = "";
            messageTextBox.Text = "";
            nameErrorBlock.Text = "";
            emailErrorBlock.Text = "";
            messageErrorBlock.Text = "";
            statusBlock.Text = "";
        }
    }
}