using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Media;
using Npgsql;

namespace SchoolController
{
    public partial class MainWindow : Window
    {
        private const string ConnectionString =
            "Host=localhost;Port=5432;Database=EducationalPractice;Username=postgres;Password=123";

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Button_Login(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var login = LoginTB.Text?.Trim();
            var password = PasswordTB.Text?.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                await ShowMessage("Ошибка", "Введите логин и пароль.");
                return;
            }

            try
            {
                bool isAuthenticated = await AuthenticateUserAsync(login, password);

                if (isAuthenticated)
                {
                    // ✅ Показываем основной интерфейс
                    MainControl.IsVisible = true;

                    // 💡 Скрываем форму входа (опционально)
                    // LoginTB.IsVisible = false;
                    // PasswordTB.IsVisible = false;
                    // ButtonLogin.IsVisible = false;
                    // ButtonGuest.IsVisible = false;

                    await ShowMessage("Успех", $"Добро пожаловать, {login}!");
                }
                else
                {
                    await ShowMessage("Ошибка", "Неверный логин или пароль.");
                }
            }
            catch (Exception ex)
            {
                await ShowMessage("Ошибка БД", $"Не удалось подключиться: {ex.Message}");
            }
        }

        private async void Button_LoginGuest(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            await ShowMessage("Гость", "Вход без регистрации.");
        }

        private void LoginTB_SelectedLogin(object? sender, Avalonia.Input.TappedEventArgs e)
        {
            LoginTB.Text = "";
        }

        private void TextBox_SelectedPassword(object? sender, Avalonia.Input.TappedEventArgs e)
        {
            PasswordTB.Text = "";
        }


        private async Task<bool> AuthenticateUserAsync(string login, string password)
        {
            return await Task.Run(() =>
            {
                using var conn = new NpgsqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new NpgsqlCommand(
                    "SELECT 1 FROM Logins WHERE login = @login AND password = @password LIMIT 1",
                    conn);
                cmd.Parameters.AddWithValue("login", login);
                cmd.Parameters.AddWithValue("password", password);

                return cmd.ExecuteScalar() != null;
            });
        }

        private async Task ShowMessage(string title, string message)
        {
            var dialog = new MessageBox
            {
                Title = title,
                Message = message
            };
            await dialog.ShowDialog(this);
        }
    }


    internal class MessageBox : Window
    {
        public string Title { get; set; } = "Сообщение";
        public string Message { get; set; } = "";

        public MessageBox()
        {
            this.Width = 300;
            this.Height = 150;
            this.Title = Title;

            Content = new TextBlock
            {
                Text = Message,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };

            this.PointerPressed += (s, e) => Close();
        }
    }
}