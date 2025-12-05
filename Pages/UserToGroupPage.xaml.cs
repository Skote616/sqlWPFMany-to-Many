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
    /// Логика взаимодействия для UserToGroupPage.xaml
    /// </summary>
    public partial class UserToGroupPage :Page
    {
        public InterestGroupService service { get; set; } = new( );

        public UserInterestGroupService uservice { get; set; } = new( );
        public InterestGroup? group { get; set; } = null;
        public User user { get; set; }=new();
        public UserInterestGroup userInterestGroup { get; set; } = new();
        public UserToGroupPage (User _user)
        {
            DataContext = this;
            user= _user;
            service.GetAll( );
            uservice.GetAll( );
            InitializeComponent( );
        }

        private void save (object sender, RoutedEventArgs e)
        {
            if (group != null)
            {
                if (ModeratorCheckBox.IsChecked == true)
                {
                    userInterestGroup.IsModerator = true;

                }
                else
                    userInterestGroup.IsModerator = false;

                foreach(var t in uservice.UsGroups)
                {
                    if(t.UserId == user.Id && t.GroupId==group.Id)
                    {
                        MessageBox.Show("Данный пользователь уже в этой группе");
                        return;
                    }
                }
                userInterestGroup.UserId = user.Id;
                userInterestGroup.GroupId = group.Id;
                uservice.Add(userInterestGroup);
                uservice.GetAll( );
                NavigationService.GoBack();
            }
            else
            {
                MessageBox.Show("Группа не выбрана");
            }
        }

        private void back (object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack( );
        }
    }
}
