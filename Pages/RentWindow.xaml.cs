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

            bool vehicleIsBusy = Core.Context.Rentals.Any(r =>
                r.VechicleID == currentVehicle.ID && r.PayStatusID == 6);

            if (vehicleIsBusy)
            {
                MessageBox.Show("Этот транспорт уже используется!");
                return;
            }

            startTime = DateTime.Now;

            int tariffID = GetTariffID(startTime);

            currentTariff = Core.Context.Tariffs
                .FirstOrDefault(t => t.ID == tariffID);

            if (currentTariff == null)
            {
                MessageBox.Show("Не удалось найти тариф!");
                return;
            }

            currentSubscription = Core.Context.Subscription
                .FirstOrDefault(s => s.ID == currentUser.SubID);

            if (currentSubscription == null)
            {
                MessageBox.Show("Не удалось определить вашу подписку!");
                return;
            }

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

            StartButton.IsEnabled = false;
            FinishButton.IsEnabled = true;

            TariffTB.Text = "Тариф №" + currentTariff.ID +
                ": " + currentTariff.Sum + " ₽/мин, старт " +
                currentTariff.Start_cost + " ₽";

            SubscriptionTB.Text = "Подписка: " +
                currentSubscription.Name + " (скидка " +
                currentSubscription.Sale + "%)";

            UpdateDisplay();

            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateDisplay();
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

            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите завершить поездку?",
                "Завершение поездки",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            DateTime endTime = DateTime.Now;
            TimeSpan elapsed = endTime - startTime;

            decimal finalCost = CalculateCost(elapsed);

            currentRental.End_time = endTime;
            currentRental.Sum = finalCost;

            currentRental.PayStatusID = 7;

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

            MessageBox.Show("Поездка завершена!\n\n" + "Продолжительность: " + TimerTB.Text + "\nИтоговая стоимость: " + finalCost.ToString("0.00") + " ₽",
                "Готово", MessageBoxButton.OK, MessageBoxImage.Information);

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
    }
}

