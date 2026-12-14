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
    /// Логика взаимодействия для BlockWindow.xaml
    /// </summary>
    public partial class BlockWindow : Window
    {
        public User currentUser;
        public BlockWindow(User user)
        {
            InitializeComponent();
            currentUser = user;
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Window window = new RequestForUnblockingWindow(currentUser);
            window.Show();
            this.Close();
            
        }
    }
}
