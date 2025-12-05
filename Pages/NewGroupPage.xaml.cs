using sqlWPF.Data;
using sqlWPF.Service;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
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
    /// Логика взаимодействия для NewGroupPage.xaml
    /// </summary>
    public partial class NewGroupPage : Page
    {
        InterestGroupService service = new();
        InterestGroup group = new();
        bool check=new();
        public NewGroupPage(bool isEdit)
        {
            check = isEdit;
            DataContext = group;
            InitializeComponent();
        }

        public NewGroupPage(bool isEdit,InterestGroup _group)
        {
            check = isEdit;
            group = _group;
            DataContext = group;
            InitializeComponent();
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void add(object sender, RoutedEventArgs e)
        {
            if (check==false)
                service.Add(group);
            else
                service.Commit();
            NavigationService.GoBack();
        }
    }
}
