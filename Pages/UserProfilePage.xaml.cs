using Microsoft.Win32;
using sqlWPF.Data;
using sqlWPF.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для UserProfilePage.xaml
    /// </summary>
    public partial class UserProfilePage :Page
    {
        private UserProfile _profile=new();
        private UserService _service = new( );
        private InterestGroupService Inservice = new( );
        private UserInterestGroupService _usservice = new( );
        private User _user = new();


    
        public UserProfilePage (User user)
        {
            InitializeComponent( );
            _user = user;
            _profile = user.UserProfile;
            _usservice.GetAll( );
            Inservice.GetAll( );
            _service.GetGroups(user);
            listGroups.DataContext=user;
            DataContext = _profile;

        }

        private void goBack (object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack( );
        }

        private void save (object sender, RoutedEventArgs e)
        {
            _service.Commit( );
            _service.GetAll( );
            NavigationService.GoBack( );
        }
        
        private void selectPhoto (object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog( );
            openFileDialog.Filter = "Images(*.jpg)|*.jpg|All files(*.*)|*.*";
            if (openFileDialog.ShowDialog( ) == true)
                _profile.AvatarUrl = openFileDialog.FileName;
        }

        private void userToGroup (object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UserToGroupPage(_user));
        }

        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
