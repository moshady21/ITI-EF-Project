namespace WinFormsApp1.DAL.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string Name { get; set; }

        public float Duration { get; set; }

        public int instructorId { get; set; }
        public Instructor instructor { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        public ICollection<CourseSession> CourseSessions { get; set; } = new List<CourseSession>();

        public ICollection<CourseStudent> courseStudents { get; set; }
    }
}