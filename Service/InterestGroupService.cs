using Microsoft.EntityFrameworkCore;
using sqlWPF.Classes;
using sqlWPF.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace sqlWPF.Service
{
    public class InterestGroupService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<InterestGroup> Groups { get; set; } = new();
        public int Commit() => _db.SaveChanges();
        public void Add(InterestGroup group)
        {
            var _interestGroup = new InterestGroup
            {
                Id = group.Id,
                Title = group.Title,
                Description=group.Description,
            };
            _db.Add<InterestGroup>(_interestGroup);
            Commit();
            Groups.Add(_interestGroup);
        }
        public void GetAll()
        {
            var groups = _db.Groups.ToList();
            Groups.Clear();
            foreach (var group in groups)
            {
                Groups.Add(group);
            }
        }
        public InterestGroupService()
        {
            GetAll();
        }
        public void Remove(InterestGroup group)
        {
            _db.Remove<InterestGroup>(group);
            if (Commit() > 0)
                if (Groups.Contains(group))
                    Groups.Remove(group);
        }

        public void GetUsers(InterestGroup group)
        {
            var groups = _db.UserInterestGroups.Include(s => s.User).Where(v => v.GroupId == group.Id).ToList();
            if (group.UserInterestGroupes != null)
            {
                group.UserInterestGroupes.Clear();
            }
            foreach (var t in groups)
            {
                group.UserInterestGroupes.Add(t);
            }

        }



    }
}
