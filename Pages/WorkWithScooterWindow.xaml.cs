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
    /// Логика взаимодействия для WorkWithScooterWindow.xaml
    /// </summary>
    public partial class WorkWithScooterWindow : Window
    {
        public User currentUser;
        public Vechicles currentVechicle;
        public WorkWithScooterWindow(User user, Vechicles vechicles)
        {
            InitializeComponent();
            currentVechicle = vechicles;

            if (currentVechicle == null)
            {
                MessageBox.Show("Транспорт не найден!");
                Close();
                return;
            }

            LoadVehicleInfo();
        }

        private void LoadVehicleInfo()
        {
            VehicleNameTB.Text = "Транспорт №" + currentVechicle.ID;

            VehicleTypeTB.Text =
                currentVechicle.Vechicles_Types?.Type_name ?? "Тип не найден";

            EnergyTB.Text = currentVechicle.Energy.ToString();

            StatusTB.Text = currentVechicle.Status
                ? "Статус: доступен"
                : "Статус: отключён";

            StatusButton.Content = currentVechicle.Status
                ? "Отключить транспорт"
                : "Вернуть в эксплуатацию";

            ParkingCB.ItemsSource = Core.Context.Parking
                .Where(p => p.Latitude.HasValue &&
                            p.Longitude.HasValue)
                .OrderBy(p => p.Name)
                .ToList();

            ParkingCB.SelectedItem = ParkingCB.Items
                .Cast<Parking>()
                .FirstOrDefault(p => p.ID == currentVechicle.ParkingID);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            int energy;

            if (!int.TryParse(EnergyTB.Text, out energy) ||
                energy < 0 || energy > 100)
            {
                MessageBox.Show("Введите заряд от 0 до 100!");
                return;
            }

            Parking selectedParking = ParkingCB.SelectedItem as Parking;

            if (selectedParking == null)
            {
                MessageBox.Show("Выберите парковку!");
                return;
            }

            try
            {
                currentVechicle.Energy = energy;
                currentVechicle.ParkingID = selectedParking.ID;

                Core.Context.SaveChanges();

                MessageBox.Show("Изменения успешно сохранены!");

                LoadVehicleInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void StatusButton_Click(object sender, RoutedEventArgs e)
        {
            currentVechicle.Status = !currentVechicle.Status;

            try
            {
                Core.Context.SaveChanges();

                LoadVehicleInfo();

                MessageBox.Show(currentVechicle.Status
                    ? "Транспорт возвращён в эксплуатацию!"
                    : "Транспорт отключён от аренды!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения статуса: " + ex.Message);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
