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
    /// Логика взаимодействия для PaymentWindow.xaml
    /// </summary>
    public partial class PaymentWindow : Window
    {
        private Reservations currentReservation;
        private Clients currentClient;
        private decimal amount;

        public PaymentWindow(Reservations reservation, Clients client, decimal paymentAmount)
        {
            InitializeComponent();
            currentReservation = reservation;
            currentClient = client;
            amount = paymentAmount;
            LoadPaymentData();
        }

        private void LoadPaymentData()
        {
            string reservationType = currentReservation.WorkplaceId != null ?
                "Рабочее место" : "Переговорная комната";

            txtReservationInfo.Text = $"Бронирование: {reservationType}\n" +
                                    $"Дата: {currentReservation.ReservationDate:dd.MM.yyyy}\n" +
                                    $"Время: {currentReservation.StartTime:hh\\:mm} - {currentReservation.EndTime:hh\\:mm}";

            txtAmount.Text = $"{amount:C}";

            // Обработка изменения способа оплаты
            cmbPaymentMethod.SelectionChanged += (s, e) =>
            {
                if (cmbPaymentMethod.SelectedItem is System.Windows.Controls.ComboBoxItem item)
                {
                    cardFields.Visibility = item.Content.ToString() == "Банковская карта" ?
                        Visibility.Visible : Visibility.Collapsed;
                }
            };
        }

        private void Pay_Click(object sender, RoutedEventArgs e)
        {
            if (cmbPaymentMethod.SelectedItem == null)
            {
                txtMessage.Text = "Выберите способ оплаты";
                return;
            }

            string paymentMethod = ((System.Windows.Controls.ComboBoxItem)cmbPaymentMethod.SelectedItem).Content.ToString();
            paymentMethod = paymentMethod == "Банковская карта" ? "Card" : "Cash";

            // Проверка баланса для карты
            if (paymentMethod == "Card" && currentClient.Balance < amount)
            {
                txtMessage.Text = "Недостаточно средств на балансе";
                return;
            }

            try
            {
                // Создание записи о платеже
                var payment = new Payments
                {
                    ReservationId = currentReservation.ReservationId,
                    Amount = amount,
                    PaymentMethod = paymentMethod,
                    Status = "Completed"
                };

                Connection.entities.Payments.Add(payment);

                // Обновление баланса если оплата картой
                if (paymentMethod == "Card")
                {
                    currentClient.Balance -= amount;
                }

                // Обновление статуса бронирования
                currentReservation.Status = "Confirmed";

                Connection.entities.SaveChanges();

                MessageBox.Show("Оплата прошла успешно! Бронирование подтверждено.");
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                txtMessage.Text = $"Ошибка при оплате: {ex.Message}";
            }
        }
    }
}
