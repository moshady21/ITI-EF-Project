using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1.DAL.Models
{
    public class Instructor
    {
        public int InstructorId { get; set; }
        public int DepartmentID { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone {  get; set; }

        public Department Department { get; set; }
        public ICollection<Course> courses { get; set; }
        public ICollection<CourseSession> CourseSessions { get; set; }

    }
}
