using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using 储能集装箱电池仓数据监测系统.Model;

namespace 储能集装箱电池仓数据监测系统.Service
{
    class DbDataContext : DbContext
    {
        public DbSet<User> DbUsers { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Data");//创建一个文件夹并且获取路径
            if (!Directory.Exists(dataFolder))//判断文件夹是否已经存在
            {
                Directory.CreateDirectory(dataFolder);
            }

            string dbPath = Path.Combine(dataFolder, "app.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");//数据库文件路径
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>();

        }
    }
}
