using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.DAL.Models;

namespace WinFormsApp1.DAL.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseSession> CourseSessions { get; set; }
        public DbSet<CourseSessionAttendance> CourseSessionAttendances { get; set; }
        public DbSet<CourseStudent> CourseStudents { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var con = "Server=DESKTOP-3BLLO9Q\\SQLEXPRESS;initial catalog=EF-Project;Integrated Security=True;Trust Server Certificate=True";

            optionsBuilder.UseSqlServer(con);
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ============ Composite PK ============
            modelBuilder.Entity<CourseStudent>()
                .HasKey(cs => new { cs.CourseId, cs.StudentId });

            // ============ Relationships ============

            // Department -> Manager
            modelBuilder.Entity<Department>()
                .HasOne(d => d.Manager)
                .WithMany()
                .HasForeignKey(d => d.ManagerID)
                .OnDelete(DeleteBehavior.Restrict); 

            // Instructor -> Department
            modelBuilder.Entity<Instructor>()
                .HasOne(i => i.Department)
                .WithMany(d => d.Instructors)
                .HasForeignKey(i => i.DepartmentID)
                .OnDelete(DeleteBehavior.Restrict); 

            // CourseSession -> Instructor
            modelBuilder.Entity<CourseSession>()
                .HasOne(cs => cs.Instructor)
                .WithMany(i => i.CourseSessions)
                .HasForeignKey(cs => cs.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            // CourseSession -> Course
            modelBuilder.Entity<CourseSession>()
                .HasOne(cs => cs.Course)
                .WithMany(c => c.CourseSessions)
                .HasForeignKey(cs => cs.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Course -> Instructor
            modelBuilder.Entity<Course>()
                .HasOne(c => c.instructor)
                .WithMany(i => i.courses)
                .HasForeignKey(c => c.instructorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Course>()
                .HasOne(c => c.Department)
                .WithMany(d => d.Courses)
                .HasForeignKey(c => c.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict); 

            modelBuilder.Entity<CourseSessionAttendance>()
                .HasOne(a => a.CourseSession)
                .WithMany(cs => cs.Attendances)
                .HasForeignKey(a => a.CourseSessionId)
                .OnDelete(DeleteBehavior.Restrict); 

            modelBuilder.Entity<CourseSessionAttendance>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.StudentID)
                .OnDelete(DeleteBehavior.Restrict);

            //===================================================================================


            // Courses
            modelBuilder.Entity<Course>().HasData(
                new Course { CourseId = 1, Name = "C# Programming", Duration = 40, DepartmentId = 1, instructorId = 1 },
                new Course { CourseId = 2, Name = "Database Design", Duration = 30, DepartmentId = 1, instructorId = 2 },
                new Course { CourseId = 3, Name = "Calculus I", Duration = 45, DepartmentId = 2, instructorId = 3 },
                new Course { CourseId = 4, Name = "Physics Basics", Duration = 35, DepartmentId = 3, instructorId = 4 },
                new Course { CourseId = 5, Name = "Organic Chemistry", Duration = 50, DepartmentId = 4, instructorId = 5 },
                new Course { CourseId = 6, Name = "Cell Biology", Duration = 40, DepartmentId = 5, instructorId = 6 },
                new Course { CourseId = 7, Name = "Circuit Analysis", Duration = 45, DepartmentId = 6, instructorId = 7 },
                new Course { CourseId = 8, Name = "Thermodynamics", Duration = 40, DepartmentId = 7, instructorId = 8 },
                new Course { CourseId = 9, Name = "Structural Engineering", Duration = 35, DepartmentId = 8, instructorId = 9 },
                new Course { CourseId = 10, Name = "Business Management", Duration = 30, DepartmentId = 9, instructorId = 10 }
            );

            // Students
            modelBuilder.Entity<Student>().HasData(
                new Student { StudentID = 1, FirstName = "Omar", LastName = "Tarek", Phone = "01001111111" },
                new Student { StudentID = 2, FirstName = "Layla", LastName = "Mahmoud", Phone = "01002222222" },
                new Student { StudentID = 3, FirstName = "Youssef", LastName = "Samy", Phone = "01003333333" },
                new Student { StudentID = 4, FirstName = "Dina", LastName = "Fathy", Phone = "01004444444" },
                new Student { StudentID = 5, FirstName = "Karim", LastName = "Nabil", Phone = "01005555555" },
                new Student { StudentID = 6, FirstName = "Mariam", LastName = "Saad", Phone = "01006666666" },
                new Student { StudentID = 7, FirstName = "Fares", LastName = "Adel", Phone = "01007777777" },
                new Student { StudentID = 8, FirstName = "Nadia", LastName = "Ramzy", Phone = "01008888888" },
                new Student { StudentID = 9, FirstName = "Hassan", LastName = "Mostafa", Phone = "01009999999" },
                new Student { StudentID = 10, FirstName = "Salma", LastName = "Wagdy", Phone = "01000000000" }
            );

            // CourseStudents (Many-to-Many)
            modelBuilder.Entity<CourseStudent>().HasData(
                new CourseStudent { CourseId = 1, StudentId = 1 },
                new CourseStudent { CourseId = 1, StudentId = 2 },
                new CourseStudent { CourseId = 2, StudentId = 3 },
                new CourseStudent { CourseId = 2, StudentId = 4 },
                new CourseStudent { CourseId = 3, StudentId = 5 },
                new CourseStudent { CourseId = 3, StudentId = 6 },
                new CourseStudent { CourseId = 4, StudentId = 7 },
                new CourseStudent { CourseId = 5, StudentId = 8 },
                new CourseStudent { CourseId = 6, StudentId = 9 },
                new CourseStudent { CourseId = 7, StudentId = 10 }
            );

            // CourseSessions
            modelBuilder.Entity<CourseSession>().HasData(
                new CourseSession { CourseSessionId = 1, CourseId = 1, InstructorId = 1, Title = "Intro to C#", dateTime = new DateTime(2024, 1, 10) },
                new CourseSession { CourseSessionId = 2, CourseId = 1, InstructorId = 1, Title = "OOP Concepts", dateTime = new DateTime(2024, 1, 17) },
                new CourseSession { CourseSessionId = 3, CourseId = 2, InstructorId = 2, Title = "ER Diagrams", dateTime = new DateTime(2024, 1, 11) },
                new CourseSession { CourseSessionId = 4, CourseId = 2, InstructorId = 2, Title = "Normalization", dateTime = new DateTime(2024, 1, 18) },
                new CourseSession { CourseSessionId = 5, CourseId = 3, InstructorId = 3, Title = "Limits & Derivatives", dateTime = new DateTime(2024, 1, 12) },
                new CourseSession { CourseSessionId = 6, CourseId = 4, InstructorId = 4, Title = "Newton's Laws", dateTime = new DateTime(2024, 1, 13) },
                new CourseSession { CourseSessionId = 7, CourseId = 5, InstructorId = 5, Title = "Hydrocarbons", dateTime = new DateTime(2024, 1, 14) },
                new CourseSession { CourseSessionId = 8, CourseId = 6, InstructorId = 6, Title = "Cell Structure", dateTime = new DateTime(2024, 1, 15) },
                new CourseSession { CourseSessionId = 9, CourseId = 7, InstructorId = 7, Title = "Ohm's Law", dateTime = new DateTime(2024, 1, 16) },
                new CourseSession { CourseSessionId = 10, CourseId = 8, InstructorId = 8, Title = "Heat Transfer", dateTime = new DateTime(2024, 1, 19) }
            );

            // CourseSessionAttendances
            modelBuilder.Entity<CourseSessionAttendance>().HasData(
                new CourseSessionAttendance { Id = 1, CourseSessionId = 1, StudentID = 1, Grade = 90, Notes = "Excellent" },
                new CourseSessionAttendance { Id = 2, CourseSessionId = 1, StudentID = 2, Grade = 85, Notes = "Very Good" },
                new CourseSessionAttendance { Id = 3, CourseSessionId = 2, StudentID = 1, Grade = 92, Notes = "Excellent" },
                new CourseSessionAttendance { Id = 4, CourseSessionId = 2, StudentID = 2, Grade = 78, Notes = "Good" },
                new CourseSessionAttendance { Id = 5, CourseSessionId = 3, StudentID = 3, Grade = 88, Notes = "Very Good" },
                new CourseSessionAttendance { Id = 6, CourseSessionId = 3, StudentID = 4, Grade = 72, Notes = "Good" },
                new CourseSessionAttendance { Id = 7, CourseSessionId = 4, StudentID = 3, Grade = 95, Notes = "Excellent" },
                new CourseSessionAttendance { Id = 8, CourseSessionId = 5, StudentID = 5, Grade = 70, Notes = "Pass" },
                new CourseSessionAttendance { Id = 9, CourseSessionId = 6, StudentID = 7, Grade = 83, Notes = "Very Good" },
                new CourseSessionAttendance { Id = 10, CourseSessionId = 7, StudentID = 8, Grade = 77, Notes = "Good" }
            );




            //=================================================================================



        }
    
    }
}
