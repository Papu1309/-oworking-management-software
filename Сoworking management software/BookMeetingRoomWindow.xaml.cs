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
    /// Логика взаимодействия для BookMeetingRoomWindow.xaml
    /// </summary>
    public partial class BookMeetingRoomWindow : Window
    {
        private Clients currentClient;

        public BookMeetingRoomWindow(Clients client)
        {
            InitializeComponent();
            currentClient = client;
            LoadMeetingRooms();
            dpDate.SelectedDate = DateTime.Today;
            CalculatePrice();
        }

        private void LoadMeetingRooms()
        {
            try
            {
                var availableRooms = Connection.entities.MeetingRooms
                    .Where(m => m.IsAvailable == true || !m.IsAvailable.HasValue)
                    .ToList();

                cmbMeetingRooms.ItemsSource = availableRooms;

                if (availableRooms.Any() && cmbMeetingRooms != null)
                {
                    cmbMeetingRooms.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки переговорных: {ex.Message}");
            }
        }

        private void cmbMeetingRooms_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CalculatePrice();
        }

        private void Date_Changed(object sender, EventArgs e)
        {
            CalculatePrice();
        }

        private void Time_Changed(object sender, TextChangedEventArgs e)
        {
            CalculatePrice();
        }

        private void CalculatePrice()
        {
            try
            {
                if (cmbMeetingRooms?.SelectedItem is MeetingRooms meetingRoom &&
                    TimeSpan.TryParse(txtStartTime?.Text, out TimeSpan start) &&
                    TimeSpan.TryParse(txtEndTime?.Text, out TimeSpan end))
                {
                    var hours = (end - start).TotalHours;
                    if (hours <= 0)
                    {
                        if (txtPrice != null)
                            txtPrice.Text = "Некорректное время";
                        return;
                    }

                    var price = hours * (double)meetingRoom.PricePerHour;
                    if (txtSelectedRoom != null)
                        txtSelectedRoom.Text = $"Комната: {meetingRoom.Name} (вместимость: {meetingRoom.Capacity} чел.)";
                    if (txtPrice != null)
                        txtPrice.Text = $"Стоимость: {price:F2} руб. ({hours} час.)";
                }
                else
                {
                    if (txtSelectedRoom != null)
                        txtSelectedRoom.Text = "Выберите переговорную комнату";
                    if (txtPrice != null)
                        txtPrice.Text = "Стоимость: -";
                }
            }
            catch (Exception ex)
            {
                if (txtPrice != null)
                    txtPrice.Text = "Ошибка расчета";
            }
        }

        private void Book_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbMeetingRooms?.SelectedItem is MeetingRooms meetingRoom &&
                    dpDate?.SelectedDate.HasValue == true &&
                    TimeSpan.TryParse(txtStartTime?.Text, out TimeSpan start) &&
                    TimeSpan.TryParse(txtEndTime?.Text, out TimeSpan end))
                {
                    var hours = (end - start).TotalHours;
                    if (hours <= 0)
                    {
                        MessageBox.Show("Время окончания должно быть позже времени начала");
                        return;
                    }

                    var totalPrice = hours * (double)meetingRoom.PricePerHour;

                    var reservation = new Reservations
                    {
                        ClientId = currentClient.ClientId,
                        MeetingRoomId = meetingRoom.MeetingRoomId,
                        ReservationDate = dpDate.SelectedDate.Value,
                        StartTime = start,
                        EndTime = end,
                        TotalPrice = (decimal)totalPrice,
                        Status = "Pending",
                        CreatedDate = DateTime.Now
                    };

                    Connection.entities.Reservations.Add(reservation);
                    Connection.entities.SaveChanges();

                    PaymentWindow paymentWindow = new PaymentWindow(reservation, currentClient, (decimal)totalPrice);
                    if (paymentWindow.ShowDialog() == true)
                    {
                        MessageBox.Show("Бронирование успешно создано и оплачено!");
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Пожалуйста, заполните все поля корректно.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при бронировании: {ex.Message}");
            }
        }
    }
}
