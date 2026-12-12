using ScooterRental.Classes;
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
    /// Логика взаимодействия для WorkerPage.xaml
    /// </summary>
    public partial class WorkerPage : Page
    {
        private User currentUser;
        public WorkerPage(User user)
        {
            InitializeComponent();
            currentUser = user;
            LoadUser();
            LoadWork();

        }

        private void LoadUser()
        {
            var user = Core.Context.User.FirstOrDefault(u => u.Login == currentUser.Login);
            DataContext = user;

            TripsLB.ItemsSource = Core.Context.Rentals.Include("Vechicles").Include("Vechicles.Vechicles_Types").Where(r => r.UserID == currentUser.ID).OrderByDescending(r => r.Start_time).ToList();

        }

        private void LoadWork()
        {
            var user = Core.Context.User.FirstOrDefault(u => u.ID == currentUser.ID);
            DataContext = user;

            WorkLB.ItemsSource = Core.Context.Maintenance.Include("Vechicles").Include("Vechicles.Vechicles_Types").Include("TypeOfMaintenance")
                .Where(m => m.UserID == currentUser.ID).OrderByDescending(r => r.Start_time).ToList();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void LeaveButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы действительно хотите выйти?", "Подтверждение выхода", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                NavigationService.Navigate(new RegPage());
            }
        }

        private void ChangeTheme_Click(object sender, RoutedEventArgs e)
        {
            Themes.ChangeTheme();
        }

        private void PassButton_Click(object sender, RoutedEventArgs e)
        {
            Window window = new PasswordWindow(currentUser);
            window.Show();
        }
    }
}
