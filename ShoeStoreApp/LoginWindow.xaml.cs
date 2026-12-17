using Microsoft.EntityFrameworkCore;
using ShoeStoreLibrary.Data;
using System.Windows;

namespace ShoeStoreApp
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        public void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();

            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Пожалуйста, введите логин пользователя.", "Ошибка ввода",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var db = new ShoeStoreDbContext();
                var user = db.Users
                    .Include(u => u.Role)
                    .FirstOrDefault(u => u.Login == login);

                if (user is null)
                {
                    MessageBox.Show($"Пользователь {login} не найден.\nПроверьте логина или войдите как гость.", "Ошибка авторизации",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                CurrentSession.CurrentUser = user;
                OpenMainWindow();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Критическая ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentSession.CurrentUser = null;
            OpenMainWindow();
        }

        public void OpenMainWindow()
        {
            MainWindow mainWindow = new();
            mainWindow.Show();
            this.Close();
        }
    }
}
