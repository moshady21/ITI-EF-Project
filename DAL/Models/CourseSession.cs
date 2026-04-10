using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1.DAL.Models
{
    public class CourseSession
    {
        public int CourseSessionId { get; set; }
        public DateTime dateTime { get; set; }
        public string Title { get; set; }

        public int CourseId { get; set; }        
        public int InstructorId { get; set; }   

        public Course Course { get; set; } = null!;              
        public Instructor Instructor { get; set; } = null!;      
        public ICollection<CourseSessionAttendance> Attendances { get; set; } = new List<CourseSessionAttendance>();


    }
}
