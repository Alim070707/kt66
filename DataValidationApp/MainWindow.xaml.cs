using System;
using System.Windows;
using System.Windows.Controls;

namespace DataValidationApp
{
    public partial class MainWindow : Window
    {
        private readonly User user = new User();

        // Дефолтные учетные данные
        private const string DEFAULT_EMAIL = "admin@example.com";
        private const string DEFAULT_PASSWORD = "admin_P4SSWORD";

        public MainWindow()
        {
            InitializeComponent();
            DataContext = user;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            // Очищаем предыдущие сообщения
            messageTextBlock.Text = "";
            passwordErrorBlock.Text = "";

            // Получаем введенные данные
            string email = user.Email;
            string password = passwordBox.Password;

            // Проверяем email через валидацию модели
            if (string.IsNullOrWhiteSpace(email))
            {
                messageTextBlock.Text = "Введите email";
                return;
            }

            // Проверяем пароль
            if (!user.ValidatePassword(password, out string passwordError))
            {
                passwordErrorBlock.Text = passwordError;
                return;
            }

            // Проверяем соответствие дефолтным данным
            if (email == DEFAULT_EMAIL && password == DEFAULT_PASSWORD)
            {
                // Успешная авторизация
                messageTextBlock.Text = "";
                messageTextBlock.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Green);
                messageTextBlock.Text = "✅ Успешный вход! Открываем окно обратной связи...";

                // Открываем окно обратной связи
                FeedbackWindow feedbackWindow = new FeedbackWindow();
                feedbackWindow.Show();

                // Закрываем окно авторизации (или можно скрыть)
                this.Close();
            }
            else
            {
                messageTextBlock.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Red);
                messageTextBlock.Text = "❌ Неверный email или пароль";
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            // Очищаем все поля
            user.Email = "";
            passwordBox.Password = "";
            messageTextBlock.Text = "";
            passwordErrorBlock.Text = "";

            // Сбрасываем цвет сообщения
            messageTextBlock.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Red);
        }
    }
}