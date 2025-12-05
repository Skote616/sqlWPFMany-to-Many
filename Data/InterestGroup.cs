using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sqlWPF.Data
{
    public class InterestGroup: ObservableObject
    {
        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }
        private string _title;
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }
        private string _description;
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }
        private ObservableCollection<User> _users;
        public ObservableCollection<User> Users
        {
            get => _users;
            set => SetProperty(ref _users, value);
        }

        private ObservableCollection<UserInterestGroup> _userInterestGroupes;
        public ObservableCollection<UserInterestGroup> UserInterestGroupes
        {
            get => _userInterestGroupes;
            set => SetProperty(ref _userInterestGroupes, value);
        }

    }
}
