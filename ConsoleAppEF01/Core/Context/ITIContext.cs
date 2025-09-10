using EF_01.Core.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppEFCore01G01.Contexts
{
    public class ITIContext : DbContext
    {//Class ->Built In Parameter less Constructor

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;;Database=ITIDB;Trusted_Connection=true;TrustServerCertificate=true;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Many-to-Many Student-Course (StudCourse)
            modelBuilder.Entity<StudCourse>()
                .HasKey(sc => new { sc.stud_ID, sc.Course_ID });

            modelBuilder.Entity<StudCourse>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.StudCourses)
                .HasForeignKey(sc => sc.stud_ID);

            modelBuilder.Entity<StudCourse>()
                .HasOne(sc => sc.Course)
                .WithMany(c => c.StudCourses)
                .HasForeignKey(sc => sc.Course_ID);

            // Many-to-Many Course-Instructor (CourseInst)
            modelBuilder.Entity<CourseInst>()
                .HasKey(ci => new { ci.inst_ID, ci.Course_ID });

            modelBuilder.Entity<CourseInst>()
                .HasOne(ci => ci.Instructor)
                .WithMany(i => i.CourseInsts)
                .HasForeignKey(ci => ci.inst_ID);

            modelBuilder.Entity<CourseInst>()
                .HasOne(ci => ci.Course)
                .WithMany(c => c.CourseInsts)
                .HasForeignKey(ci => ci.Course_ID);

            // Department - Instructor (one-to-many)
            modelBuilder.Entity<Instructor>()
                .HasOne<Department>()
                .WithMany()
                .HasForeignKey(i => i.Dept_ID)
                .OnDelete(DeleteBehavior.Restrict);

            // Student - Department (many-to-one)
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Department)
                .WithMany()
                .HasForeignKey(s => s.Dep_Id);

            // Course - Topic (many-to-one)
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Topic)
                .WithMany()
                .HasForeignKey(c => c.Top_ID);
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<StudCourse> StudCourses { get; set; }
        public DbSet<CourseInst> CourseInsts { get; set; }
    }
}