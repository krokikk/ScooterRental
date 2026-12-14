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
    /// Логика взаимодействия для SubPage.xaml
    /// </summary>
    public partial class SubPage : Page
    {
        private User currentUser;
        public SubPage(User user)
        {
            InitializeComponent();

            currentUser = user;

            SubscriptionsLB.ItemsSource = Core.Context.Subscription
                .OrderBy(s => s.ID)
                .ToList();

            SubscriptionsLB.SelectedItem =
                SubscriptionsLB.Items
                .Cast<Subscription>()
                .FirstOrDefault(s => s.ID == currentUser.SubID);
        }

        private void SubscriptionsLB_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                Subscription selected =
                    SubscriptionsLB.SelectedItem as Subscription;

                if (selected == null)
                    return;

                NameTB.Text = selected.Name;
                SaleTB.Text = "Скидка на аренду: " + selected.Sale + "%";
            PriceTB.Text = "Стоимость за месяц: " + string.Format("{0:0.00} ₽", selected.Price);
        }

        private void BuyButton_Click(object sender, RoutedEventArgs e)
            {
                Subscription selected = SubscriptionsLB.SelectedItem as Subscription;

                if (selected == null)
                {
                    MessageBox.Show("Выберите подписку!");
                    return;
                }

                if (selected != null && selected.ID == 5 && currentUser.RoleID != 3)
                {
                    MessageBox.Show("Это подписка только для сотрудников компании!");
                    return;
                }

            var result = MessageBox.Show(
                    "Оформить подписку?" + selected.Name,
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                    return;

                try
                {
                    User dbUser = Core.Context.User
                        .FirstOrDefault(u => u.ID == currentUser.ID);

                    if (dbUser == null)
                    {
                        MessageBox.Show("Пользователь не найден!");
                        return;
                    }

                    dbUser.SubID = selected.ID;
                    Core.Context.SaveChanges();

                    currentUser.SubID = selected.ID;

                    MessageBox.Show("Подписка успешно оформлена!");

                    if (NavigationService != null &&
                        NavigationService.CanGoBack)
                        NavigationService.GoBack();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("Ошибка оформления подписки: " + ex.Message);
                }
            NavigationService.Navigate(new ProfilePage(currentUser));
        }

            private void BackButton_Click(object sender, RoutedEventArgs e)
            {
                if (NavigationService != null &&
                    NavigationService.CanGoBack)
                    NavigationService.GoBack();
            }
        }
    }

