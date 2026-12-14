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
using System.Data.Entity;

namespace ScooterRental.Pages
{
    /// <summary>
    /// Логика взаимодействия для TripPage.xaml
    /// </summary>
    public partial class ScooterPage : Page
    {
        public User currentUser;
        public Vechicles currentVechicle;
        public ScooterPage(User user, Vechicles vechicles)
        {
            InitializeComponent();

            currentUser = user;

            if (vechicles == null)
            {
                MessageBox.Show("Транспорт не передан!");
                return;
            }

            currentVechicle = Core.Context.Vechicles.Include("Vechicles_Types").Include("Parking").FirstOrDefault(v => v.ID == vechicles.ID);

            if (currentVechicle == null)
            {
                MessageBox.Show("Транспорт не найден в базе!");
                return;
            }

            if (currentUser.RoleID == 3)
            {
                WorkBT.Visibility = Visibility.Visible;
            }
            else
            {
                WorkBT.Visibility = Visibility.Collapsed;
            }

            LoadVehicleInfo();
        }

            private void LoadVehicleInfo()
        {
            VehicleNameTB.Text = "Транспорт №" + currentVechicle.ID;
            VehicleTypeTB.Text = currentVechicle.Vechicles_Types?.Type_name ?? "Тип не найден";

            RatingTB.Text = currentVechicle.Rating.ToString("0.0") + " ★";
            EnergyTB.Text = currentVechicle.Energy + "%";
            ParkingTB.Text = currentVechicle.Parking?.Name ?? "Парковка не найдена";

            if( currentVechicle.Energy <= 5)
            {
                currentVechicle.Status = false;
            }
            StatusTB.Text = currentVechicle.Status ? "Активен" : "Неактивен";

        }
        

        // Начало поездки
        private void StartRideButton_Click(object sender, RoutedEventArgs e)
        {
            RentWindow window = new RentWindow(currentVechicle, currentUser);
            window.ShowDialog();

            LoadVehicleInfo();

            NavigationService.GoBack();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)NavigationService.GoBack();
        }

        private void WorkButton_Click(object sender, RoutedEventArgs e)
        {
            Window window = new WorkWithScooterWindow(currentUser, currentVechicle);
            window.Show();
        }

    }
}
