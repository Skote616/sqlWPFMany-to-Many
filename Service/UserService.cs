using Microsoft.EntityFrameworkCore;
using sqlWPF.Classes;
using sqlWPF.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sqlWPF.Service
{
    public class UserService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<User> Users { get; set; } = new( );

        public UserService() 
        {
            GetAll( ); 
        }
        public void Add (User user)
        {
            var _user = new User
            {
                Login = user.Login,
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                CreatedAt = DateTime.Today,
                UserProfile=user.UserProfile,
                RoleId=user.RoleId,
                Role=user.Role,
            };
            _db.Add<User>(_user);
            Commit( );
            GetAll();
            Users.Add( _user );
        }
        public int Commit () => _db.SaveChanges( );

        public void GetAll ()
        {
            var users = _db.Users.Include(s => s.UserProfile).Include(s=>s.Role).ToList( );
            Users.Clear( );
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }

        public void Remove (User user)
        {
            _db.Remove<User>(user);
            if (Commit( ) > 0)
                if (Users.Contains(user))
                    Users.Remove(user);
        }

        public void GetGroups(User user)
        {
            var groups = _db.UserInterestGroups.Include(s => s.Group).Where(v => v.UserId == user.Id).ToList();
            if (user.UserInterestGroupes != null)
            {
                user.UserInterestGroupes.Clear();
            }
            foreach(var t in groups)
            {
                user.UserInterestGroupes.Add(t);
            }
        }


    }
}
