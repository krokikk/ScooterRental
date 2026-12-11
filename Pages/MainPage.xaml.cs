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
using System.Windows.Shapes;

namespace ScooterRental.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        private User currentUser;

        public MainPage(User user)
        {
            InitializeComponent();
            currentUser = user;

            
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

        // кнопки самокатов
        private void ChooseClick1(object sender, RoutedEventArgs e)
        {
            var scooter1 = Core.Context.Vechicles.FirstOrDefault(u => u.ID == 1);
            RentWindow window = new RentWindow(scooter1);
            window.Show();
        }

        private void ChooseClick2(object sender, RoutedEventArgs e)
        {
            var bike1 = Core.Context.Vechicles.FirstOrDefault(u => u.ID == 2);
            RentWindow window = new RentWindow(bike1);
            window.Show();
        }

        private void ChooseClick3(object sender, RoutedEventArgs e)
        {
            var scooter2 = Core.Context.Vechicles.FirstOrDefault(u => u.ID == 3);
            RentWindow window = new RentWindow(scooter2);
            window.Show();
        }

        private void ChooseClick4(object sender, RoutedEventArgs e)
        {
            var scooter3 = Core.Context.Vechicles.FirstOrDefault(u => u.ID == 4);
            RentWindow window = new RentWindow(scooter3);
            window.Show();
        }
        private void ChooseClick5(object sender, RoutedEventArgs e)
        {
            var bike2 = Core.Context.Vechicles.FirstOrDefault(u => u.ID == 6);
            RentWindow window = new RentWindow(bike2);
            window.Show();
        }
        private void ChooseClick6(object sender, RoutedEventArgs e)
        {
            var scooter4 = Core.Context.Vechicles.FirstOrDefault(u => u.ID == 5);
            RentWindow window = new RentWindow(scooter4);
            window.Show();
        }

        private void ChooseClick7(object sender, RoutedEventArgs e)
        {
            var scooter2 = Core.Context.Vechicles.FirstOrDefault(u => u.ID == 8);
            RentWindow window = new RentWindow(scooter2);
            window.Show();
        }

        private void ChooseClick8(object sender, RoutedEventArgs e)
        {
            var scooter3 = Core.Context.Vechicles.FirstOrDefault(u => u.ID == 9);
            RentWindow window = new RentWindow(scooter3);
            window.Show();
        }
        private void ChooseClick9(object sender, RoutedEventArgs e)
        {
            var bike2 = Core.Context.Vechicles.FirstOrDefault(u => u.ID == 7);
            RentWindow window = new RentWindow(bike2);
            window.Show();
        }
        private void ChooseClick10(object sender, RoutedEventArgs e)
        {
            var scooter4 = Core.Context.Vechicles.FirstOrDefault(u => u.ID == 10);
            RentWindow window = new RentWindow(scooter4);
            window.Show();
        }

        // выбор типа транспорта
        private void ChooseCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ChooseCB.SelectedItem == null)
                return;

            string selectedType = (ChooseCB.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (selectedType == "Все")
            {
                Scooter1.Visibility = Visibility.Visible;
                Scooter2.Visibility = Visibility.Visible;
                Scooter3.Visibility = Visibility.Visible;
                Scooter4.Visibility = Visibility.Visible;
                Scooter5.Visibility = Visibility.Visible;
                Scooter6.Visibility = Visibility.Visible;

                Bike1.Visibility = Visibility.Visible;
                Bike2.Visibility = Visibility.Visible;
                Bike3.Visibility = Visibility.Visible;
                Bike4.Visibility = Visibility.Visible;
            }
            else if (selectedType == "Электросамокаты")
            {
                Scooter1.Visibility = Visibility.Visible;
                Scooter2.Visibility = Visibility.Visible;
                Scooter3.Visibility = Visibility.Visible;
                Scooter4.Visibility = Visibility.Visible;
                Scooter5.Visibility = Visibility.Visible;
                Scooter6.Visibility = Visibility.Visible;

                Bike1.Visibility = Visibility.Collapsed;
                Bike2.Visibility = Visibility.Collapsed;
                Bike3.Visibility = Visibility.Collapsed;
                Bike4.Visibility = Visibility.Collapsed;
            }
            else if (selectedType == "Электровелосипеды")
            {
                Scooter1.Visibility = Visibility.Collapsed;
                Scooter2.Visibility = Visibility.Collapsed;
                Scooter3.Visibility = Visibility.Collapsed;
                Scooter4.Visibility = Visibility.Collapsed;
                Scooter5.Visibility = Visibility.Collapsed;
                Scooter6.Visibility = Visibility.Collapsed;

                Bike1.Visibility = Visibility.Visible;
                Bike2.Visibility = Visibility.Visible;
                Bike3.Visibility = Visibility.Visible;
                Bike4.Visibility = Visibility.Visible;
            }
        
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }
    }
}
