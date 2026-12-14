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

namespace ScooterRental.Pages
{
    /// <summary>
    /// Логика взаимодействия для FinesPage.xaml
    /// </summary>
    public partial class FinesPage : Page
    {
        private User currentUser;
        public FinesPage(User user)
        {
            InitializeComponent();

            currentUser = user;
            LoadFine();
        }

        private void LoadFine()
        {
            User dbUser = Core.Context.User
                .FirstOrDefault(u => u.ID == currentUser.ID);

            if (dbUser == null)
            {
                FineStatusTB.Text = "Пользователь не найден.";
                PayButton.IsEnabled = false;
                return;
            }

            currentUser = dbUser;

            if (dbUser.IsFine == true &&
                dbUser.FineSum.HasValue &&
                dbUser.FineSum.Value > 0)
            {
                FineStatusTB.Text = "У вас есть неоплаченный штраф.";
                FineSumTB.Text = "К оплате: " +
                                 dbUser.FineSum.Value.ToString("0.00") + " ₽";

                PayButton.IsEnabled = true;
            }
            else
            {
                FineStatusTB.Text = "У вас нет неоплаченных штрафов.";
                FineSumTB.Text = "";
                PayButton.IsEnabled = false;
            }
        }

        private void PayButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentUser.IsFine != true ||
                !currentUser.FineSum.HasValue ||
                currentUser.FineSum.Value <= 0)
            {
                LoadFine();
                return;
            }

            var result = MessageBox.Show(
                "Подтвердить оплату штрафа на сумму " +
                currentUser.FineSum.Value.ToString("0.00") + " ₽?",
                "Оплата штрафа",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                currentUser.IsFine = false;
                currentUser.FineSum = 0;

                Core.Context.SaveChanges();

                MessageBox.Show("Штраф успешно оплачен!");

                LoadFine();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка оплаты штрафа: " + ex.Message);
            }
            NavigationService.Navigate(new ProfilePage(currentUser));
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null &&
                NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}
