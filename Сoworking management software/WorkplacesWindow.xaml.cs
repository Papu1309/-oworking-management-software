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
    /// Логика взаимодействия для WorkplacesWindow.xaml
    /// </summary>
    public partial class WorkplacesWindow : Window
    {
        private Workplaces selectedWorkplace;

        public WorkplacesWindow()
        {
            InitializeComponent();
            LoadWorkplaces();
        }

        private void LoadWorkplaces()
        {
            try
            {
                workplacesGrid.ItemsSource = Connection.entities.Workplaces.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки рабочих мест: {ex.Message}");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadWorkplaces();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var newWorkplace = new Workplaces
                {
                    Number = "Новый",
                    Description = "Описание рабочего места",
                    IsAvailable = true,
                    PricePerHour = 100
                };

                Connection.entities.Workplaces.Add(newWorkplace);
                Connection.entities.SaveChanges();
                LoadWorkplaces();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}");
            }
        }

        private void workplacesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (workplacesGrid.SelectedItem is Workplaces workplace)
            {
                selectedWorkplace = workplace;
                if (txtNumber != null)
                    txtNumber.Text = workplace.Number ?? "";
                if (txtDescription != null)
                    txtDescription.Text = workplace.Description ?? "";
                if (txtPrice != null)
                    txtPrice.Text = workplace.PricePerHour.ToString();
                if (chkAvailable != null)
                    chkAvailable.IsChecked = workplace.IsAvailable ?? false;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (selectedWorkplace == null)
            {
                MessageBox.Show("Выберите рабочее место для редактирования");
                return;
            }

            try
            {
                if (decimal.TryParse(txtPrice?.Text, out decimal price))
                {
                    selectedWorkplace.Number = txtNumber?.Text ?? "Новый";
                    selectedWorkplace.Description = txtDescription?.Text ?? "";
                    selectedWorkplace.PricePerHour = price;
                    selectedWorkplace.IsAvailable = chkAvailable?.IsChecked ?? false;

                    Connection.entities.SaveChanges();
                    LoadWorkplaces();
                    MessageBox.Show("Изменения сохранены");
                }
                else
                {
                    MessageBox.Show("Введите корректную цену");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }
    }
}
