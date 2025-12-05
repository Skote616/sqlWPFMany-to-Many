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
    /// Логика взаимодействия для ViewAllUsers.xaml
    /// </summary>
    public partial class ViewAllUsers :Page
    {
        public InterestGroupService service { get; set; } = new( );
        UserInterestGroup UserInterestGroup { get; set; }= new( );

        InterestGroup Group { get; set; } = new();

        public ViewAllUsers (InterestGroup group)
        {
            service.GetAll( );
            InitializeComponent( );
            DataContext = UserInterestGroup;
            usersListView.DataContext = group;
            service.GetUsers(group);
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
