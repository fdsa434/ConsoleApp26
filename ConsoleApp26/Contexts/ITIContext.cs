using ConsoleApp26.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp26.Contexts
{
    class ITIContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server =.;database=itiassigment;trusted_connection=false;Trust server certificate=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Std_crs>()
                .HasKey(sc => new { sc.std_id, sc.crs_id });
            modelBuilder.Entity<crs_ins>()
              .HasKey(sc => new { sc.crs_id, sc.ins_id });
        }
      
        DbSet<Student> students { get; set; }
        DbSet<Course> courses { get; set; }
        DbSet<Std_crs> Std_crs { get; set; }
        DbSet<Topic> topics { get; set; }
        DbSet<Depaertment> depaertments { get; set; }
        DbSet<Instructor> instructors { get; set; }
        DbSet<crs_ins> crs_Ins { get; set; }
    }
}
