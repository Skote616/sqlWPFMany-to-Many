using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sqlWPF.Data
{
    public class UserInterestGroup:ObservableObject
    {
        private int _groupId;
        public int GroupId
        {
            get => _groupId;
            set => SetProperty(ref _groupId, value);
        }
        private InterestGroup _group;
        public InterestGroup Group
        {
            get => _group;
            set => SetProperty(ref _group, value);
        }
        private int _userId;
        public int UserId
        {
            get => _userId;
            set => SetProperty(ref _userId, value);
        }
        private User _user;
        public User User
        {
            get => _user;
            set => SetProperty(ref _user, value);
        }
        private DateTime _joinedAt= DateTime.Today;
        public DateTime JoinedAt
        {
            get => _joinedAt;
            set => SetProperty(ref _joinedAt, value);
        }
        private bool _isModerator;
        public bool IsModerator
        {
            get => _isModerator;
            set => SetProperty(ref _isModerator, value);
        }

    }
}
