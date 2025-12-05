using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sqlWPF.Data
{
    public class User:ObservableObject
    {
        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        private string _login;
        public string Login { get=>_login; set=>SetProperty(ref _login, value); }

        private string _name;
        public string Name { get => _name; set => SetProperty(ref _name, value); }

        private string _email; 
        public string Email { get => _email; set => SetProperty(ref _email, value); }

        private string _password; 
        public string Password { get => _password; set => SetProperty(ref _password, value); }

        private DateTime _cratedAt=DateTime.Today; 
        public DateTime CreatedAt { get => _cratedAt; set => SetProperty(ref _cratedAt, value); }

        private UserProfile _userProfile;
        public UserProfile UserProfile { get => _userProfile; set => SetProperty(ref _userProfile, value); }

        private Role _role;
        public Role Role { get => _role; set => SetProperty(ref _role, value); }

        private int _roleId;
        public int RoleId { get => _roleId; set => SetProperty(ref _roleId, value); }

        private ObservableCollection<InterestGroup> _groupes;
        public ObservableCollection<InterestGroup> Groups
        {
            get => _groupes;
            set => SetProperty(ref _groupes, value);
        }

        private ObservableCollection<UserInterestGroup> _userInterestGroupes;
        public ObservableCollection<UserInterestGroup> UserInterestGroupes
        {
            get => _userInterestGroupes;
            set => SetProperty(ref _userInterestGroupes, value);
        }

    }
}
