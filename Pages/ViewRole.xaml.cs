using Microsoft.IdentityModel.Tokens;
using sqlWPF.Data;
using sqlWPF.Service;
using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для ViewRole.xaml
    /// </summary>
    public partial class ViewRole :Page
    {
        public RolesServices service { get; set; } = new( );
        public Role? current { get; set; } = null;

        public ViewRole ()
        {
            InitializeComponent( );
        }
        private void back (object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack( );
        }

        private void Show (object sender, RoutedEventArgs e)
        {
            current = (Role?) roleCombo.SelectedItem;
            rolesList.Items.Clear( );
            if (!current.Users.IsNullOrEmpty( )) { 
                foreach (var t in current.Users)
                {
                    rolesList.Items.Add( t.Name );
                }
            }
            else
            {
                MessageBox.Show($"Пользователей с ролью '{current.Title}' не найдено");
            }
        }
    }
}
