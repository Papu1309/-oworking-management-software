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
using Сoworking_management_software.Connect;

namespace Сoworking_management_software
{
    /// <summary>
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;
            string confirmPassword = txtConfirmPassword.Password;
            string email = txtEmail.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            // Проверка заполнения полей
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(firstName) ||
                string.IsNullOrEmpty(lastName))
            {
                txtMessage.Text = "Заполните все обязательные поля";
                return;
            }

            if (password != confirmPassword)
            {
                txtMessage.Text = "Пароли не совпадают";
                return;
            }

            // Проверка уникальности логина
            if (Connection.entities.Users.Any(u => u.Username == username))
            {
                txtMessage.Text = "Пользователь с таким логином уже существует";
                return;
            }

            // Создание нового пользователя
            var newUser = new Users
            {
                Username = username,
                Password = password,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Phone = phone,
                Role = "Client"
            };

            Connection.entities.Users.Add(newUser);
            Connection.entities.SaveChanges();

            // Создание записи клиента
            var newClient = new Clients
            {
                UserId = newUser.UserId,
                Balance = 0
            };

            Connection.entities.Clients.Add(newClient);
            Connection.entities.SaveChanges();

            MessageBox.Show("Регистрация успешно завершена! Теперь вы можете войти в систему.");
            this.Close();
        }
    }
}
