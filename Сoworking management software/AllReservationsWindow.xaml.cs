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
    /// Логика взаимодействия для AllReservationsWindow.xaml
    /// </summary>
    public partial class AllReservationsWindow : Window
    {
        public AllReservationsWindow()
        {
            InitializeComponent();
            LoadReservations();
        }

        private void LoadReservations()
        {
            var query = Connection.entities.Reservations.AsQueryable();

            // Фильтр по статусу
            if (cmbStatusFilter.SelectedItem is ComboBoxItem statusItem &&
                statusItem.Content.ToString() != "Все статусы")
            {
                query = query.Where(r => r.Status == statusItem.Content.ToString());
            }

            // Фильтр по дате
            if (dpDateFilter.SelectedDate.HasValue)
            {
                query = query.Where(r => r.ReservationDate == dpDateFilter.SelectedDate.Value);
            }

            var reservations = query
                .ToList()
                .Select(r => new
                {
                    r.ReservationId,
                    ClientName = r.Clients.Users.FirstName + " " + r.Clients.Users.LastName,
                    ReservationType = r.WorkplaceId != null ? "Рабочее место" : "Переговорная",
                    ObjectName = r.WorkplaceId != null ?
                        r.Workplaces.Number + " - " + r.Workplaces.Description :
                        r.MeetingRooms.Name + " (" + r.MeetingRooms.Capacity + " чел.)",
                    r.ReservationDate,
                    r.StartTime,
                    r.EndTime,
                    r.TotalPrice,
                    r.Status,
                    r.CreatedDate
                })
                .OrderByDescending(r => r.CreatedDate)
                .ToList();

            reservationsGrid.ItemsSource = reservations;
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadReservations();
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            LoadReservations();
        }
    }
}
