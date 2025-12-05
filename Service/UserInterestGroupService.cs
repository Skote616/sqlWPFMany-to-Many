using Microsoft.EntityFrameworkCore;
using sqlWPF.Classes;
using sqlWPF.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace sqlWPF.Service
{
    public class UserInterestGroupService
    {
        public ObservableCollection<UserInterestGroup> UsGroups { get; set; } = new( );
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public void Add (UserInterestGroup userGroup)
        {
            var _userGroup = new UserInterestGroup
            {
                GroupId = userGroup.GroupId,
                Group = userGroup.Group,
                UserId = userGroup.UserId,
                User = userGroup.User,
                JoinedAt = userGroup.JoinedAt,
                IsModerator = userGroup.IsModerator,
            };
            _db.Add<UserInterestGroup>(_userGroup);
            _db.SaveChanges( );
        }

        public void GetAll ()
        {
            var usgroups = _db.UserInterestGroups.ToList( );
            UsGroups.Clear( );
            foreach (var usgroup in usgroups)
            {
                UsGroups.Add(usgroup);
            }
        }

        public void GetUsers()
        {

        }

    }
}
