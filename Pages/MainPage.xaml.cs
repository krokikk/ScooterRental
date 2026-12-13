using Mapsui.UI.Wpf;
using Mapsui.Utilities;
using ScooterRental.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using Mapsui.Projection;

using Mapsui.Layers;
using Mapsui.Providers;
using Mapsui.Geometries;
using Mapsui.Styles;
using System.Data.Entity;
using System.IO;
using System.Windows.Threading;
using Mapsui.Extensions;


namespace ScooterRental.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        private User currentUser;

        private MapControl mapControl;
        private DispatcherTimer mapTimer;

        private class VehicleMarker
        {
            public Button Button { get; set; }
            public double X { get; set; }
            public double Y { get; set; }
            public string TypeName { get; set; }

            public int Position { get; set; }
            public int Total { get; set; }
        }

        private List<VehicleMarker> vehicleMarkers = new List<VehicleMarker>();


        public MainPage(User user)
        {
            InitializeComponent();

            Unloaded += (s, e) =>
            {
                StopMapTimer();
            };
            Loaded += (s, e) =>
            {
                if (mapTimer != null)
                {
                    mapTimer.Start();
                }      
            };
            currentUser = user;

            mapControl = new MapControl();
            var map = new Mapsui.Map();

            // Загружаем карту
            map.Layers.Add(OpenStreetMap.CreateTileLayer());
            mapControl.Map = map;

            var scooterImage = new BitmapImage(new Uri("pack://application:,,,/Images/scooter.png"));

            var bikeImage = new BitmapImage( new Uri("pack://application:,,,/Images/bike.png"));

            var vehicles = Core.Context.Vechicles.Include("Parking").Include("Vechicles_Types").ToList();

            foreach (var vehicle in vehicles)
            {
                var groups = vehicleMarkers.GroupBy(m => new
                {
                    m.X,
                    m.Y
                });

                foreach (var group in groups)
                {
                    int total = group.Count();
                    int position = 0;

                    foreach (var marker in group)
                    {
                        marker.Position = position;
                        marker.Total = total;
                        position++;
                    }
                }
                if (vehicle.Parking == null ||
                    !vehicle.Parking.Latitude.HasValue ||
                    !vehicle.Parking.Longitude.HasValue)
                    continue;

                string typeName = vehicle.Vechicles_Types?.Type_name ?? "";

                ImageSource imageSource = null;

                if (typeName.IndexOf("самокат",
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    imageSource = scooterImage;
                }
                else if (typeName.IndexOf("велосипед",
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    imageSource = bikeImage;
                }

                if (imageSource == null)
                    continue;

                var point = SphericalMercator.FromLonLat((double)vehicle.Parking.Longitude.Value, (double)vehicle.Parking.Latitude.Value);

                var image = new Image
                {
                    Source = imageSource,
                    Width = 30,
                    Stretch = Stretch.Uniform
                };

                var button = new Button
                {
                    Content = image,
                    Width = 30,
                    Padding = new Thickness(2),
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    ToolTip = typeName + " №" + vehicle.ID,
                    Cursor = System.Windows.Input.Cursors.Hand
                };

                int vehicleId = vehicle.ID;

                button.Click += (s, e) =>
                {
                    OpenScooterPage(vehicleId);
                };

                MapOverlay.Children.Add(button);

                vehicleMarkers.Add(new VehicleMarker
                {
                    Button = button,
                    X = point.X,
                    Y = point.Y,
                    TypeName = typeName
                });
            }

            // Центрируем карту
            var center = SphericalMercator.FromLonLat(37.500342, 55.849640);

            mapControl.Loaded += (s, e) =>
            {
                mapControl.Navigator.NavigateTo(center, 3, 0);

                Dispatcher.BeginInvoke(new Action(UpdateVehicleButtonPositions));
            };

            mapTimer = new DispatcherTimer();
            mapTimer.Interval = TimeSpan.FromMilliseconds(100);

            mapTimer.Tick += (s, e) =>
            {
                UpdateVehicleButtonPositions();
            };

            mapTimer.Start();

            MapHost.Children.Add(mapControl);
        }



        // переход на страницу профиля
        private void ProfileClick(object sender, RoutedEventArgs e)
        {
            if (currentUser.RoleID == 1)
            {
                NavigationService.Navigate(new AdminPage(currentUser));
            }
            else if (currentUser.RoleID == 3)
            {
                NavigationService.Navigate(new WorkerPage(currentUser));
            }
            else
            {
                NavigationService.Navigate(new ProfilePage(currentUser));
            }
        }

        // переключение темы
        private void ChangeTheme_Click(object sender, RoutedEventArgs e)
        {
            Themes.ChangeTheme();
        }

        private void OpenScooterPage(int vehicleId)
        {
            var vehicle = Core.Context.Vechicles
                .FirstOrDefault(v => v.ID == vehicleId);

            if (vehicle == null)
            {
                MessageBox.Show("Транспорт не найден!");
                return;
            }

            NavigationService.Navigate(new ScooterPage(currentUser, vehicle));
            
        }


        private void UpdateVehicleButtonPositions()
        {
            if (mapControl == null ||
                MapOverlay.ActualWidth == 0 ||
                MapOverlay.ActualHeight == 0)
                return;

            var viewport = mapControl.Viewport;

            double centerX = viewport.Center.X;
            double centerY = viewport.Center.Y;
            double resolution = viewport.Resolution;


            foreach (var marker in vehicleMarkers)
            {
                double x = (marker.X - centerX) / resolution
                           + viewport.Width / 2;

                double y = (centerY - marker.Y) / resolution
                           + viewport.Height / 2;

                if (marker.Total > 1)
                {
                    double radius = 35;

                    double angle = 2 * Math.PI * marker.Position / marker.Total;

                    x += radius * Math.Cos(angle);
                    y += radius * Math.Sin(angle);
                }

                Canvas.SetLeft( marker.Button, x - marker.Button.Width / 2);

                Canvas.SetTop( marker.Button, y - marker.Button.Height / 2);

                marker.Button.Visibility =
                    x >= -50 &&
                    y >= -50 &&
                    x <= MapOverlay.ActualWidth + 50 &&
                    y <= MapOverlay.ActualHeight + 50 ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        // кнопки самокатов
        private void ChooseClick1(object sender, RoutedEventArgs e)
        {
            OpenScooterPage(1);
        }

        private void ChooseClick2(object sender, RoutedEventArgs e)
        {
            OpenScooterPage(2);
        }

        private void ChooseClick3(object sender, RoutedEventArgs e)
        {
            OpenScooterPage(3);
        }

        private void ChooseClick4(object sender, RoutedEventArgs e)
        {
            OpenScooterPage(4);
        }

        private void ChooseClick5(object sender, RoutedEventArgs e)
        {
            OpenScooterPage(6);
        }

        private void ChooseClick6(object sender, RoutedEventArgs e)
        {
            OpenScooterPage(5);
        }

        private void ChooseClick7(object sender, RoutedEventArgs e)
        {
            OpenScooterPage(8);
        }

        private void ChooseClick8(object sender, RoutedEventArgs e)
        {
            OpenScooterPage(9);
        }

        private void ChooseClick9(object sender, RoutedEventArgs e)
        {
            OpenScooterPage(7);
        }

        private void ChooseClick10(object sender, RoutedEventArgs e)
        {
            OpenScooterPage(10);
        }

        // выбор типа транспорта

        private void ChooseCB_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (ChooseCB.SelectedItem == null)
                return;

            string selectedType =
                (ChooseCB.SelectedItem as ComboBoxItem)?.Content.ToString();

            foreach (var marker in vehicleMarkers)
            {
                if (selectedType == "Все")
                {
                    marker.Button.Visibility = Visibility.Visible;
                }
                else if (selectedType == "Электросамокаты")
                {
                    marker.Button.Visibility =
                        marker.TypeName.IndexOf("самокат",
                        StringComparison.OrdinalIgnoreCase) >= 0
                            ? Visibility.Visible
                            : Visibility.Collapsed;
                }
                else if (selectedType == "Электровелосипеды")
                {
                    marker.Button.Visibility =
                        marker.TypeName.IndexOf("велосипед",
                        StringComparison.OrdinalIgnoreCase) >= 0
                            ? Visibility.Visible
                            : Visibility.Collapsed;
                }
            }

            UpdateVehicleButtonPositions();
        }

        private void StopMapTimer()
        {
            if (mapTimer != null)
            {
                mapTimer.Stop();
                mapTimer = null;
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы действительно хотите выйти?", "Подтверждение выхода", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                NavigationService.Navigate(new AuthPage());
            }
        }
    }
}
