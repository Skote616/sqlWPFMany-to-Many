using sqlWPF.Data;
using sqlWPF.Pages;
using sqlWPF.Service;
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

namespace sqlWPF.Lists
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {

        public UserService service { get; set; } = new( );
        public User? user { get; set; } = null;

        public MainPage ()
        {
            InitializeComponent();
            service.GetAll();
        }

        private void go_form (object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ChangeDBPage());
        }

        public void Edit (object sender, EventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите элемент из списка!");
                return;
            }
            NavigationService.Navigate(new ChangeDBPage(user));
            service.GetAll();
        }

        private void remove(object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }
            if (MessageBox.Show("Вы действительно хотите удалить запись?", "Удалить?",
            MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(user);
            }
            service.GetAll();
        }

        private void profile (object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите элемент из списка!");
                return;
            }
            else
            {
                if (user.UserProfile == null) { user.UserProfile = new( ); NavigationService.Navigate(new UserProfilePage(user)); }
                else
                    NavigationService.Navigate(new UserProfilePage(user));
            }
        }

        private void gorole (object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ViewRole());
        }

        private void interests(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GroupsPage());
        }
    }
}
