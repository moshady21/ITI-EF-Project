using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1.DAL.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public string? Location { get; set; }


        public int? ManagerID { get; set; }     

        public Instructor Manager { get; set; }
        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
        public ICollection<Course> Courses { get; set; } = new List<Course>();

    }
}
