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
    /// Логика взаимодействия для ClientsWindow.xaml
    /// </summary>
    public partial class ClientsWindow : Window
    {
        private Clients selectedClient;

        public ClientsWindow()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            try
            {
                clientsGrid.ItemsSource = Connection.entities.Clients.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов: {ex.Message}");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadClients();
        }

        private void clientsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (clientsGrid.SelectedItem is Clients client)
            {
                selectedClient = client;
                if (txtSelectedClient != null)
                    txtSelectedClient.Text = $"{client.Users?.FirstName} {client.Users?.LastName}";
            }
        }

        private void AddBalanceConfirm_Click(object sender, RoutedEventArgs e)
        {
            if (selectedClient == null)
            {
                MessageBox.Show("Выберите клиента");
                return;
            }

            if (decimal.TryParse(txtBalanceAmount?.Text, out decimal amount) && amount > 0)
            {
                selectedClient.Balance += amount;
                Connection.entities.SaveChanges();
                LoadClients();
                MessageBox.Show($"Баланс пополнен на {amount:C}");
            }
            else
            {
                MessageBox.Show("Введите корректную сумму");
            }
        }
    }
}
