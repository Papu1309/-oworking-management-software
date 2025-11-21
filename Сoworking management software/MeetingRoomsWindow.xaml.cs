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
    /// Логика взаимодействия для MeetingRoomsWindow.xaml
    /// </summary>
    public partial class MeetingRoomsWindow : Window
    {
        private MeetingRooms selectedMeetingRoom;

        public MeetingRoomsWindow()
        {
            InitializeComponent();
            LoadMeetingRooms();
        }

        private void LoadMeetingRooms()
        {
            meetingRoomsGrid.ItemsSource = Connection.entities.MeetingRooms.ToList();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadMeetingRooms();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var newMeetingRoom = new MeetingRooms
            {
                Name = "Новая комната",
                Capacity = 4,
                IsAvailable = true,
                PricePerHour = 300
            };

            Connection.entities.MeetingRooms.Add(newMeetingRoom);
            Connection.entities.SaveChanges();
            LoadMeetingRooms();
        }

        private void meetingRoomsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (meetingRoomsGrid.SelectedItem is MeetingRooms meetingRoom)
            {
                selectedMeetingRoom = meetingRoom;
                txtName.Text = meetingRoom.Name;
                txtCapacity.Text = meetingRoom.Capacity.ToString();
                txtPrice.Text = meetingRoom.PricePerHour.ToString();
                chkAvailable.IsChecked = meetingRoom.IsAvailable;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (selectedMeetingRoom == null)
            {
                MessageBox.Show("Выберите переговорную для редактирования");
                return;
            }

            if (int.TryParse(txtCapacity.Text, out int capacity) &&
                decimal.TryParse(txtPrice.Text, out decimal price))
            {
                selectedMeetingRoom.Name = txtName.Text;
                selectedMeetingRoom.Capacity = capacity;
                selectedMeetingRoom.PricePerHour = price;
                selectedMeetingRoom.IsAvailable = chkAvailable.IsChecked ?? false;

                Connection.entities.SaveChanges();
                LoadMeetingRooms();
                MessageBox.Show("Изменения сохранены");
            }
            else
            {
                MessageBox.Show("Введите корректные значения");
            }
        }
    }
}
