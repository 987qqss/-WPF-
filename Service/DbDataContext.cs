using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using 工厂设备信息管理系统.Model;
namespace 工厂设备信息管理系统.Service
{
    class DbDataContext:DbContext
    {
        public DbSet<Admins> DbAdmin { get; set; }
        public DbSet<Devices> DbDevices { get; set; }
        public DbSet<Users> DbUsers { get; set; }

        public DbDataContext()
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=FactoryEquipment.db");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Admins>().HasKey(a => a.UserName);
            modelBuilder.Entity<Devices>().HasKey(d => d.Id);
            modelBuilder.Entity<Users>().HasKey(u => u.UserName);

            modelBuilder.Entity<Admins>().ToTable("Admins");
            modelBuilder.Entity<Devices>().ToTable("Devices");
            modelBuilder.Entity<Users>().ToTable("Users");
        }
    }
}
