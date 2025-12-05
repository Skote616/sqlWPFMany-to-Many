using sqlWPF.Data;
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

namespace sqlWPF.Pages
{
    /// <summary>
    /// Логика взаимодействия для GroupsPage.xaml
    /// </summary>
    public partial class GroupsPage : Page
    {
        bool isEdit = false;
        public InterestGroupService service { get; set; } = new();
        public InterestGroup? group { get; set; } = null;
        
        public GroupsPage()
        {
            service.GetAll();
            DataContext = group;
            InitializeComponent();
        }

        private void go_form(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new NewGroupPage(isEdit));
        }
        
        private void newUserAtGroup (object sender, RoutedEventArgs e)
        {
            if (group == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }
            else
            {
                NavigationService.Navigate(new ViewAllUsers(group));
            }
        }

        private void remove(object sender, RoutedEventArgs e)
        {
            if (group == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }
            if (MessageBox.Show("Вы действительно хотите удалить запись?", "Удалить?",
            MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(group);
            }
            service.GetAll( );
        }

        private void goback(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Edit(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ViewAllUsers(group));
            /*isEdit = true;
            NavigationService.Navigate(new NewGroupPage(isEdit,group));*/
        }
    }
}
