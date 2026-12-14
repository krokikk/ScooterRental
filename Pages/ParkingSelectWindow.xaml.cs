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
    /// Логика взаимодействия для ParkingSelectWindow.xaml
    /// </summary>
    public partial class ParkingSelectWindow : Window
    {
        public Parking SelectedParking { get; private set; }

        public ParkingSelectWindow()
        {
            InitializeComponent();

            ParkingCB.ItemsSource = Core.Context.Parking
                .Where(p => p.Latitude.HasValue &&
                            p.Longitude.HasValue)
                .OrderBy(p => p.Name)
                .ToList();

            if (ParkingCB.Items.Count > 0)
                ParkingCB.SelectedIndex = 0;
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            SelectedParking = ParkingCB.SelectedItem as Parking;

            if (SelectedParking == null)
            {
                MessageBox.Show("Выберите парковку!");
                return;
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
