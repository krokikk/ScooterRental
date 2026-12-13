using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Forms.Integration;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ScooterRental.Pages
{
    public partial class DiagrammPage : System.Windows.Controls.Page
    {
        private Chart ChartPayments;

        public DiagrammPage()
        {
            InitializeComponent();

            ChartPayments = new Chart();

            ChartArea area = new ChartArea("Main");
            area.AxisX.Title = "Поездки пользователей";
            area.AxisY.Title = "Сумма поездки";
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -45;
            area.AxisY.Minimum = 0;

            ChartPayments.ChartAreas.Add(area);
            ChartPayments.Legends.Add(new Legend("MainLegend"));

            ChartHost.Child = ChartPayments;

            CmbDiagram.ItemsSource = new SeriesChartType[]
            {
                SeriesChartType.Column,
                SeriesChartType.Bar,
                SeriesChartType.Line,
                SeriesChartType.Pie,
                SeriesChartType.Doughnut
            };

            CmbDiagram.SelectedItem = SeriesChartType.Column;
        }

        private void UpdateChart(object sender, SelectionChangedEventArgs e)
        {
            if (CmbDiagram.SelectedItem == null)
                return;

            SeriesChartType chartType =
                (SeriesChartType)CmbDiagram.SelectedItem;

            ChartPayments.Series.Clear();

            Series series = new Series("Сумма поездок пользователей");
            series.ChartType = chartType;
            series.IsValueShownAsLabel = true;
            series.ChartArea = "Main";
            series.Legend = "MainLegend";

            ChartPayments.Series.Add(series);

            // Получаем поездки всех пользователей
            var trips = Core.Context.Rentals
                .Include("User")
                .ToList();

            // Группируем поездки по пользователям и суммируем стоимость
            var userPayments = trips
                .GroupBy(r => new
                {
                    r.UserID,
                    UserName = r.User != null
                        ? r.User.FIO
                        : "Неизвестный пользователь"
                })
                .Select(g => new
                {
                    UserName = g.Key.UserName,
                    TotalSum = g.Sum(r => r.Sum),
                    TripsCount = g.Count()
                })
                .OrderByDescending(g => g.TotalSum)
                .ToList();

            foreach (var user in userPayments)
            {
                int pointIndex = series.Points.AddXY(
                    user.UserName,
                    user.TotalSum
                );

                series.Points[pointIndex].ToolTip =
                    "Пользователь: " + user.UserName +
                    "\nКоличество поездок: " + user.TripsCount +
                    "\nОбщая сумма: " + user.TotalSum;
            }

            ChartPayments.Titles.Clear();

            ChartPayments.Titles.Add(
                "Общая сумма поездок по пользователям"
            );

            if (userPayments.Count == 0)
            {
                ChartPayments.Titles.Add("Поездок пока нет");
            }

            ChartPayments.ChartAreas["Main"].RecalculateAxesScale();
            ChartPayments.Invalidate();
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null &&
                NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}