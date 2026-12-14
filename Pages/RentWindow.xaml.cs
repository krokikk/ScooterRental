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
using System.ComponentModel;
using System.Windows.Threading;


namespace ScooterRental.Pages

{
    public partial class RentWindow : Window
    {
        private Vechicles currentVehicle;
        private User currentUser;
        private Tariffs currentTariff;
        private Subscription currentSubscription;
        private Rentals currentRental;

        private DispatcherTimer timer;
        private DateTime startTime;

        private bool isFinished = false;
        private int appliedEnergyLoss = 0;

        public RentWindow(Vechicles vehicle, User user)
        {
            InitializeComponent();

            currentVehicle = vehicle;
            currentUser = user;

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            FinishButton.IsEnabled = false;

            Closing += RentWindow_Closing;

            if (currentVehicle == null || currentUser == null)
            {
                MessageBox.Show("Не удалось загрузить данные пользователя или транспорта.");
                Close();
                return;
            }
            startTime = DateTime.Now;
            GetTariffID(startTime);

            int tariffID = GetTariffID(startTime);

            currentTariff = Core.Context.Tariffs.FirstOrDefault(t => t.ID == tariffID);

            if (currentTariff == null)
            {
                MessageBox.Show("Не удалось найти тариф!");
                return;
            }

            currentSubscription = Core.Context.Subscription.FirstOrDefault(s => s.ID == currentUser.SubID);

            if (currentSubscription == null)
            {
                MessageBox.Show("Не удалось определить вашу подписку!");
                return;
            }

            TariffTB.Text = "Тариф №" + currentTariff.ID +
                ": " + currentTariff.Sum + " ₽/мин, старт " +
                currentTariff.Start_cost + " ₽";

            SubscriptionTB.Text = "Подписка: " +
                currentSubscription.Name + " (скидка " +
                currentSubscription.Sale + "%)";

        }

        private int GetTariffID(DateTime time)
        {
            int hour = time.Hour;

            if (hour >= 6 && hour < 10)
                return 1;

            if (hour >= 10 && hour < 14)
                return 2;

            if (hour >= 14 && hour < 18)
                return 3;

            if (hour >= 18 && hour < 21)
                return 4;

            if (hour >= 21)
                return 5;

            return 6;
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            bool hasActiveRental = Core.Context.Rentals.Any(r =>
                r.UserID == currentUser.ID && r.PayStatusID == 6);

            if (hasActiveRental)
            {
                MessageBox.Show("У вас уже есть активная поездка!");
                return;
            }

            if (currentVehicle.Energy <= 5)
            {
                MessageBox.Show(
                    "Недостаточно заряда для поездки! Заряд самоката должен быть не менее 5%.",
                    "Низкий заряд",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                StartButton.IsEnabled = false;
                FinishButton.IsEnabled = false;
                return;
            }

            bool vehicleIsBusy = Core.Context.Rentals.Any(r =>
                r.VechicleID == currentVehicle.ID && r.PayStatusID == 6);

            if (vehicleIsBusy)
            {
                MessageBox.Show("Этот транспорт уже используется!");
                return;
            }
            startTime = DateTime.Now;
            appliedEnergyLoss = 0;
            currentRental = new Rentals
            {
                UserID = currentUser.ID,
                VechicleID = currentVehicle.ID,
                Start_time = startTime,
                End_time = startTime,
                TarifID = currentTariff.ID,
                Sum = CalculateCost(TimeSpan.Zero),
                PayStatusID = 6
            };

            StartButton.IsEnabled = false;
            FinishButton.IsEnabled = true;

            try
            {
                Core.Context.Rentals.Add(currentRental);
                Core.Context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при начале поездки: " + ex.Message);
                return;
            }

            UpdateDisplay();

            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateDisplay();
            UpdateBatteryCharge();
        }

        private void UpdateDisplay()
        {
            TimeSpan elapsed = DateTime.Now - startTime;

            TimerTB.Text = string.Format(
                "{0:00}:{1:00}:{2:00}",
                (int)elapsed.TotalHours,
                elapsed.Minutes,
                elapsed.Seconds);

            decimal cost = CalculateCost(elapsed);

            SumTB.Text = cost.ToString("0.00") + " ₽";
        }

        private decimal CalculateCost(TimeSpan elapsed)
        {
            decimal minutes = (decimal)Math.Ceiling(
                Math.Max(0, elapsed.TotalMinutes));

            decimal cost = currentTariff.Start_cost +
                currentTariff.Sum * minutes;

            decimal discount = currentSubscription.Sale;

            cost = cost * (100m - discount) / 100m;

            return decimal.Round(cost, 2, MidpointRounding.AwayFromZero);
        }



        private void FinishButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentRental == null || isFinished)
                return;

            ParkingSelectWindow parkingWindow = new ParkingSelectWindow();

            if (parkingWindow.ShowDialog() != true)
                return;

            Parking selectedParking = parkingWindow.SelectedParking;

            if (selectedParking == null)
                return;

            DateTime endTime = DateTime.Now;
            TimeSpan elapsed = endTime - startTime;

            UpdateBatteryCharge();

            decimal finalCost = CalculateCost(elapsed);

            currentRental.End_time = endTime;
            currentRental.Sum = finalCost;
            currentRental.PayStatusID = 7;

            currentVehicle.ParkingID = selectedParking.ID;
            currentVehicle.Parking = selectedParking;

            try
            {
                Core.Context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при завершении поездки: " + ex.Message);
                return;
            }

            timer.Stop();
            isFinished = true;

            UpdateDisplay();

            StartButton.IsEnabled = false;
            FinishButton.IsEnabled = false;

            MessageBox.Show(
                "Поездка завершена!\n\n" +
                "Продолжительность: " + TimerTB.Text + "\n" +
                "Итоговая стоимость: " + finalCost.ToString("0.00") + " ₽\n" +
                "Новая парковка: " + selectedParking.Name,
                "Готово",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            ReviewWindow window = new ReviewWindow(currentUser, currentVehicle);
            window.ShowDialog();
        }


        private void RentWindow_Closing(object sender, CancelEventArgs e)
        {
            if (currentRental != null && !isFinished)
            {
                MessageBox.Show(
                    "Сначала завершите поездку!",
                    "Активная поездка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                e.Cancel = true;
            }
        }

        private void UpdateBatteryCharge()
        {
            if (currentRental == null || isFinished)
                return;

            int totalEnergyLoss = (int)Math.Floor((DateTime.Now - startTime).TotalMinutes / 2);

            int energyToRemove = totalEnergyLoss - appliedEnergyLoss;

            if (energyToRemove <= 0)
                return;

            currentVehicle.Energy = Math.Max(
                0,
                currentVehicle.Energy - energyToRemove);

            try
            {
                Core.Context.SaveChanges();
                appliedEnergyLoss = totalEnergyLoss;
            }
            catch (Exception ex)
            {
                currentVehicle.Energy += energyToRemove;

                MessageBox.Show("Не удалось обновить заряд самоката: " + ex.Message);
            }
        }
    }
}

