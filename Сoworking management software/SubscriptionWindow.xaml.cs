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
    /// Логика взаимодействия для SubscriptionWindow.xaml
    /// </summary>
    public partial class SubscriptionWindow : Window
    {
        private Clients currentClient;
        private SubscriptionTypes selectedSubscriptionType;

        public SubscriptionWindow(Clients client)
        {
            InitializeComponent();
            currentClient = client;
            LoadSubscriptionTypes();
            UpdateBalance();
        }

        private void LoadSubscriptionTypes()
        {
            try
            {
                cmbSubscriptionTypes.ItemsSource = Connection.entities.SubscriptionTypes.ToList();

                if (cmbSubscriptionTypes.Items.Count > 0)
                {
                    cmbSubscriptionTypes.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов абонементов: {ex.Message}");
            }
        }

        private void UpdateBalance()
        {
            try
            {
                if (txtBalance != null)
                    txtBalance.Text = $"{currentClient.Balance:C}";
            }
            catch (Exception ex)
            {
                if (txtBalance != null)
                    txtBalance.Text = "Ошибка загрузки баланса";
            }
        }

        private void cmbSubscriptionTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbSubscriptionTypes?.SelectedItem is SubscriptionTypes subscriptionType)
            {
                selectedSubscriptionType = subscriptionType;

                if (txtDescription != null)
                    txtDescription.Text = subscriptionType.Description ?? "Описание отсутствует";

                if (txtDuration != null)
                    txtDuration.Text = $"Длительность: {subscriptionType.DurationDays} дней";

                if (txtPrice != null)
                    txtPrice.Text = $"{subscriptionType.Price:C}";
            }
        }

        private void Buy_Click(object sender, RoutedEventArgs e)
        {
            if (selectedSubscriptionType == null)
            {
                if (txtMessage != null)
                    txtMessage.Text = "Выберите тип абонемента";
                return;
            }

            if (currentClient.Balance < selectedSubscriptionType.Price)
            {
                if (txtMessage != null)
                    txtMessage.Text = "Недостаточно средств на балансе. Пополните баланс.";
                return;
            }

            try
            {
                // Создание абонемента
                var subscription = new Subscriptions
                {
                    ClientId = currentClient.ClientId,
                    SubscriptionTypeId = selectedSubscriptionType.SubscriptionTypeId,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(selectedSubscriptionType.DurationDays),
                    IsActive = true
                };

                Connection.entities.Subscriptions.Add(subscription);

                // Списание средств
                currentClient.Balance -= selectedSubscriptionType.Price;

                Connection.entities.SaveChanges();

                MessageBox.Show($"Абонемент '{selectedSubscriptionType.Name}' успешно приобретен!\nДействует до {subscription.EndDate:dd.MM.yyyy}");
                this.Close();
            }
            catch (Exception ex)
            {
                if (txtMessage != null)
                    txtMessage.Text = $"Ошибка при покупке: {ex.Message}";
            }
        }
    }
}
