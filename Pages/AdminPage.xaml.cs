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
using ScooterRental.Classes;


namespace ScooterRental.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        public User currentUser;
        public AdminPage(User user)
        {
            InitializeComponent();
            currentUser = user;

            LoadUser();
            LoadReviews();
            LoadRequests();
        }


        private void LoadUser()
        {
            var admin = Core.Context.User.FirstOrDefault(u => u.Login == currentUser.Login);
            DataContext = admin;

            var user = Core.Context.User.Where(r => r.RoleID == 2 || r.RoleID == 3).ToList();
            LBUser.ItemsSource = user;
        }

        private void LoadReviews()
        {
            var review = Core.Context.Review.ToList();
            LBReview.ItemsSource = review;
        }

        private void LeaveButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы действительно хотите выйти?", "Подтверждение выхода", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                NavigationService.Navigate(new RegPage());
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is User selectedUser)
            {
                RedactWindow window = new RedactWindow(selectedUser);
                window.ShowDialog();

                LoadUser();
            }
        }


        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ReportPage());
        }

        private bool exitConfirmed = false;
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (exitConfirmed)
            {
                return;
            }

            MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить пользователя?", "Подтверждение выхода", MessageBoxButton.YesNo, MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                var btn = sender as Button;
                var user = btn.DataContext as User;
                User delUser = Core.Context.User.FirstOrDefault(u => u.ID == user.ID);
                if (delUser != null)
                {
                    if (delUser.RoleID == 2)
                    {
                        var del = Core.Context.Review.Where(u => u.UserID == user.ID).ToList();
                        foreach (var item in del)
                        {
                            Core.Context.Review.Remove(item);
                        }
                        var del2 = Core.Context.Rentals.Where(u => u.UserID == user.ID).ToList();
                        foreach (var item in del2)
                        {
                            Core.Context.Rentals.Remove(item);
                        }

                        Core.Context.User.Remove(delUser);
                        Core.Context.SaveChanges();
                        LoadUser();
                    }
                    if (delUser.RoleID == 3)
                    {
                        var del = Core.Context.Maintenance.Where(u => u.UserID == user.ID).ToList();
                        foreach (var item in del)
                        {
                            Core.Context.Maintenance.Remove(item);
                        }

                        Core.Context.User.Remove(delUser);
                        Core.Context.SaveChanges();
                        LoadUser();
                    }
                }
            }
            else
            {
                return;
            }

        }
        private void LoadRequests()
        {
            LBRequests.ItemsSource = Core.Context.UnblockRequests.Include("User").Where(r => r.RequestStatus == "Ожидает").OrderByDescending(r => r.RequestDate).ToList();
        }

        private void RejectRequest_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            UnblockRequests request = button?.DataContext as UnblockRequests;

            if (request == null) return;

            MessageBoxResult result = MessageBox.Show(
                "Отклонить заявку пользователя?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                request.RequestStatus = "Отклонена";

                Core.Context.SaveChanges();

                MessageBox.Show("Заявка отклонена!");

                LoadRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void ApproveRequest_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            UnblockRequests request = button?.DataContext as UnblockRequests;

            if (request == null) return;

            MessageBoxResult result = MessageBox.Show(
                "Одобрить заявку и разблокировать пользователя?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                User user = Core.Context.User
                    .FirstOrDefault(u => u.ID == request.UserID);

                if (user == null)
                {
                    MessageBox.Show("Пользователь не найден!");
                    return;
                }

                user.UserStatus = true;
                request.RequestStatus = "Одобрена";

                Core.Context.SaveChanges();

                MessageBox.Show("Пользователь успешно разблокирован!");

                LoadRequests();
                LoadUser();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            Themes.ChangeTheme();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            RedactWindow window = new RedactWindow(null);
            window.ShowDialog();
            LoadUser();

        }

    }
}
