using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace material_project
{
    /// <summary>
    /// Interaction logic for AuthWindow.xaml
    /// </summary>
    public partial class AuthWindow : Window
    {
        public AuthWindow()
        {
            InitializeComponent();
        }

        // Обработка загрузки окна
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Фокус на поле ввода логина
            TextBoxLogin.Focus();
        }

        // Обработка кнопки войти
        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = TextBoxLogin.Text.Trim();
            string password = TextBoxPassword.Password;

            // Проверка на пустые поля
            if (string.IsNullOrWhiteSpace(login))
            {
                ShowMessage("Введите логин", false);
                TextBoxLogin.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowMessage("Введите пароль", false);
                TextBoxPassword.Focus();
                return;
            }

            // Блокируем кнопку во время авторизации
            LoginButton.IsEnabled = false;
            LoginButton.Content = "Вход...";

            // Отправляем запрос на авторизацию
            (bool success, string error) = await App.GlobalApiClient.LoginAsync(login, password);

            // Разблокируем кнопку
            LoginButton.IsEnabled = true;
            LoginButton.Content = "Войти";

            // Проверяем результат
            if (!success)
            {
                TextBoxPassword.Focus();
                ShowMessage(error ?? "Ошибка авторизации", false);
                TextBoxPassword.Password = "";
            }
            else
            {
                ShowMessage("Успешный вход!", true);

                // Открываем главное окно с товарами
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();

                // Закрываем окно авторизации
                this.Close();
            }
        }

        // Обработка ошибок
        private void ShowMessage(string message, bool isSuccess)
        {
            StatusMessage.Text = message;
            StatusMessage.Visibility = string.IsNullOrWhiteSpace(message)
                ? Visibility.Collapsed
                : Visibility.Visible;

            if (isSuccess)
            {
                StatusMessage.Foreground = new SolidColorBrush(Color.FromRgb(46, 204, 113));
                StatusMessage.FontWeight = FontWeights.Normal;
            }
            else
            {
                StatusMessage.Foreground = new SolidColorBrush(Color.FromRgb(231, 76, 60));
                StatusMessage.FontWeight = FontWeights.SemiBold;
            }
        }
    }
}
