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
    public partial class ReviewWindow : Window
    {
        public User currentUser;
        private Vechicles currentVechicle;

        public ReviewWindow(User user, Vechicles vechicles)
        {
            InitializeComponent();

            currentUser = user;
            currentVechicle = vechicles;
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, выбрана ли оценка
            if (ScooterRatingCB.SelectedIndex < 0)
            {
                MessageBox.Show("Пожалуйста, поставьте оценку самокату!");
                return;
            }

            // Проверяем наличие пользователя и транспорта
            if (currentUser == null || currentVechicle == null)
            {
                MessageBox.Show("Не удалось определить пользователя или транспорт!");
                return;
            }

            try
            {
                int rating = ScooterRatingCB.SelectedIndex + 1;
                string comment = TripCommentTB.Text.Trim();

                Review review = new Review
                {
                    UserID = currentUser.ID,
                    VechiclesID = currentVechicle.ID,
                    Rate = rating,
                    Text = comment,
                    Answer = null
                };

                Core.Context.Review.Add(review);
                Core.Context.SaveChanges();

                MessageBox.Show(
                    "Ваш отзыв успешно сохранён!",
                    "Отзыв",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить отзыв: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();

        }
    }
}
