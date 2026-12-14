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

namespace ScooterRental.Pages
{
    /// <summary>
    /// Логика взаимодействия для RequestForUnblockingWindow.xaml
    /// </summary>
    public partial class RequestForUnblockingWindow : Window
    {
        public User currentUser;
        public RequestForUnblockingWindow(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string message = MessageTB.Text.Trim();

            if (string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show("Напишите причину обращения!");
                return;
            }

            try
            {
                bool hasPendingRequest = Core.Context.UnblockRequests.Any(r =>
                    r.UserID == currentUser.ID &&
                    r.RequestStatus == "Ожидает");

                if (hasPendingRequest)
                {
                    MessageBox.Show("У вас уже есть заявка, ожидающая рассмотрения.");
                    return;
                }

                UnblockRequests request = new UnblockRequests
                {
                    UserID = currentUser.ID,
                    Message = message,
                    RequestDate = DateTime.Now,
                    RequestStatus = "Ожидает"
                };

                Core.Context.UnblockRequests.Add(request);
                Core.Context.SaveChanges();

                MessageBox.Show("Заявка отправлена администратору!");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка отправки заявки: " + ex.Message);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
