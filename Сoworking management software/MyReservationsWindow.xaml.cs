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
    /// Логика взаимодействия для MyReservationsWindow.xaml
    /// </summary>
    public partial class MyReservationsWindow : Window
    {
        private Clients currentClient;

        public MyReservationsWindow(Clients client)
        {
            InitializeComponent();
            currentClient = client;
            LoadReservations();
        }

        private void LoadReservations()
        {
            var reservations = Connection.entities.Reservations
                .Where(r => r.ClientId == currentClient.ClientId)
                .ToList()
                .Select(r => new
                {
                    r.ReservationId,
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
    }
}
