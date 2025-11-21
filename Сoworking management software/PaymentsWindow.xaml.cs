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
    /// Логика взаимодействия для PaymentsWindow.xaml
    /// </summary>
    public partial class PaymentsWindow : Window
    {
        private Clients currentClient;

        public PaymentsWindow(Clients client)
        {
            InitializeComponent();
            currentClient = client;
            LoadPayments();
        }

        private void LoadPayments()
        {
            var payments = Connection.entities.Payments
                .Where(p => p.Reservations.ClientId == currentClient.ClientId)
                .ToList()
                .Select(p => new
                {
                    p.PaymentId,
                    ReservationType = p.Reservations.WorkplaceId != null ? "Рабочее место" : "Переговорная",
                    p.PaymentDate,
                    p.Amount,
                    PaymentMethod = p.PaymentMethod == "Card" ? "Карта" : "Наличные",
                    Status = p.Status == "Completed" ? "Завершен" : p.Status
                })
                .OrderByDescending(p => p.PaymentDate)
                .ToList();

            paymentsGrid.ItemsSource = payments;
        }
    }
}
