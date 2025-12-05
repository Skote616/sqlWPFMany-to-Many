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

namespace sqlWPF.Lists
{
    /// <summary>
    /// Логика взаимодействия для ChangeDBPage.xaml
    /// </summary>
    public partial class ChangeDBPage : Page
    {
        private UserService _service = new( );
        private User _user = new User( );
        public bool isEdit = false;
        public ChangeDBPage(User? _editUser = null)
        {
            InitializeComponent();
            if (_editUser != null)
            {
                _user = _editUser;
                isEdit = true;
            }
            if (_user.UserProfile == null)
                _user.UserProfile = new( );
            DataContext = _user;
        }

        private void back (object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void save (object sender, RoutedEventArgs e)
        {
            if (isEdit)
            {
                _service.Commit( );
            }
            else
            {
                _service.Add(_user);
              
            }
            _service.GetAll();
            NavigationService.GoBack( );
            
        }
    }
}
