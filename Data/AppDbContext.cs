using Microsoft.EntityFrameworkCore;
using sqlWPF.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace sqlWPF.Classes
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> Profiles { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<InterestGroup> Groups { get; set; }
        public DbSet<UserInterestGroup> UserInterestGroups { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder
        optionsBuilder)
        {
            //optionsBuilder.UseSqlServer(@"Server=DESKTOP-SQF3KQP\SQLEXPRESS;Database=Users123;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;");
            optionsBuilder.UseSqlServer("Server=sql.ects;Database=Users123;User Id=student_06;Password=student_06;TrustServerCertificate=True;");


        }

        protected override void OnModelCreating (ModelBuilder modelBuilder)
        {
            //Один-к-одному
            modelBuilder.Entity<User>( )
            .HasOne(s => s.UserProfile)
            .WithOne(ps => ps.User)
            .HasForeignKey<UserProfile>(ps => ps.UserId);

            //Один-ко-многим
            modelBuilder.Entity<Role>( )
            .HasMany("Users")
            .WithOne("Role")
            .HasForeignKey("RoleId");

            // связь внешних ключей
            modelBuilder.Entity<UserInterestGroup>()
            .HasKey(cs => new { cs.UserId, cs.GroupId });

            // cвязь с таблицей Student
            modelBuilder.Entity<UserInterestGroup>()
            .HasOne(cs => cs.User)
            .WithMany(s => s.UserInterestGroupes)
            .HasForeignKey(cs => cs.UserId);

            // связь с таблицей Cource
            modelBuilder.Entity<UserInterestGroup>()
            .HasOne(cs => cs.Group)
            .WithMany(c => c.UserInterestGroupes)
            .HasForeignKey(cs => cs.GroupId);
        }
    }
}
