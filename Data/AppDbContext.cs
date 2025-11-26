using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF_praktikaa7.Classes;

namespace WPF_praktikaa7.Data
{
    public class AppDbContext: DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Role> Roles { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;Database=WPF12;Trusted_Connection=True;TrustServerCertificate=true;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Один-к-одному отношение - делаем UserProfile НЕОБЯЗАТЕЛЬНЫМ
            modelBuilder.Entity<User>()
                .HasOne(u => u.UserProfile)
                .WithOne(up => up.User)
                .HasForeignKey<UserProfile>(up => up.UserId)
                .IsRequired(false);

            modelBuilder.Entity<Role>()
                .HasMany(g => g.Users)
                .WithOne(t => t.Role)
                .HasForeignKey(t => t.RoleId);

            // Делаем поля в UserProfile необязательными
            modelBuilder.Entity<UserProfile>()
                .Property(up => up.AvatarUrl)
                .IsRequired(false);

            modelBuilder.Entity<UserProfile>()
                .Property(up => up.Bio)
                .IsRequired(false);
        }
    }
}
