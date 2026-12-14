using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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
    public partial class RedactWindow : Window
    {
        private User currentUser;
        private bool isNewUser;

        public RedactWindow(User user)
        {
            InitializeComponent();


            isNewUser = user == null;

            if (isNewUser)
            {
                currentUser = new User();

                DataContext = currentUser;

                RoleCB.ItemsSource = Core.Context.Roles.ToList();
                SubCB.ItemsSource = Core.Context.Subscription.ToList();

                BlockCB.IsChecked = false;
                IsFineCB.IsChecked = false;
                FineSumTB.Text = "0";

                PhoneTB.Text = "+7";

                return;
            }

            currentUser = Core.Context.User
                .FirstOrDefault(u => u.ID == user.ID);

            if (currentUser == null)
            {
                MessageBox.Show("Пользователь не найден в базе!");
                Close();
                return;
            }

            LoadUser();
        }

        private void LoadUser()
        {
            DataContext = currentUser;

            PhoneTB.Text = currentUser.Phone_number;

            RoleCB.ItemsSource = Core.Context.Roles.ToList();
            RoleCB.SelectedValue = currentUser.RoleID;

            SubCB.ItemsSource = Core.Context.Subscription.ToList();
            SubCB.SelectedValue = currentUser.SubID;

            IsFineCB.IsChecked = currentUser.IsFine;
            FineSumTB.Text = currentUser.FineSum.ToString();

            BlockCB.IsChecked = !currentUser.UserStatus;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FIOTB.Text) ||
                string.IsNullOrWhiteSpace(LoginTB.Text) ||
                string.IsNullOrWhiteSpace(PhoneTB.Text))
            {
                MessageBox.Show("Есть пустые поля");
                return;
            }

            if (isNewUser && string.IsNullOrWhiteSpace(PasswordPB.Password))
            {
                MessageBox.Show("Введите пароль!");
                return;
            }

            if (isNewUser && AgeDP.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату рождения!");
                return;
            }

            if (isNewUser && Core.Context.User.Any(u => u.Login == LoginTB.Text))
            {
                MessageBox.Show("Такой логин уже существует!");
                return;
            }

            if (RoleCB.SelectedValue == null || SubCB.SelectedValue == null)
            {
                MessageBox.Show("Выберите роль и подписку!");
                return;
            }

            decimal fineSum = 0;

            if (IsFineCB.IsChecked == true)
            {
                if (!decimal.TryParse(FineSumTB.Text, out fineSum) || fineSum <= 0)
                {
                    MessageBox.Show("Введите корректную сумму штрафа");
                    return;
                }
            }

            currentUser.FIO = FIOTB.Text;
            currentUser.Login = LoginTB.Text;
            currentUser.Phone_number = PhoneTB.Text;

            currentUser.UserStatus = !(BlockCB.IsChecked ?? false);

            currentUser.RoleID = (int)RoleCB.SelectedValue;
            currentUser.SubID = (int)SubCB.SelectedValue;

            currentUser.IsFine = IsFineCB.IsChecked == true;
            currentUser.FineSum = fineSum;

            if (!string.IsNullOrWhiteSpace(PasswordPB.Password))
            {
                currentUser.Password = GetHash(PasswordPB.Password);
            }

            if (isNewUser)
            {
                currentUser.Age = AgeDP.SelectedDate.Value;
                Core.Context.User.Add(currentUser);
            }

            Core.Context.SaveChanges();

            MessageBox.Show(isNewUser
                ? "Пользователь успешно добавлен!"
                : "Данные пользователя сохранены!");

            Close();
        }

        // проверка ввода телефона
        private void PhoneTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(c => char.IsDigit(c) || c == '+');
        }
        // проверка ввода фио
        private void FioTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(c => char.IsLetter(c));
        }

        public static string GetHash(String password)
        {
            using (var hash = SHA1.Create())
            {
                return
                string.Concat(hash.ComputeHash(Encoding.UTF8.GetBytes(password)).Select(x =>
                x.ToString("X2")));
            }
        }
    }
}


