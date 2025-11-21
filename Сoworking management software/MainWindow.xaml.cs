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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Сoworking_management_software.Connect;

namespace Сoworking_management_software
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Users currentUser;
        private Clients currentClient;

        public MainWindow(Users user, Clients client)
        {
            InitializeComponent();
            currentUser = user;
            currentClient = client;
            LoadUserData();
        }

        private void LoadUserData()
        {
            txtUserName.Text = $"{currentUser.FirstName} {currentUser.LastName}";
            txtBalance.Text = $"Баланс: {currentClient.Balance:C}";

            // Скрываем вкладку администрирования для обычных пользователей
            if (currentUser.Role != "Admin")
            {
                adminTab.Visibility = Visibility.Collapsed;
            }
        }

        private void BookWorkplace_Click(object sender, RoutedEventArgs e)
        {
            BookWorkplaceWindow window = new BookWorkplaceWindow(currentClient);
            window.ShowDialog();
            UpdateBalance();
        }

        private void BookMeetingRoom_Click(object sender, RoutedEventArgs e)
        {
            BookMeetingRoomWindow window = new BookMeetingRoomWindow(currentClient);
            window.ShowDialog();
            UpdateBalance();
        }

        private void BuySubscription_Click(object sender, RoutedEventArgs e)
        {
            SubscriptionWindow window = new SubscriptionWindow(currentClient);
            window.ShowDialog();
            UpdateBalance();
        }

        private void ViewMyReservations_Click(object sender, RoutedEventArgs e)
        {
            MyReservationsWindow window = new MyReservationsWindow(currentClient);
            window.ShowDialog();
        }

        private void ViewPayments_Click(object sender, RoutedEventArgs e)
        {
            PaymentsWindow window = new PaymentsWindow(currentClient);
            window.ShowDialog();
        }

        private void ManageClients_Click(object sender, RoutedEventArgs e)
        {
            ClientsWindow window = new ClientsWindow();
            window.ShowDialog();
        }

        private void ManageWorkplaces_Click(object sender, RoutedEventArgs e)
        {
            WorkplacesWindow window = new WorkplacesWindow();
            window.ShowDialog();
        }

        private void ManageMeetingRooms_Click(object sender, RoutedEventArgs e)
        {
            MeetingRoomsWindow window = new MeetingRoomsWindow();
            window.ShowDialog();
        }

        private void ViewAllReservations_Click(object sender, RoutedEventArgs e)
        {
            AllReservationsWindow window = new AllReservationsWindow();
            window.ShowDialog();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void UpdateBalance()
        {
            // Обновляем баланс после операций
            currentClient = Connection.entities.Clients.FirstOrDefault(c => c.ClientId == currentClient.ClientId);
            if (currentClient != null)
            {
                txtBalance.Text = $"Баланс: {currentClient.Balance:C}";
            }
        }
    }
}
