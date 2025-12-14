using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;
using VisionAcademyproject.Constant;
using VisionAcademyproject.Models;


namespace VisionAcademyproject.DAL
{
    public class MyAppContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(Constant.constants.URL);
            base.OnConfiguring(optionsBuilder);
        }

        public DbSet<Info> infos { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Registration>Registrations { get; set; }

        public DbSet<Contact> Contacts { get; set; }

        public DbSet<Blog> Blogs { get; set; }



    }
}
